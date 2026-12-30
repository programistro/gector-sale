<script setup lang="ts">
import { computed, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import StatusStepper from '@/components/StatusStepper.vue';
import PaymentBadge from '@/components/PaymentBadge.vue';
import ActionPanel from '@/components/ActionPanel.vue';
import OrderSummary from '@/components/OrderSummary.vue';
import OrderItems from '@/components/OrderItems.vue';
import BuyerDetails from '@/components/BuyerDetails.vue';
import {
  DEFAULT_SCENARIO_ID,
  getScenario,
  isScenarioId,
  nextScenarioAfterAction,
  order,
} from '@/domain/scenarios';
import type { ScenarioId } from '@/domain/types';

const route = useRoute();
const router = useRouter();
const { t } = useI18n();

const scenarioId = computed<ScenarioId>(() => {
  const raw = route.query.state;
  return isScenarioId(raw) ? raw : DEFAULT_SCENARIO_ID;
});

const scenario = computed(() => getScenario(scenarioId.value));

watch(
  scenarioId,
  (id) => {
    if (route.query.state !== id) {
      router.replace({ path: '/order', query: { ...route.query, state: id } }).catch(() => {});
    }
  },
  { immediate: true },
);

function advanceScenario() {
  const next = nextScenarioAfterAction(scenario.value);
  if (!next) return;
  router.replace({ path: '/order', query: { ...route.query, state: next } }).catch(() => {});
}
</script>

<template>
  <main id="main" class="order-page">
    <div class="container">
      <div class="order-topline">
        <RouterLink to="/" class="back-link">
          <svg viewBox="0 0 20 20" width="16" height="16" fill="none" aria-hidden="true">
            <path
              d="M12 4.5 6.5 10l5.5 5.5"
              stroke="currentColor"
              stroke-width="1.8"
              stroke-linecap="round"
              stroke-linejoin="round"
            />
          </svg>
          {{ t('common.toScenarios') }}
        </RouterLink>
        <span class="demo-pill">
          {{ t('order.demoScenario', { name: t(`scenarios.${scenario.id}.name`) }) }}
        </span>
      </div>

      <section class="status-hero">
        <div class="status-hero__head">
          <div class="status-hero__copy">
            <p class="eyebrow eyebrow--light">
              {{ t('order.eyebrow', { number: order.number }) }}
            </p>
            <h1>{{ t(`order.hero.${scenario.id}.title`) }}</h1>
            <p class="status-hero__lead">
              {{ t(`order.hero.${scenario.id}.lead`, { number: order.number }) }}
            </p>
          </div>

          <div class="status-hero__payment">
            <p class="status-hero__label">{{ t('order.paymentLabel') }}</p>
            <PaymentBadge :payment="scenario.payment" />
            <p class="status-hero__training">
              {{ t('common.training') }} · {{ t('common.notForPayment') }}
            </p>
          </div>
        </div>

        <StatusStepper :step="scenario.step" :confirmed="scenario.confirmed" />
      </section>

      <ActionPanel :scenario="scenario" @confirm="advanceScenario" @pay="advanceScenario" />

      <div class="order-layout">
        <OrderSummary :scenario="scenario" class="order-layout__aside" />
        <div class="order-layout__main">
          <OrderItems :items="scenario.items" />
          <BuyerDetails :payer="order.payer" />
        </div>
      </div>

      <p class="order-disclaimer">{{ t('order.footer.disclaimer') }}</p>
    </div>
  </main>
</template>

<style scoped>
.order-page {
  padding-top: 18px;
}

.order-topline {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 10px 16px;
  flex-wrap: wrap;
  margin-bottom: 16px;
}

.back-link {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 6px 2px;
  font-size: 0.86rem;
  font-weight: 650;
  color: var(--ink-soft);
  border-radius: 8px;
  transition: color 0.15s ease;
}

.back-link:hover {
  color: var(--brand);
}

.demo-pill {
  display: inline-flex;
  align-items: center;
  gap: 8px;
  padding: 6px 12px;
  border: 1px solid var(--line);
  border-radius: var(--radius-pill);
  background: rgba(255, 255, 255, 0.58);
  font-size: 0.76rem;
  font-weight: 650;
  color: var(--ink-soft);
}

.demo-pill::before {
  content: '';
  width: 7px;
  height: 7px;
  border-radius: 50%;
  background: #d98a2b;
  flex: none;
}

.status-hero {
  position: relative;
  overflow: hidden;
  padding: clamp(22px, 3.6vw, 38px);
  border-radius: var(--radius-xl);
  background: linear-gradient(135deg, #123f36 0%, #0e352d 56%, #0a2a23 100%);
  color: var(--cream);
  box-shadow: var(--shadow-hero);
}

.status-hero::before {
  content: '';
  position: absolute;
  inset: 0;
  background:
    radial-gradient(420px 260px at 100% 0%, rgba(232, 163, 61, 0.2), transparent 65%),
    radial-gradient(360px 300px at 78% 130%, rgba(255, 255, 255, 0.08), transparent 70%);
  pointer-events: none;
}

.status-hero > * {
  position: relative;
  z-index: 1;
}

.status-hero__head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 18px 32px;
}

.status-hero__copy {
  min-width: 0;
}

.status-hero h1 {
  margin-top: 9px;
  font-size: clamp(1.75rem, 3.6vw, 2.55rem);
  font-weight: 800;
  line-height: 1.08;
  letter-spacing: -0.035em;
  color: #fffdf7;
  text-wrap: balance;
}

.status-hero__lead {
  margin-top: 12px;
  max-width: 64ch;
  font-size: 0.97rem;
  line-height: 1.55;
  color: rgba(246, 242, 232, 0.78);
}

.status-hero__payment {
  flex: none;
  display: flex;
  flex-direction: column;
  align-items: flex-end;
  gap: 8px;
  text-align: right;
}

.status-hero__label {
  font-size: 10.5px;
  font-weight: 750;
  letter-spacing: 0.09em;
  text-transform: uppercase;
  color: rgba(246, 242, 232, 0.66);
}

.status-hero__training {
  max-width: 220px;
  font-size: 0.69rem;
  line-height: 1.4;
  color: rgba(246, 242, 232, 0.66);
}

.status-hero :deep(.payment-badge--neutral) {
  background: rgba(246, 242, 232, 0.1);
  border-color: rgba(246, 242, 232, 0.2);
  color: rgba(246, 242, 232, 0.88);
}

.status-hero :deep(.payment-badge--warn) {
  background: rgba(232, 163, 61, 0.2);
  border-color: rgba(232, 163, 61, 0.44);
  color: #ffd9a5;
}

.status-hero :deep(.payment-badge--ok) {
  background: rgba(126, 214, 174, 0.16);
  border-color: rgba(126, 214, 174, 0.36);
  color: #bdf1da;
}

.order-layout {
  display: grid;
  grid-template-columns: minmax(0, 1fr) 356px;
  grid-template-areas: 'main aside';
  gap: 24px;
  align-items: start;
  margin-top: 24px;
}

.order-layout__aside {
  grid-area: aside;
  min-width: 0;
}

.order-layout__main {
  grid-area: main;
  min-width: 0;
  display: flex;
  flex-direction: column;
  gap: 24px;
}

.order-disclaimer {
  margin-top: 24px;
  max-width: 90ch;
  font-size: 0.78rem;
  line-height: 1.5;
  color: var(--muted);
}

@media (max-width: 960px) {
  .order-layout {
    grid-template-columns: minmax(0, 1fr);
    grid-template-areas:
      'aside'
      'main';
    gap: 18px;
    margin-top: 18px;
  }

  .order-layout__main {
    gap: 18px;
  }
}

@media (max-width: 720px) {
  .status-hero__head {
    flex-direction: column;
  }

  .status-hero__payment {
    align-items: flex-start;
    text-align: left;
  }

  .status-hero__training {
    text-align: left;
  }
}
</style>
