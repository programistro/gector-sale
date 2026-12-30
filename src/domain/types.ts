export interface Payer {
  name: string;
  inn: string;
  kpp: string;
  address: string;
  email: string;
  isFictional: boolean;
  note: string;
}

export type ItemStatus = 'matched' | 'pending';

export interface OrderItem {
  id: number;
  clientName: string;
  supplierName: string | null;
  supplierSku: string | null;
  quantity: number;
  unit: string;
  unitPriceKopecks: number | null;
  lineTotalKopecks: number | null;
  shippingEta: string | null;
  status: ItemStatus;
}

/** Этапы обработки заявки — то, что видит покупатель в трекере. */
export type StepId = 'received' | 'matching' | 'offer' | 'shipment' | 'shipped';

/** Статус оплаты живёт отдельно от обработки заявки. */
export type PaymentState = 'not_issued' | 'unpaid' | 'paid';

export type ScenarioId =
  | 'received'
  | 'matching'
  | 'offer'
  | 'confirmed'
  | 'shipment'
  | 'shipped';

export type BuyerAction = 'none' | 'confirm' | 'pay';

export interface OrderSummary {
  matchedCount: number;
  pendingCount: number;
  totalCount: number;
  totalKopecks: number;
  allMatched: boolean;
  noneMatched: boolean;
}

export interface Invoice {
  number: string;
  downloadName: string;
  url: string;
  scope: 'partial' | 'full';
  paid: boolean;
  includedCount: number;
  totalKopecks?: number;
  version?: number;
  issuedAt?: string;
}

/** Ответ API GET /api/orders/{publicId}. */
export interface OrderView {
  publicId: string;
  orderNumber: string;
  scenarioId: ScenarioId;
  step: StepId;
  paymentStatus: PaymentState;
  confirmed: boolean;
  action: BuyerAction;
  items: OrderItem[];
  summary: OrderSummary;
  payer: Payer;
  invoice: Invoice | null;
  updatedAt: string;
  version: number;
}

/** Элемент ответа GET /api/demo/scenarios. */
export interface DemoScenarioSummary {
  key: string;
  publicId: string;
  orderNumber: string;
  scenarioId: ScenarioId;
  step: StepId;
  paymentStatus: PaymentState;
  confirmed: boolean;
  action: BuyerAction;
  matchedCount: number;
  pendingCount: number;
  totalCount: number;
  totalKopecks: number;
  allMatched: boolean;
  noneMatched: boolean;
}

/** View-модель экрана заявки, собранная из ответа API. */
export interface Scenario {
  id: ScenarioId;
  publicId: string;
  orderNumber: string;
  step: StepId;
  payment: PaymentState;
  items: OrderItem[];
  invoice: Invoice | null;
  action: BuyerAction;
  /** Предложение подтверждено покупателем, но ещё не оплачено. */
  confirmed: boolean;
  payer: Payer;
  updatedAt: string;
  version: number;
}
