import fs from 'node:fs';
import path from 'node:path';
import { describe, expect, it } from 'vitest';
import {
  DEFAULT_SCENARIO_ID,
  SCENARIO_IDS,
  STEP_ORDER,
  isScenarioId,
  stepIndexOf,
  toScenario,
} from '../src/domain/scenarios';
import { formatAmount, formatMoney, getLineTotal, summarizeItems } from '../src/domain/order';
import { compressIds } from '../src/domain/display';
import { ApiError, apiErrorReason } from '../src/api/client';
import type { OrderItem, OrderView, Payer } from '../src/domain/types';

interface SourceOrder {
  number: string;
  totalKopecks: number;
  payer: Payer;
  items: OrderItem[];
}

const sourceOrder = JSON.parse(
  fs.readFileSync(path.resolve(__dirname, '../order.json'), 'utf8'),
) as SourceOrder;

const mockTenthItem: OrderItem = {
  id: 10,
  clientName: 'Тройник DN160/110 45°',
  supplierName: 'Тройник ПВХ для наружной канализации DN160/110, 45°',
  supplierSku: 'DEMO-010',
  quantity: 4,
  unit: 'шт.',
  unitPriceKopecks: 114500,
  lineTotalKopecks: 458000,
  shippingEta: '3-5 рабочих дней после оплаты',
  status: 'matched',
};

function buildOrderView(overrides: Partial<OrderView> = {}): OrderView {
  return {
    publicId: 'offer',
    orderNumber: sourceOrder.number,
    scenarioId: 'offer',
    step: 'offer',
    paymentStatus: 'unpaid',
    confirmed: false,
    action: 'confirm',
    items: sourceOrder.items,
    summary: summarizeItems(sourceOrder.items),
    payer: sourceOrder.payer,
    invoice: {
      number: 'DEMO-853933',
      downloadName: 'Gector-Sale-schet-DEMO-853933.pdf',
      url: '/api/orders/offer/invoice?v=1',
      scope: 'partial',
      paid: false,
      includedCount: 9,
      totalKopecks: 13_178_600,
      version: 1,
      issuedAt: '2026-01-01T00:00:00Z',
    },
    updatedAt: '2026-01-01T00:00:00Z',
    version: 1,
    ...overrides,
  };
}

describe('Исходные данные заявки', () => {
  it('содержит 10 позиций: 9 подобраны и 1 ожидает подбора', () => {
    expect(sourceOrder.number).toBe('853933');
    expect(sourceOrder.items).toHaveLength(10);
    expect(sourceOrder.items.filter((item) => item.status === 'matched')).toHaveLength(9);
    expect(sourceOrder.items.filter((item) => item.status === 'pending')).toHaveLength(1);
    expect(sourceOrder.items[9]).toMatchObject({
      id: 10,
      clientName: 'Тройник DN160/110 45°',
      quantity: 4,
      status: 'pending',
      unitPriceKopecks: null,
      lineTotalKopecks: null,
      supplierName: null,
    });
  });

  it('считает итог по 9 оценённым позициям — 131 786 ₽', () => {
    const summary = summarizeItems(sourceOrder.items);
    expect(summary.matchedCount).toBe(9);
    expect(summary.pendingCount).toBe(1);
    expect(summary.totalKopecks).toBe(13_178_600);
    expect(sourceOrder.totalKopecks).toBe(13_178_600);
    expect(summary.allMatched).toBe(false);
  });

  it('сумма каждой подобранной строки равна количеству × цене', () => {
    for (const item of sourceOrder.items.filter((entry) => entry.status === 'matched')) {
      expect(item.unitPriceKopecks).not.toBeNull();
      expect(getLineTotal(item)).toBe(item.quantity * (item.unitPriceKopecks ?? 0));
      expect(item.lineTotalKopecks).toBe(item.quantity * (item.unitPriceKopecks ?? 0));
    }
  });

  it('итог не включает ожидающую позицию как нулевую стоимость', () => {
    const summary = summarizeItems(sourceOrder.items);
    expect(summary.totalKopecks).not.toBe(0);
    expect(summary.totalKopecks).toBe(
      sourceOrder.items
        .filter((item) => item.status === 'matched')
        .reduce((sum, item) => sum + (item.lineTotalKopecks ?? 0), 0),
    );
  });

  it('полный сценарий с демо-позицией 10 даёт 136 366 ₽', () => {
    const fullItems = sourceOrder.items.map((item) =>
      item.id === mockTenthItem.id ? mockTenthItem : item,
    );
    const summary = summarizeItems(fullItems);
    expect(summary.matchedCount).toBe(10);
    expect(summary.pendingCount).toBe(0);
    expect(summary.allMatched).toBe(true);
    expect(summary.totalKopecks).toBe(13_636_600);
    expect(mockTenthItem.lineTotalKopecks).toBe(
      mockTenthItem.quantity * (mockTenthItem.unitPriceKopecks ?? 0),
    );
  });

  it('backend/Seed/order.json — точная копия исходного учебного order.json', () => {
    const root = fs.readFileSync(path.resolve(__dirname, '../order.json'));
    const seed = fs.readFileSync(path.resolve(__dirname, '../backend/Seed/order.json'));
    expect(seed.equals(root)).toBe(true);
  });
});

describe('Сценарии и статусы', () => {
  it('содержит все сценарии и корректный порядок этапов', () => {
    expect(SCENARIO_IDS).toHaveLength(6);
    expect(STEP_ORDER).toEqual(['received', 'matching', 'offer', 'shipment', 'shipped']);
    expect(DEFAULT_SCENARIO_ID).toBe('matching');
    expect(isScenarioId('offer')).toBe(true);
    expect(isScenarioId('confirmed')).toBe(true);
    expect(isScenarioId('unknown')).toBe(false);
    expect(stepIndexOf('offer')).toBe(2);
    expect(stepIndexOf('shipped')).toBe(4);
  });

  it('преобразует ответ API в view-модель экрана', () => {
    const view = buildOrderView({ scenarioId: 'confirmed', confirmed: true, action: 'pay' });
    const scenario = toScenario(view);

    expect(scenario).toMatchObject({
      id: 'confirmed',
      publicId: 'offer',
      orderNumber: '853933',
      step: 'offer',
      payment: 'unpaid',
      action: 'pay',
      confirmed: true,
      version: 1,
    });
    expect(scenario.items).toHaveLength(10);
    expect(scenario.payer.name).toBe('ООО Учебный покупатель');
    expect(scenario.invoice?.number).toBe('DEMO-853933');
    expect(scenario.invoice?.url).toBe('/api/orders/offer/invoice?v=1');
  });

  it('добавляет токен доступа к ссылке на счёт только когда он задан', () => {
    const view = buildOrderView({ invoice: { ...buildOrderView().invoice!, url: '/api/orders/private/invoice?v=2' } });

    expect(toScenario(view).invoice?.url).toBe('/api/orders/private/invoice?v=2');
    expect(toScenario(view, 'secret token').invoice?.url).toBe(
      '/api/orders/private/invoice?v=2&token=secret%20token',
    );
  });

  it('корректно отображает отсутствие счёта и оплаченное состояние', () => {
    const received = toScenario(
      buildOrderView({
        scenarioId: 'received',
        step: 'received',
        paymentStatus: 'not_issued',
        action: 'none',
        invoice: null,
      }),
    );
    expect(received.invoice).toBeNull();

    const shipment = toScenario(
      buildOrderView({
        scenarioId: 'shipment',
        step: 'shipment',
        paymentStatus: 'paid',
        confirmed: true,
        action: 'none',
        invoice: { ...buildOrderView().invoice!, paid: true, scope: 'full', includedCount: 10 },
      }),
    );
    expect(shipment.payment).toBe('paid');
    expect(shipment.invoice?.paid).toBe(true);
    expect(shipment.action).toBe('none');
  });
});

describe('Ошибки API', () => {
  it('сопоставляет HTTP-статусы с локализованными сообщениями', () => {
    expect(apiErrorReason(new ApiError(0, '', ''))).toBe('network');
    expect(apiErrorReason(new ApiError(404, '', ''))).toBe('notFound');
    expect(apiErrorReason(new ApiError(403, '', ''))).toBe('access');
    expect(apiErrorReason(new ApiError(409, '', ''))).toBe('conflict');
    expect(apiErrorReason(new ApiError(500, '', ''))).toBe('generic');
    expect(apiErrorReason(new Error('boom'))).toBe('generic');
  });
});

describe('Форматирование', () => {
  it('форматирует итог в рублях для RU и EN', () => {
    const normalizedRu = formatMoney(13_178_600, 'ru').replace(/\u00a0/g, ' ');
    expect(normalizedRu).toContain('131 786');
    expect(normalizedRu).toContain('₽');

    const normalizedEn = formatMoney(13_178_600, 'en').replace(/\u00a0/g, ' ');
    expect(normalizedEn).toContain('131,786');
    expect(normalizedEn).toContain('₽');
  });

  it('не показывает копейки для целых рублей и показывает для дробных', () => {
    expect(formatMoney(203_800, 'ru').replace(/\u00a0/g, ' ')).toContain('2 038');
    expect(formatMoney(203_800, 'ru')).not.toContain('00');
    expect(formatMoney(203_850, 'ru')).toContain('50');
  });

  it('форматирует сумму без валюты для ячеек таблицы', () => {
    expect(formatAmount(203_800, 'ru').replace(/\u00a0/g, ' ')).toBe('2 038');
    expect(formatAmount(203_850, 'en')).toBe('2,038.50');
  });

  it('сжимает диапазоны номеров позиций', () => {
    expect(compressIds([10])).toBe('10');
    expect(compressIds([1, 2, 3, 4, 5, 6, 7, 8, 9, 10])).toBe('1–10');
    expect(compressIds([2, 4, 5, 6])).toBe('2, 4–6');
    expect(compressIds([])).toBe('');
  });
});
