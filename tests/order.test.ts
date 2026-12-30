import fs from 'node:fs';
import path from 'node:path';
import { describe, expect, it } from 'vitest';
import { PDFDocument } from 'pdf-lib';
import {
  DEFAULT_SCENARIO_ID,
  MOCK_TENTH_ITEM,
  SCENARIO_IDS,
  STEP_ORDER,
  getScenario,
  isScenarioId,
  listScenarios,
  nextScenarioAfterAction,
  order,
} from '../src/domain/scenarios';
import { formatMoney, getLineTotal, summarizeItems } from '../src/domain/order';
import { compressIds } from '../src/domain/display';

const publicDir = path.resolve(__dirname, '../public');

describe('Исходные данные заявки', () => {
  it('содержит 10 позиций: 9 подобраны и 1 ожидает подбора', () => {
    expect(order.number).toBe('853933');
    expect(order.items).toHaveLength(10);
    expect(order.items.filter((item) => item.status === 'matched')).toHaveLength(9);
    expect(order.items.filter((item) => item.status === 'pending')).toHaveLength(1);
    expect(order.items[9]).toMatchObject({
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
    const summary = summarizeItems(order.items);
    expect(summary.matchedCount).toBe(9);
    expect(summary.pendingCount).toBe(1);
    expect(summary.totalKopecks).toBe(13_178_600);
    expect(order.totalKopecks).toBe(13_178_600);
    expect(summary.allMatched).toBe(false);
  });

  it('сумма каждой подобранной строки равна количеству × цене', () => {
    for (const item of order.items.filter((entry) => entry.status === 'matched')) {
      expect(item.unitPriceKopecks).not.toBeNull();
      expect(getLineTotal(item)).toBe(item.quantity * (item.unitPriceKopecks ?? 0));
      expect(item.lineTotalKopecks).toBe(item.quantity * (item.unitPriceKopecks ?? 0));
    }
  });

  it('итог не включает ожидающую позицию как нулевую стоимость', () => {
    const summary = summarizeItems(order.items);
    expect(summary.totalKopecks).not.toBe(0);
    expect(summary.totalKopecks).toBe(
      order.items
        .filter((item) => item.status === 'matched')
        .reduce((sum, item) => sum + (item.lineTotalKopecks ?? 0), 0),
    );
  });
});

describe('Сценарии и статусы', () => {
  it('содержит все сценарии и корректный порядок этапов', () => {
    expect(listScenarios()).toHaveLength(SCENARIO_IDS.length);
    expect(STEP_ORDER).toEqual(['received', 'matching', 'offer', 'shipment', 'shipped']);
    expect(DEFAULT_SCENARIO_ID).toBe('matching');
    expect(isScenarioId('offer')).toBe(true);
    expect(isScenarioId('unknown')).toBe(false);
  });

  it('сценарий по умолчанию повторяет учебные данные: 9/10 и 131 786 ₽', () => {
    const matching = getScenario('matching');
    const summary = summarizeItems(matching.items);
    expect(matching.step).toBe('matching');
    expect(matching.payment).toBe('unpaid');
    expect(matching.action).toBe('none');
    expect(matching.confirmed).toBe(false);
    expect(summary.matchedCount).toBe(9);
    expect(summary.totalKopecks).toBe(13_178_600);
    expect(matching.invoice?.scope).toBe('partial');
    expect(matching.invoice?.includedCount).toBe(9);
    expect(matching.invoice?.url).toBe('/materials/invoice-demo.pdf');
  });

  it('«Заявка получена»: ничего не подобрано, счёт не выставлен', () => {
    const received = getScenario('received');
    const summary = summarizeItems(received.items);
    expect(received.step).toBe('received');
    expect(received.payment).toBe('not_issued');
    expect(received.invoice).toBeNull();
    expect(received.action).toBe('none');
    expect(summary.matchedCount).toBe(0);
    expect(summary.pendingCount).toBe(10);
    expect(summary.totalKopecks).toBe(0);
    expect(summary.noneMatched).toBe(true);
  });

  it('«Предложение готово»: 10/10, мок позиции 10 и итог 136 366 ₽', () => {
    const offer = getScenario('offer');
    const summary = summarizeItems(offer.items);
    expect(offer.step).toBe('offer');
    expect(offer.payment).toBe('unpaid');
    expect(offer.action).toBe('confirm');
    expect(summary.matchedCount).toBe(10);
    expect(summary.pendingCount).toBe(0);
    expect(summary.allMatched).toBe(true);
    expect(summary.totalKopecks).toBe(13_636_600);
    expect(offer.items[9]).toEqual(MOCK_TENTH_ITEM);
    expect(MOCK_TENTH_ITEM.lineTotalKopecks).toBe(
      MOCK_TENTH_ITEM.quantity * (MOCK_TENTH_ITEM.unitPriceKopecks ?? 0),
    );
    expect(offer.invoice).toMatchObject({
      scope: 'full',
      paid: false,
      includedCount: 10,
      url: '/materials/invoice-demo-10.pdf',
    });
  });

  it('подтверждение и оплата ведут по цепочке статусов', () => {
    expect(nextScenarioAfterAction(getScenario('received'))).toBeNull();
    expect(nextScenarioAfterAction(getScenario('matching'))).toBeNull();
    expect(nextScenarioAfterAction(getScenario('offer'))).toBe('confirmed');
    expect(nextScenarioAfterAction(getScenario('confirmed'))).toBe('shipment');
    expect(nextScenarioAfterAction(getScenario('shipment'))).toBeNull();
    expect(nextScenarioAfterAction(getScenario('shipped'))).toBeNull();

    const confirmed = getScenario('confirmed');
    expect(confirmed.step).toBe('offer');
    expect(confirmed.payment).toBe('unpaid');
    expect(confirmed.action).toBe('pay');
    expect(confirmed.confirmed).toBe(true);
    expect(summarizeItems(confirmed.items).totalKopecks).toBe(13_636_600);
  });

  it('оплаченные сценарии показывают оплату отдельно от обработки', () => {
    for (const id of ['shipment', 'shipped'] as const) {
      const scenario = getScenario(id);
      expect(scenario.payment).toBe('paid');
      expect(scenario.action).toBe('none');
      expect(scenario.invoice?.paid).toBe(true);
      expect(scenario.invoice?.scope).toBe('full');
    }
    expect(getScenario('shipment').step).toBe('shipment');
    expect(getScenario('shipped').step).toBe('shipped');
  });
});

describe('Счета и PDF', () => {
  const invoiceUrls = [
    getScenario('matching').invoice!.url,
    getScenario('offer').invoice!.url,
    getScenario('shipment').invoice!.url,
  ];

  it('все используемые PDF лежат в public/materials', () => {
    for (const url of new Set(invoiceUrls)) {
      const filePath = path.join(publicDir, url);
      expect(fs.existsSync(filePath), filePath).toBe(true);
      const bytes = fs.readFileSync(filePath);
      expect(bytes.subarray(0, 5).toString()).toBe('%PDF-');
      expect(bytes.length).toBeGreaterThan(10_000);
    }
  });

  it('приложенный счёт не изменён и остаётся одностраничным', async () => {
    const original = fs.readFileSync(path.resolve(__dirname, '../invoice-demo.pdf'));
    const deployed = fs.readFileSync(path.join(publicDir, 'materials/invoice-demo.pdf'));
    expect(deployed.equals(original)).toBe(true);
    const pdf = await PDFDocument.load(deployed);
    expect(pdf.getPageCount()).toBe(1);
  });

  it('сгенерированные счета на 10 позиций — валидные одностраничные PDF', async () => {
    for (const name of ['invoice-demo-10.pdf', 'invoice-demo-10-paid.pdf']) {
      const pdf = await PDFDocument.load(fs.readFileSync(path.join(publicDir, 'materials', name)));
      expect(pdf.getPageCount()).toBe(1);
    }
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

  it('сжимает диапазоны номеров позиций', () => {
    expect(compressIds([10])).toBe('10');
    expect(compressIds([1, 2, 3, 4, 5, 6, 7, 8, 9, 10])).toBe('1–10');
    expect(compressIds([2, 4, 5, 6])).toBe('2, 4–6');
    expect(compressIds([])).toBe('');
  });
});
