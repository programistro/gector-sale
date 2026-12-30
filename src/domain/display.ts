/** Технические помощники отображения: ETA, диапазоны номеров, базовый путь ассетов. */

export const ETA_KEY_BY_TEXT: Record<string, string> = {
  '2-3 рабочих дня после оплаты': 'days23',
  '5-7 рабочих дней после оплаты': 'days57',
  '3-5 рабочих дней после оплаты': 'days35',
};

export function compressIds(ids: number[]): string {
  const sorted = [...ids].sort((a, b) => a - b);
  if (sorted.length === 0) return '';
  const parts: string[] = [];
  let start = sorted[0];
  let prev = sorted[0];
  const flush = () => {
    parts.push(start === prev ? String(start) : `${start}–${prev}`);
  };
  for (let i = 1; i < sorted.length; i += 1) {
    if (sorted[i] === prev + 1) {
      prev = sorted[i];
    } else {
      flush();
      start = sorted[i];
      prev = sorted[i];
    }
  }
  flush();
  return parts.join(', ');
}

export function pad2(value: number): string {
  return String(value).padStart(2, '0');
}

/** Добавляет базовый путь сборки к абсолютному пути публичного файла. */
export function withBase(path: string): string {
  const base = import.meta.env.BASE_URL ?? '/';
  return `${base.replace(/\/$/, '')}/${path.replace(/^\//, '')}`;
}
