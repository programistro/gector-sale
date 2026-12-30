import type { OrderItem } from './types';

export interface OrderSummary {
  matchedCount: number;
  pendingCount: number;
  totalCount: number;
  totalKopecks: number;
  allMatched: boolean;
  noneMatched: boolean;
}

export function getLineTotal(item: OrderItem): number | null {
  if (item.lineTotalKopecks !== null) return item.lineTotalKopecks;
  if (item.unitPriceKopecks !== null) return item.unitPriceKopecks * item.quantity;
  return null;
}

export function summarizeItems(items: OrderItem[]): OrderSummary {
  const matched = items.filter((item) => item.status === 'matched');
  const totalKopecks = matched.reduce((sum, item) => sum + (getLineTotal(item) ?? 0), 0);

  return {
    matchedCount: matched.length,
    pendingCount: items.length - matched.length,
    totalCount: items.length,
    totalKopecks,
    allMatched: matched.length === items.length && items.length > 0,
    noneMatched: matched.length === 0,
  };
}

function hasKopecksPart(kopecks: number): boolean {
  return Math.abs(kopecks % 100) !== 0;
}

/** Форматирует сумму в копейках в рубли для выбранной локали интерфейса. */
export function formatMoney(kopecks: number, locale: 'ru' | 'en'): string {
  const fractionDigits = hasKopecksPart(kopecks) ? 2 : 0;
  return new Intl.NumberFormat(locale === 'ru' ? 'ru-RU' : 'en-US', {
    style: 'currency',
    currency: 'RUB',
    currencyDisplay: 'narrowSymbol',
    minimumFractionDigits: fractionDigits,
    maximumFractionDigits: fractionDigits,
  }).format(kopecks / 100);
}

/** Форматирует сумму в копейках без символа валюты (для ячеек и документов). */
export function formatAmount(kopecks: number, locale: 'ru' | 'en'): string {
  const fractionDigits = hasKopecksPart(kopecks) ? 2 : 0;
  return new Intl.NumberFormat(locale === 'ru' ? 'ru-RU' : 'en-US', {
    minimumFractionDigits: fractionDigits,
    maximumFractionDigits: fractionDigits,
  }).format(kopecks / 100);
}
