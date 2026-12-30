export interface Payer {
  name: string;
  inn: string;
  kpp: string;
  address: string;
  email: string;
  isFictional: boolean;
  note: string;
}

export interface InvoiceMeta {
  number: string;
  filename: string;
  url: string;
  isTraining: boolean;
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

export interface OrderData {
  number: string;
  paymentStatus: 'unpaid' | 'paid';
  processedCount: number;
  totalCount: number;
  currency: string;
  totalKopecks: number;
  payer: Payer;
  invoice: InvoiceMeta;
  items: OrderItem[];
  processingNote: string;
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

export interface ScenarioInvoice {
  url: string;
  downloadName: string;
  scope: 'partial' | 'full';
  paid: boolean;
  includedCount: number;
}

export interface Scenario {
  id: ScenarioId;
  step: StepId;
  payment: PaymentState;
  items: OrderItem[];
  invoice: ScenarioInvoice | null;
  action: BuyerAction;
  /** Предложение подтверждено покупателем, но ещё не оплачено. */
  confirmed: boolean;
}
