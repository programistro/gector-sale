import type {
  DemoScenarioSummary,
  OrderView,
  Scenario,
  ScenarioId,
  StepId,
} from './types';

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

export function isScenarioId(value: unknown): value is ScenarioId {
  return typeof value === 'string' && (SCENARIO_IDS as string[]).includes(value);
}

export function stepIndexOf(step: StepId): number {
  return STEP_ORDER.indexOf(step);
}

function appendToken(url: string, token?: string): string {
  if (!token) return url;
  const separator = url.includes('?') ? '&' : '?';
  return `${url}${separator}token=${encodeURIComponent(token)}`;
}

/** Преобразует ответ API в view-модель, с которой работают компоненты. */
export function toScenario(view: OrderView, token?: string): Scenario {
  return {
    id: view.scenarioId,
    publicId: view.publicId,
    orderNumber: view.orderNumber,
    step: view.step,
    payment: view.paymentStatus,
    items: view.items,
    invoice: view.invoice
      ? { ...view.invoice, url: appendToken(view.invoice.url, token) }
      : null,
    action: view.action,
    confirmed: view.confirmed,
    payer: view.payer,
    updatedAt: view.updatedAt,
    version: view.version,
  };
}

/** Строит сводку для витрины из ответа /api/demo/scenarios. */
export function scenarioSummaryToView(summary: DemoScenarioSummary): DemoScenarioSummary & {
  id: ScenarioId;
} {
  return { ...summary, id: summary.scenarioId };
}
