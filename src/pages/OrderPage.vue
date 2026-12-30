<script setup lang="ts">
import { computed, ref, watch } from 'vue';
import { useRoute, useRouter } from 'vue-router';
import { useI18n } from 'vue-i18n';
import StatusStepper from '@/components/StatusStepper.vue';
import PaymentBadge from '@/components/PaymentBadge.vue';
import ActionPanel from '@/components/ActionPanel.vue';
import OrderSummary from '@/components/OrderSummary.vue';
import OrderItems from '@/components/OrderItems.vue';
import BuyerDetails from '@/components/BuyerDetails.vue';
import { apiErrorReason, confirmOrder, getOrder, payOrder } from '@/api/client';
import { DEFAULT_SCENARIO_ID, isScenarioId, toScenario } from '@/domain/scenarios';
import type { BuyerAction, OrderView, ScenarioId } from '@/domain/types';
import { currentOrderNumber } from '@/state/orderMeta';

const route = useRoute();
const router = useRouter();
const { t } = useI18n();

const publicId = computed<ScenarioId>(() => {
  const raw = route.query.state;
  return isScenarioId(raw) ? raw : DEFAULT_SCENARIO_ID;
});

const token = computed<string | undefined>(() => {
  const raw = route.query.token;
  return typeof raw === 'string' && raw.length > 0 ? raw : undefined;
});

watch(
  publicId,
  (id) => {
    if (route.query.state !== id) {
      router.replace({ path: '/order', query: { ...route.query, state: id } }).catch(() => {});
    }
  },
  { immediate: true },
);

const orderView = ref<OrderView | null>(null);
const loading = ref(true);
const errorKey = ref<string | null>(null);
const busyAction = ref<BuyerAction | null>(null);
const actionErrorKey = ref<string | null>(null);
let requestSerial = 0;

const scenario = computed(() =>
  orderView.value ? toScenario(orderView.value, token.value) : null,
);

async function loadOrder() {
  const serial = ++requestSerial;
  loading.value = true;
  errorKey.value = null;
  actionErrorKey.value = null;

  try {
    const view = await getOrder(publicId.value, token.value);
    if (serial !== requestSerial) return;
    orderView.value = view;
    currentOrderNumber.value = view.orderNumber;
  } catch (error) {
    if (serial !== requestSerial) return;
    orderView.value = null;
    errorKey.value = apiErrorReason(error);
  } finally {
    if (serial === requestSerial) loading.value = false;
  }
}

watch(
  [publicId, token],
  () => {
    orderView.value = null;
    void loadOrder();
  },
  { immediate: true },
);

async function performAction(action: 'confirm' | 'pay') {
  const current = orderView.value;
  if (!current || busyAction.value !== null) return;

  busyAction.value = action;
  actionErrorKey.value = null;

  try {
    const updated =
      action === 'confirm'
        ? await confirmOrder(current.publicId, token.value)
        : await payOrder(current.publicId, token.value);
    orderView.value = updated;
    currentOrderNumber.value = updated.orderNumber;
  } catch (error) {
    actionErrorKey.value = apiErrorReason(error);
  } finally {
    busyAction.value = null;
  }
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
        <span v-if="scenario" class="demo-pill">
          {{ t('order.demoScenario', { name: t(`scenarios.${scenario.id}.name`) }) }}
        </span>
      </div>

      <div v-if="loading" class="state-panel" role="status" aria-live="polite">
        <span class="spinner" aria-hidden="true"></span>
        <h2>{{ t('common.loading') }}</h2>
        <p>{{ t('order.loadingHint') }}</p>
      </div>

      <div v-else-if="errorKey" class="state-panel state-panel--error" role="alert">
        <span class="state-panel__icon" aria-hidden="true">
          <svg viewBox="0 0 24 24" width="22" height="22" fill="none">
            <circle cx="12" cy="12" r="8.5" stroke="currentColor" stroke-width="1.7" />
            <path d="M12 7.6v5" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" />
            <circle cx="12" cy="16.1" r="1" fill="currentColor" />
          </svg>
        </span>
        <h2>{{ t('errors.loadTitle') }}</h2>
        <p>{{ t(`errors.${errorKey}`) }}</p>
        <button type="button" class="btn btn--secondary" @click="loadOrder">
          {{ t('common.retry') }}
        </button>
      </div>

      <template v-else-if="scenario">
        <section class="status-hero">
          <div class="status-hero__head">
            <div class="status-hero__copy">
              <p class="eyebrow eyebrow--light">
                {{ t('order.eyebrow', { number: scenario.orderNumber }) }}
              </p>
              <h1>{{ t(`order.hero.${scenario.id}.title`) }}</h1>
              <p class="status-hero__lead">
                {{ t(`order.hero.${scenario.id}.lead`, { number: scenario.orderNumber }) }}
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

        <ActionPanel
          :scenario="scenario"
          :busy="busyAction !== null"
          @confirm="performAction('confirm')"
          @pay="performAction('pay')"
        />

        <p v-if="actionErrorKey" class="inline-error" role="alert">
          {{ t(`errors.${actionErrorKey}`) }}
        </p>

        <div class="order-layout">
          <OrderSummary :scenario="scenario" class="order-layout__aside" />
          <div class="order-layout__main">
            <OrderItems :items="scenario.items" />
            <BuyerDetails :payer="scenario.payer" />
          </div>
        </div>

        <p class="order-disclaimer">{{ t('order.footer.disclaimer') }}</p>
      </template>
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
