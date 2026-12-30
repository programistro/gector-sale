/**
 * Генерирует учебные счета для демо-состояний «Предложение готово»
 * и «Передано в отгрузку / Отгружено» (10 позиций).
 *
 * Исходный приложенный счёт invoice-demo.pdf (9 позиций) не изменяется.
 * Запуск: npm run generate:invoices
 */
import fs from 'node:fs';
import path from 'node:path';
import { fileURLToPath } from 'node:url';
import { PDFDocument, rgb } from 'pdf-lib';
import fontkit from '@pdf-lib/fontkit';

const __dirname = path.dirname(fileURLToPath(import.meta.url));
const root = path.resolve(__dirname, '..');

const order = JSON.parse(fs.readFileSync(path.join(root, 'src/data/order.json'), 'utf8'));
const mockTenth = {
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

const items = order.items.map((item) => (item.id === 10 ? mockTenth : item));
const totalKopecks = items.reduce((sum, item) => sum + item.lineTotalKopecks, 0);
const expectedTotal = 13_636_600;
if (totalKopecks !== expectedTotal) {
  throw new Error(`Неожиданный итог: ${totalKopecks}, ожидалось ${expectedTotal}`);
}

const PAGE_WIDTH = 595.28;
const PAGE_HEIGHT = 841.89;
const MARGIN = 42;
const CONTENT_WIDTH = PAGE_WIDTH - MARGIN * 2;

const colors = {
  ink: rgb(0.08, 0.13, 0.11),
  muted: rgb(0.37, 0.43, 0.4),
  brand: rgb(0.07, 0.25, 0.21),
  line: rgb(0.85, 0.84, 0.79),
  brandTint: rgb(0.93, 0.96, 0.945),
  warnBg: rgb(0.99, 0.94, 0.87),
  warnInk: rgb(0.42, 0.24, 0.07),
  white: rgb(1, 1, 1),
};

const regularBytes = fs.readFileSync(path.join(__dirname, 'fonts/NotoSans-Regular.ttf'));
const boldBytes = fs.readFileSync(path.join(__dirname, 'fonts/NotoSans-Bold.ttf'));

const moneyFormat = new Intl.NumberFormat('ru-RU', {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

function moneyFromKopecks(kopecks) {
  return moneyFormat.format(kopecks / 100);
}

function wrapText(text, font, size, maxWidth) {
  const words = text.split(/\s+/).filter(Boolean);
  const lines = [];
  let current = '';
  for (const word of words) {
    const candidate = current ? `${current} ${word}` : word;
    if (font.widthOfTextAtSize(candidate, size) <= maxWidth) {
      current = candidate;
    } else {
      if (current) lines.push(current);
      current = word;
    }
  }
  if (current) lines.push(current);
  return lines;
}

async function buildInvoice({ paid, outputFile }) {
  const pdf = await PDFDocument.create();
  pdf.registerFontkit(fontkit);
  pdf.setTitle('Учебный счёт DEMO-853933 (10 позиций)');
  pdf.setAuthor('Gector Sale — учебные материалы');
  pdf.setSubject('Учебный документ. Не для реальных платежей.');
  pdf.setCreator('Gector Sale invoice generator');

  const regular = await pdf.embedFont(regularBytes, { subset: true });
  const bold = await pdf.embedFont(boldBytes, { subset: true });
  const page = pdf.addPage([PAGE_WIDTH, PAGE_HEIGHT]);

  const text = (value, x, y, { font = regular, size = 9, color = colors.ink } = {}) => {
    page.drawText(value, { x, y, size, font, color });
  };
  const textRight = (value, rightX, y, opts = {}) => {
    const font = opts.font ?? regular;
    const size = opts.size ?? 9;
    const width = font.widthOfTextAtSize(value, size);
    text(value, rightX - width, y, opts);
  };
  const textCenter = (value, centerX, y, opts = {}) => {
    const font = opts.font ?? regular;
    const size = opts.size ?? 9;
    const width = font.widthOfTextAtSize(value, size);
    text(value, centerX - width / 2, y, opts);
  };

  // Шапка
  text('УЧЕБНЫЙ СЧЁТ', MARGIN, 790, { font: bold, size: 18, color: colors.ink });
  text(`DEMO-853933 / Заявка № ${order.number}`, MARGIN, 774, {
    size: 9.5,
    color: colors.muted,
  });
  textRight('Gector Sale', PAGE_WIDTH - MARGIN, 792, {
    font: bold,
    size: 11,
    color: colors.brand,
  });
  textRight('Учебный документ', PAGE_WIDTH - MARGIN, 776, {
    size: 8.5,
    color: colors.muted,
  });
  page.drawLine({
    start: { x: MARGIN, y: 762 },
    end: { x: PAGE_WIDTH - MARGIN, y: 762 },
    thickness: 1.2,
    color: colors.brand,
  });

  // Предупреждение
  page.drawRectangle({
    x: MARGIN,
    y: 735,
    width: CONTENT_WIDTH,
    height: 18,
    color: colors.warnBg,
  });
  text('ВЫМЫШЛЕННЫЕ ДАННЫЕ. НЕ ДЛЯ РЕАЛЬНЫХ ПЛАТЕЖЕЙ.', MARGIN + 8, 741, {
    font: bold,
    size: 8.2,
    color: colors.warnInk,
  });

  // Реквизиты
  let y = 716;
  const metaLines = [
    ['Поставщик: ', 'Gector Sale (вымышленная торговая компания).'],
    ['Плательщик: ', `${order.payer.name}`],
    [
      '',
      `ИНН ${order.payer.inn} / КПП ${order.payer.kpp} · ${order.payer.address} · ${order.payer.email}`,
    ],
    ['', 'Банковские реквизиты не указаны: документ учебный.'],
  ];
  for (const [label, value] of metaLines) {
    let x = MARGIN;
    if (label) {
      text(label, x, y, { font: bold, size: 9, color: colors.ink });
      x += bold.widthOfTextAtSize(label, 9);
    }
    text(value, x, y, { size: 9, color: colors.ink });
    y -= 13;
  }

  // Таблица позиций
  const colNo = MARGIN + 6;
  const colName = MARGIN + 28;
  const nameWidth = 248;
  const colQtyRight = 384;
  const colPriceRight = 470;
  const colSumRight = PAGE_WIDTH - MARGIN;

  const tableTop = y - 8;
  const headerHeight = 22;
  page.drawRectangle({
    x: MARGIN,
    y: tableTop - headerHeight,
    width: CONTENT_WIDTH,
    height: headerHeight,
    color: colors.brand,
  });
  const headerY = tableTop - 14.5;
  text('№', colNo, headerY, { font: bold, size: 8, color: colors.white });
  text('Товар поставщика', colName, headerY, { font: bold, size: 8, color: colors.white });
  textRight('Кол-во', colQtyRight, headerY, { font: bold, size: 8, color: colors.white });
  textRight('Цена, руб.', colPriceRight, headerY, { font: bold, size: 8, color: colors.white });
  textRight('Сумма, руб.', colSumRight, headerY, { font: bold, size: 8, color: colors.white });

  let tableY = tableTop - headerHeight;
  const nameSize = 8.4;
  const lineHeight = 10.6;

  items.forEach((item, index) => {
    const nameLines = wrapText(item.supplierName, regular, nameSize, nameWidth);
    const rowHeight = Math.max(24, nameLines.length * lineHeight + 10);

    if (index % 2 === 1) {
      page.drawRectangle({
        x: MARGIN,
        y: tableY - rowHeight,
        width: CONTENT_WIDTH,
        height: rowHeight,
        color: rgb(0.975, 0.972, 0.96),
      });
    }

    const firstLineY = tableY - 12.5;
    text(String(item.id), colNo, firstLineY, { size: 8.4, color: colors.muted });
    nameLines.forEach((line, lineIndex) => {
      text(line, colName, firstLineY - lineIndex * lineHeight, { size: nameSize });
    });
    textRight(`${item.quantity} ${item.unit}`, colQtyRight, firstLineY, { size: 8.4 });
    textRight(moneyFromKopecks(item.unitPriceKopecks), colPriceRight, firstLineY, { size: 8.4 });
    textRight(moneyFromKopecks(item.lineTotalKopecks), colSumRight, firstLineY, {
      size: 8.4,
      font: bold,
    });

    tableY -= rowHeight;
    page.drawLine({
      start: { x: MARGIN, y: tableY },
      end: { x: PAGE_WIDTH - MARGIN, y: tableY },
      thickness: 0.5,
      color: colors.line,
    });
  });

  // Итог
  let summaryY = tableY - 24;
  page.drawLine({
    start: { x: 330, y: summaryY + 9 },
    end: { x: PAGE_WIDTH - MARGIN, y: summaryY + 9 },
    thickness: 0.8,
    color: colors.brand,
  });
  textRight('Итого к оплате:', 430, summaryY, { font: bold, size: 10.5 });
  textRight(`${moneyFromKopecks(totalKopecks)} руб.`, colSumRight, summaryY - 1, {
    font: bold,
    size: 13,
    color: colors.brand,
  });
  summaryY -= 14;
  textRight('Учебная сумма; отдельное начисление НДС не предусмотрено.', colSumRight, summaryY, {
    size: 8,
    color: colors.muted,
  });

  // Примечания
  let notesY = summaryY - 24;
  const notes = [
    'В счёт включены все 10 подобранных позиций. Сроки отгрузки по каждой позиции приведены в кабинете покупателя.',
    `Статус оплаты: ${paid ? 'оплачено (учебно)' : 'не оплачено'}.`,
    'Позиция 10 подобрана в демо-режиме: данные носят учебный характер.',
  ];
  for (const note of notes) {
    const lines = wrapText(note, regular, 8.5, CONTENT_WIDTH);
    for (const line of lines) {
      text(line, MARGIN, notesY, { size: 8.5, color: colors.muted });
      notesY -= 11.5;
    }
    notesY -= 3;
  }

  // Подвал
  page.drawLine({
    start: { x: MARGIN, y: 56 },
    end: { x: PAGE_WIDTH - MARGIN, y: 56 },
    thickness: 0.5,
    color: colors.line,
  });
  text('Учебный документ / Вымышленные реквизиты / Не для реальных платежей', MARGIN, 42, {
    size: 7.5,
    color: colors.muted,
  });
  textRight('1', PAGE_WIDTH - MARGIN, 42, { size: 7.5, color: colors.muted });

  const bytes = await pdf.save();
  const outPath = path.join(root, 'public/materials', outputFile);
  fs.writeFileSync(outPath, bytes);
  console.log(`Сгенерирован ${path.relative(root, outPath)} (${bytes.length} байт)`);
}

await buildInvoice({ paid: false, outputFile: 'invoice-demo-10.pdf' });
await buildInvoice({ paid: true, outputFile: 'invoice-demo-10-paid.pdf' });
console.log(`Итог по 10 позициям: ${moneyFromKopecks(totalKopecks)} руб.`);
