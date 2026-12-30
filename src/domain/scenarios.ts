import rawOrder from '../data/order.json';
import type {
  OrderData,
  OrderItem,
  Scenario,
  ScenarioId,
  ScenarioInvoice,
  StepId,
} from './types';

export const order = rawOrder as OrderData;

/**
 * Мок-данные для демонстрации полного предложения (10 из 10).
 * В исходной учебной заявке позиция 10 ожидает подбора; цена, артикул и срок
 * придуманы для прототипа и помечены в README.
 */
export const MOCK_TENTH_ITEM: OrderItem = {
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

export const STEP_ORDER: StepId[] = [
  'received',
  'matching',
  'offer',
  'shipment',
  'shipped',
];

export const SCENARIO_IDS: ScenarioId[] = [
  'received',
  'matching',
  'offer',
  'confirmed',
  'shipment',
  'shipped',
];

export const DEFAULT_SCENARIO_ID: ScenarioId = 'matching';

const baseItems: OrderItem[] = order.items;

const allPendingItems: OrderItem[] = baseItems.map((item) => ({
  ...item,
  supplierName: null,
  supplierSku: null,
  unitPriceKopecks: null,
  lineTotalKopecks: null,
  shippingEta: null,
  status: 'pending',
}));

const fullItems: OrderItem[] = baseItems.map((item) =>
  item.id === MOCK_TENTH_ITEM.id ? MOCK_TENTH_ITEM : item,
);

const partialInvoice: ScenarioInvoice = {
  url: '/materials/invoice-demo.pdf',
  downloadName: 'Gector-Sale-schet-DEMO-853933.pdf',
  scope: 'partial',
  paid: false,
  includedCount: 9,
};

const fullInvoiceUnpaid: ScenarioInvoice = {
  url: '/materials/invoice-demo-10.pdf',
  downloadName: 'Gector-Sale-schet-DEMO-853933-10-pozicii.pdf',
  scope: 'full',
  paid: false,
  includedCount: 10,
};

const fullInvoicePaid: ScenarioInvoice = {
  url: '/materials/invoice-demo-10-paid.pdf',
  downloadName: 'Gector-Sale-schet-DEMO-853933-10-pozicii-oplachen.pdf',
  scope: 'full',
  paid: true,
  includedCount: 10,
};

const scenarios: Record<ScenarioId, Scenario> = {
  received: {
    id: 'received',
    step: 'received',
    payment: 'not_issued',
    items: allPendingItems,
    invoice: null,
    action: 'none',
    confirmed: false,
  },
  matching: {
    id: 'matching',
    step: 'matching',
    payment: 'unpaid',
    items: baseItems,
    invoice: partialInvoice,
    action: 'none',
    confirmed: false,
  },
  offer: {
    id: 'offer',
    step: 'offer',
    payment: 'unpaid',
    items: fullItems,
    invoice: fullInvoiceUnpaid,
    action: 'confirm',
    confirmed: false,
  },
  confirmed: {
    id: 'confirmed',
    step: 'offer',
    payment: 'unpaid',
    items: fullItems,
    invoice: fullInvoiceUnpaid,
    action: 'pay',
    confirmed: true,
  },
  shipment: {
    id: 'shipment',
    step: 'shipment',
    payment: 'paid',
    items: fullItems,
    invoice: fullInvoicePaid,
    action: 'none',
    confirmed: true,
  },
  shipped: {
    id: 'shipped',
    step: 'shipped',
    payment: 'paid',
    items: fullItems,
    invoice: fullInvoicePaid,
    action: 'none',
    confirmed: true,
  },
};

export function isScenarioId(value: unknown): value is ScenarioId {
  return typeof value === 'string' && (SCENARIO_IDS as string[]).includes(value);
}

export function getScenario(id: ScenarioId): Scenario {
  return scenarios[id];
}

export function listScenarios(): Scenario[] {
  return SCENARIO_IDS.map((id) => scenarios[id]);
}

/** Возвращает сценарий, в который переходит заявка после действия покупателя. */
export function nextScenarioAfterAction(scenario: Scenario): ScenarioId | null {
  if (scenario.action === 'confirm') return 'confirmed';
  if (scenario.action === 'pay') return 'shipment';
  return null;
}

export function stepIndexOf(step: StepId): number {
  return STEP_ORDER.indexOf(step);
}
