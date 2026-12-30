<script setup lang="ts">
import { computed } from 'vue';
import { useI18n } from 'vue-i18n';
import type { Scenario } from '@/domain/types';
import { formatMoney, summarizeItems } from '@/domain/order';
import { compressIds, withBase } from '@/domain/display';
import { order } from '@/domain/scenarios';

const props = defineProps<{ scenario: Scenario }>();
const { t, locale } = useI18n();

const currentLocale = computed<'ru' | 'en'>(() => (locale.value === 'en' ? 'en' : 'ru'));

const summary = computed(() => summarizeItems(props.scenario.items));

const pendingIds = computed(() =>
  props.scenario.items.filter((item) => item.status === 'pending').map((item) => item.id),
);
const pendingLabel = computed(() => compressIds(pendingIds.value));

const totalLabel = computed(() => {
  if (summary.value.noneMatched) return t('order.summary.totalEmpty');
  if (summary.value.allMatched) {
    return t('order.summary.totalAll', { count: summary.value.totalCount });
  }
  return t('order.summary.totalScopedCount', {
    matched: summary.value.matchedCount,
    total: summary.value.totalCount,
  });
});

const totalValue = computed(() =>
  summary.value.noneMatched
    ? '—'
    : formatMoney(summary.value.totalKopecks, currentLocale.value),
);

const progressPercent = computed(() => {
  if (summary.value.totalCount === 0) return 0;
  return Math.round((summary.value.matchedCount / summary.value.totalCount) * 100);
});

const breakdown = computed(() => {
  if (summary.value.allMatched) {
    return t('order.summary.breakdownAll', { total: summary.value.totalCount });
  }
  return t('order.summary.breakdown', {
    matched: summary.value.matchedCount,
    pending: summary.value.pendingCount,
  });
});

const note = computed(() => {
  if (summary.value.noneMatched) return t('order.summary.emptyNote');
  if (summary.value.allMatched) return t('order.summary.allMatchedNote');
  return summary.value.pendingCount === 1
    ? t('order.summary.pendingNote', { ids: pendingLabel.value })
    : t('order.summary.pendingNotePlural', { ids: pendingLabel.value });
});

const noteTone = computed(() => {
  if (summary.value.noneMatched) return 'neutral';
  if (summary.value.allMatched) return 'calm';
  return 'warn';
});

const invoice = computed(() => props.scenario.invoice);

const invoiceNote = computed(() => {
  const current = invoice.value;
  if (!current) return '';
  if (current.scope === 'partial') {
    return t('order.summary.invoicePartial', {
      count: current.includedCount,
      pending: pendingLabel.value,
    });
  }
  const base = t('order.summary.invoiceFull', { count: current.includedCount });
  const payment = current.paid
    ? t('order.summary.invoicePaidNote')
    : t('order.summary.invoiceUnpaidNote');
  return `${base} ${payment}`;
});
</script>

<template>
  <aside class="summary-card" :aria-label="t('order.summary.title')">
    <p class="eyebrow">{{ totalLabel }}</p>
    <p class="summary-amount" :class="{ 'summary-amount--empty': summary.noneMatched }">
      {{ totalValue }}
    </p>

    <div class="summary-progress">
      <div
        class="progress-track"
        role="progressbar"
        :aria-valuenow="summary.matchedCount"
        aria-valuemin="0"
        :aria-valuemax="summary.totalCount"
        :aria-label="
          t('order.summary.progressAria', {
            matched: summary.matchedCount,
            total: summary.totalCount,
          })
        "
      >
        <span class="progress-track__fill" :style="{ width: `${progressPercent}%` }"></span>
      </div>
      <p class="summary-progress__text">{{ breakdown }}</p>
    </div>

    <p class="summary-note" :class="`summary-note--${noteTone}`">
      <svg
        v-if="noteTone === 'warn'"
        viewBox="0 0 20 20"
        width="17"
        height="17"
        fill="none"
        aria-hidden="true"
      >
        <circle cx="10" cy="10" r="7.6" stroke="currentColor" stroke-width="1.6" />
        <path d="M10 6.4v4.3" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" />
        <circle cx="10" cy="13.4" r="0.95" fill="currentColor" />
      </svg>
      <svg
        v-else-if="noteTone === 'calm'"
        viewBox="0 0 20 20"
        width="17"
        height="17"
        fill="none"
        aria-hidden="true"
      >
        <circle cx="10" cy="10" r="7.6" stroke="currentColor" stroke-width="1.6" />
        <path
          d="m6.9 10.2 2.1 2 4.1-4.3"
          stroke="currentColor"
          stroke-width="1.7"
          stroke-linecap="round"
          stroke-linejoin="round"
        />
      </svg>
      <svg v-else viewBox="0 0 20 20" width="17" height="17" fill="none" aria-hidden="true">
        <circle cx="10" cy="10" r="7.6" stroke="currentColor" stroke-width="1.6" />
        <path d="M10 9v4.2" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" />
        <circle cx="10" cy="6.4" r="0.95" fill="currentColor" />
      </svg>
      <span>{{ note }}</span>
    </p>

    <div class="summary-invoice">
      <template v-if="invoice">
        <p class="invoice-title">{{ t('order.summary.invoiceTitle', { number: order.invoice.number }) }}</p>
        <p class="invoice-note">{{ invoiceNote }}</p>
        <a
          class="btn btn--primary btn--block invoice-download"
          :href="withBase(invoice.url)"
          :download="invoice.downloadName"
          type="application/pdf"
        >
          <svg viewBox="0 0 20 20" width="18" height="18" fill="none" aria-hidden="true">
            <path
              d="M10 3.6v9.2m0 0 3.4-3.4M10 12.8 6.6 9.4M4 15.6h12"
              stroke="currentColor"
              stroke-width="1.8"
              stroke-linecap="round"
              stroke-linejoin="round"
            />
          </svg>
          <span>{{ t('order.summary.download') }}</span>
          <span class="invoice-download__hint">{{ t('order.summary.downloadHint') }}</span>
        </a>
        <p class="fineprint">{{ t('order.summary.trainingWarning') }}</p>
      </template>

      <template v-else>
        <p class="invoice-title invoice-title--muted">{{ t('order.summary.invoiceNoneTitle') }}</p>
        <p class="invoice-note">{{ t('order.summary.invoiceNoneText') }}</p>
      </template>
    </div>
  </aside>
</template>

<style scoped>
.summary-card {
  position: sticky;
  top: calc(var(--header-h) + 18px);
  padding: 24px;
  background: var(--surface-strong);
  border: 1px solid var(--line);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-card);
}

.summary-amount {
  margin-top: 8px;
  font-size: clamp(2.1rem, 3.6vw, 2.65rem);
  font-weight: 800;
  line-height: 1.05;
  letter-spacing: -0.045em;
  font-variant-numeric: tabular-nums;
  color: var(--ink);
  overflow-wrap: anywhere;
}

.summary-amount--empty {
  color: var(--muted-light);
  letter-spacing: 0;
}

.summary-progress {
  margin-top: 16px;
}

.progress-track {
  height: 8px;
  border-radius: 99px;
  background: #eae5d8;
  overflow: hidden;
}

.progress-track__fill {
  display: block;
  height: 100%;
  border-radius: inherit;
  background: linear-gradient(90deg, var(--brand-2), var(--brand-3));
  transition: width 0.35s ease;
}

.summary-progress__text {
  margin-top: 7px;
  font-size: 0.82rem;
  font-weight: 650;
  color: var(--muted);
}

.summary-note {
  display: flex;
  align-items: flex-start;
  gap: 8px;
  margin-top: 16px;
  padding: 11px 12px;
  border: 1px solid var(--line);
  border-radius: 12px;
  background: #f5f2ea;
  font-size: 0.82rem;
  line-height: 1.45;
  color: var(--ink-soft);
}

.summary-note svg {
  flex: none;
  margin-top: 1px;
}

.summary-note--warn {
  border-color: var(--accent-line);
  background: var(--accent-soft);
  color: #6f4319;
}

.summary-note--calm {
  border-color: var(--ok-line);
  background: var(--ok-soft);
  color: #1d5441;
}

.summary-invoice {
  margin-top: 20px;
  padding-top: 18px;
  border-top: 1px solid var(--line);
}

.invoice-title {
  font-size: 1rem;
  font-weight: 800;
  letter-spacing: -0.015em;
  color: var(--ink);
}

.invoice-title--muted {
  color: var(--ink-soft);
}

.invoice-note {
  margin-top: 4px;
  font-size: 0.83rem;
  line-height: 1.45;
  color: var(--muted);
}

.invoice-download {
  margin-top: 14px;
  padding-inline: 14px;
  flex-wrap: wrap;
  row-gap: 2px;
}

.invoice-download__hint {
  font-size: 0.7rem;
  font-weight: 600;
  opacity: 0.72;
}

.fineprint {
  margin-top: 10px;
  font-size: 0.72rem;
  line-height: 1.4;
  color: var(--muted);
}

@media (max-width: 960px) {
  .summary-card {
    position: static;
  }
}
</style>
