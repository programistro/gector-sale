<script setup lang="ts">
import { computed } from 'vue';
import { useI18n } from 'vue-i18n';
import type { OrderItem } from '@/domain/types';
import { formatMoney, summarizeItems } from '@/domain/order';
import { ETA_KEY_BY_TEXT, pad2 } from '@/domain/display';

const props = defineProps<{ items: OrderItem[] }>();
const { t, locale } = useI18n();

const currentLocale = computed<'ru' | 'en'>(() => (locale.value === 'en' ? 'en' : 'ru'));
const summary = computed(() => summarizeItems(props.items));

function unitLabel(unit: string): string {
  return unit === 'шт.' ? t('units.pcs') : unit;
}

function etaLabel(eta: string | null): string {
  if (!eta) return t('order.items.pendingEta');
  const key = ETA_KEY_BY_TEXT[eta];
  return key ? t(`eta.${key}`) : eta;
}

function amountLabel(kopecks: number | null): string {
  return kopecks === null ? t('order.items.pendingPrice') : formatMoney(kopecks, currentLocale.value);
}
</script>

<template>
  <section class="items-panel" aria-labelledby="items-title">
    <header class="items-head">
      <div>
        <h2 id="items-title">{{ t('order.items.title') }}</h2>
        <p class="items-sub">{{ t('order.items.subtitle') }}</p>
      </div>
      <span class="chip chip--neutral items-counter">
        {{ t('order.items.counter', { matched: summary.matchedCount, total: summary.totalCount }) }}
      </span>
    </header>

    <p v-if="currentLocale === 'en'" class="names-note">{{ t('order.items.namesNote') }}</p>

    <ol class="items-list">
      <li v-for="item in items" :key="item.id" class="items-list__item">
        <article
          class="item"
          :class="{ 'item--pending': item.status === 'pending' }"
          :aria-label="t('order.items.itemAria', { id: item.id, name: item.clientName })"
        >
          <div class="item__map">
            <div class="item__block item__block--client">
              <p class="item__label">
                <span class="item__index" aria-hidden="true">{{ pad2(item.id) }}</span>
                {{ t('order.items.yourRequest') }}
              </p>
              <h3 class="item__name">{{ item.clientName }}</h3>
            </div>

            <div class="item__arrow" aria-hidden="true">
              <svg viewBox="0 0 24 24" width="20" height="20" fill="none">
                <path
                  d="M4.5 12h14m0 0-4.6-4.6M18.5 12l-4.6 4.6"
                  stroke="currentColor"
                  stroke-width="1.7"
                  stroke-linecap="round"
                  stroke-linejoin="round"
                />
              </svg>
            </div>

            <div v-if="item.status === 'matched'" class="item__block item__block--supplier">
              <div class="item__label-row">
                <p class="item__label">{{ t('order.items.supplierOffer') }}</p>
                <span class="chip chip--ok">
                  <svg viewBox="0 0 12 12" width="12" height="12" fill="none" aria-hidden="true">
                    <path
                      d="M2.4 6.3 4.9 8.7 9.6 3.6"
                      stroke="currentColor"
                      stroke-width="1.8"
                      stroke-linecap="round"
                      stroke-linejoin="round"
                    />
                  </svg>
                  {{ t('order.items.matched') }}
                </span>
              </div>
              <h4 class="item__name item__name--supplier">{{ item.supplierName }}</h4>
              <p class="item__sku">{{ t('order.items.sku', { sku: item.supplierSku }) }}</p>
            </div>

            <div v-else class="item__block item__block--pending">
              <div class="item__label-row">
                <p class="item__label">{{ t('order.items.supplierOffer') }}</p>
                <span class="chip chip--pending">
                  <span class="pending-dot" aria-hidden="true"></span>
                  {{ t('order.items.pendingChip') }}
                </span>
              </div>
              <p class="item__pending-title">{{ t('order.items.pendingTitle') }}</p>
              <p class="item__pending-text">{{ t('order.items.pendingText') }}</p>
            </div>
          </div>

          <dl v-if="item.status === 'matched'" class="item__meta">
            <div class="meta-cell">
              <dt>{{ t('order.items.qtyLabel') }}</dt>
              <dd>{{ item.quantity }} {{ unitLabel(item.unit) }}</dd>
            </div>
            <div class="meta-cell">
              <dt>{{ t('order.items.priceLabel') }}</dt>
              <dd class="mono">{{ amountLabel(item.unitPriceKopecks) }}</dd>
            </div>
            <div class="meta-cell meta-cell--sum">
              <dt>{{ t('order.items.sumLabel') }}</dt>
              <dd class="mono">{{ amountLabel(item.lineTotalKopecks) }}</dd>
            </div>
            <div class="meta-cell meta-cell--eta">
              <dt>{{ t('order.items.etaLabel') }}</dt>
              <dd>{{ etaLabel(item.shippingEta) }}</dd>
            </div>
          </dl>

          <dl v-else class="item__meta item__meta--pending">
            <div class="meta-cell">
              <dt>{{ t('order.items.qtyLabel') }}</dt>
              <dd>{{ item.quantity }} {{ unitLabel(item.unit) }}</dd>
            </div>
            <div class="meta-cell">
              <dt>{{ t('order.items.priceLabel') }}</dt>
              <dd class="mono">{{ t('order.items.pendingPrice') }}</dd>
            </div>
            <div class="meta-cell meta-cell--sum">
              <dt>{{ t('order.items.sumLabel') }}</dt>
              <dd class="mono">{{ t('order.items.pendingPrice') }}</dd>
            </div>
            <div class="meta-cell meta-cell--eta">
              <dt>{{ t('order.items.etaLabel') }}</dt>
              <dd>{{ t('order.items.pendingEta') }}</dd>
            </div>
          </dl>
        </article>
      </li>
    </ol>
  </section>
</template>

<style scoped>
.items-panel {
  background: var(--surface-strong);
  border: 1px solid var(--line);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-card);
  overflow: hidden;
}

.items-head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 12px 16px;
  flex-wrap: wrap;
  padding: 24px 24px 20px;
}

.items-head > div {
  flex: 1 1 280px;
  min-width: 0;
}

.items-head h2 {
  font-size: 1.3rem;
  font-weight: 800;
  letter-spacing: -0.025em;
  line-height: 1.2;
}

.items-sub {
  margin-top: 5px;
  max-width: 62ch;
  font-size: 0.88rem;
  line-height: 1.45;
  color: var(--muted);
}

.items-counter {
  flex: none;
  margin-top: 2px;
  padding: 6px 12px;
  font-size: 12px;
}

.names-note {
  margin: -6px 24px 16px;
  padding: 10px 12px;
  border-radius: 10px;
  background: #f5f2ea;
  font-size: 0.8rem;
  line-height: 1.45;
  color: var(--muted);
}

.items-list {
  border-top: 1px solid var(--line);
}

.items-list__item + .items-list__item {
  border-top: 1px solid var(--line);
}

.item {
  padding: 22px 24px;
  transition: background-color 0.15s ease;
}

.item--pending {
  background: linear-gradient(180deg, #fbf9f2 0%, #fcfbf7 100%);
}

.item__map {
  display: grid;
  grid-template-columns: minmax(0, 1fr) 34px minmax(0, 1.08fr);
  align-items: stretch;
}

.item__block {
  min-width: 0;
}

.item__block--client {
  padding: 2px 4px 2px 0;
}

.item__block--supplier {
  padding: 13px 15px 14px;
  border: 1px solid #d5e4dc;
  border-radius: 16px;
  background: var(--brand-tint);
}

.item__block--pending {
  padding: 13px 15px 14px;
  border: 1px dashed var(--pending-line);
  border-radius: 16px;
  background: var(--pending-bg);
}

.item__label-row {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
  flex-wrap: wrap;
}

.item__label {
  display: flex;
  align-items: center;
  gap: 8px;
  font-size: 11px;
  font-weight: 750;
  letter-spacing: 0.075em;
  text-transform: uppercase;
  color: var(--muted);
  line-height: 1.4;
}

.item__index {
  display: inline-grid;
  place-items: center;
  min-width: 26px;
  height: 20px;
  padding: 0 5px;
  border-radius: 6px;
  background: #ece7db;
  color: var(--ink-soft);
  font-size: 10.5px;
  font-weight: 800;
  letter-spacing: 0.03em;
  font-variant-numeric: tabular-nums;
}

.item__arrow {
  display: flex;
  align-items: center;
  justify-content: center;
  color: #ada492;
}

.item__name {
  margin-top: 7px;
  font-size: 1.02rem;
  font-weight: 750;
  line-height: 1.35;
  letter-spacing: -0.012em;
  color: var(--ink);
  overflow-wrap: break-word;
  text-wrap: pretty;
}

.item__name--supplier {
  margin-top: 6px;
  font-size: 0.98rem;
  font-weight: 700;
  color: #16352e;
}

.item__sku {
  display: inline-block;
  margin-top: 9px;
  padding: 2px 8px;
  border-radius: 6px;
  border: 1px solid #d3e0d9;
  background: rgba(255, 255, 255, 0.68);
  font-size: 0.72rem;
  font-weight: 650;
  letter-spacing: 0.02em;
  color: var(--muted);
  font-variant-numeric: tabular-nums;
}

.item__pending-title {
  margin-top: 6px;
  font-size: 0.95rem;
  font-weight: 750;
  line-height: 1.35;
  color: #3c3322;
}

.item__pending-text {
  margin-top: 4px;
  max-width: 48ch;
  font-size: 0.82rem;
  line-height: 1.45;
  color: #66593f;
}

.pending-dot {
  width: 7px;
  height: 7px;
  border-radius: 50%;
  background: var(--pending-ink);
  animation: pending-pulse 1.9s ease-in-out infinite;
}

@keyframes pending-pulse {
  0%,
  100% {
    opacity: 0.35;
    transform: scale(0.85);
  }
  50% {
    opacity: 1;
    transform: scale(1);
  }
}

.item__meta {
  display: grid;
  grid-template-columns: 0.85fr 1fr 1.15fr 1.7fr;
  gap: 12px 18px;
  margin-top: 16px;
  padding-top: 14px;
  border-top: 1px solid var(--line);
}

.item__meta--pending {
  border-top-style: dashed;
  border-top-color: var(--line-strong);
}

.meta-cell {
  min-width: 0;
}

.meta-cell dt {
  font-size: 10.5px;
  font-weight: 750;
  letter-spacing: 0.07em;
  text-transform: uppercase;
  color: var(--muted);
  line-height: 1.4;
}

.meta-cell dd {
  margin-top: 3px;
  font-size: 0.92rem;
  font-weight: 650;
  line-height: 1.35;
  color: var(--ink);
  overflow-wrap: break-word;
}

.meta-cell--sum dd {
  font-size: 1.02rem;
  font-weight: 800;
  letter-spacing: -0.01em;
}

.meta-cell--eta dd {
  font-size: 0.85rem;
  font-weight: 600;
  color: var(--ink-soft);
}

.item__meta--pending dd {
  color: var(--muted);
  font-weight: 600;
}

@media (max-width: 720px) {
  .items-head {
    padding: 20px 16px 16px;
  }

  .names-note {
    margin-inline: 16px;
  }

  .item {
    padding: 18px 16px;
  }

  .item__map {
    grid-template-columns: minmax(0, 1fr);
  }

  .item__arrow {
    justify-content: flex-start;
    padding: 6px 0 6px 2px;
    color: var(--line-strong);
  }

  .item__arrow svg {
    transform: rotate(90deg);
  }

  .item__meta {
    grid-template-columns: 1fr 1fr;
    gap: 12px 16px;
  }

  .meta-cell--eta {
    grid-column: 1 / -1;
  }
}

@media (max-width: 340px) {
  .item__meta {
    grid-template-columns: 1fr;
  }

  .meta-cell--eta {
    grid-column: auto;
  }
}
</style>
