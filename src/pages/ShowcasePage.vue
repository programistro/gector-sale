<script setup lang="ts">
import { computed, onMounted, ref } from 'vue';
import { useI18n } from 'vue-i18n';
import PaymentBadge from '@/components/PaymentBadge.vue';
import { DEFAULT_SCENARIO_ID, STEP_ORDER } from '@/domain/scenarios';
import { formatMoney } from '@/domain/order';
import { pad2 } from '@/domain/display';
import { apiErrorReason, getDemoScenarios, resetDemo } from '@/api/client';
import type { DemoScenarioSummary } from '@/domain/types';
import { currentOrderNumber } from '@/state/orderMeta';

const { t, locale } = useI18n();
const currentLocale = computed<'ru' | 'en'>(() => (locale.value === 'en' ? 'en' : 'ru'));

const scenarios = ref<DemoScenarioSummary[] | null>(null);
const loading = ref(true);
const errorKey = ref<string | null>(null);
const resetting = ref(false);
const resetErrorKey = ref<string | null>(null);
const resetDone = ref(false);

const orderNumber = computed(() => scenarios.value?.[0]?.orderNumber ?? '');

const cards = computed(() =>
  (scenarios.value ?? []).map((scenario, index) => ({ scenario, index })),
);

const previewScenario = computed(() => {
  const list = scenarios.value ?? [];
  return list.find((scenario) => scenario.key === DEFAULT_SCENARIO_ID) ?? list[0] ?? null;
});

const previewPercent = computed(() => {
  const preview = previewScenario.value;
  if (!preview || preview.totalCount === 0) return 0;
  return Math.round((preview.matchedCount / preview.totalCount) * 100);
});

const previewStatus = computed(() =>
  previewScenario.value
    ? t(`scenarios.${previewScenario.value.scenarioId}.name`)
    : t('common.loading'),
);

const previewTotal = computed(() => {
  const preview = previewScenario.value;
  if (!preview || preview.noneMatched) return '—';
  return formatMoney(preview.totalKopecks, currentLocale.value);
});

const previewInvoice = computed(() => {
  const preview = previewScenario.value;
  if (!preview) return t('common.loading');
  if (preview.paymentStatus === 'not_issued') return t('showcase.preview.invoiceNone');
  return t('showcase.preview.invoice', {
    number: `DEMO-${preview.orderNumber}`,
    count: preview.matchedCount,
  });
});

const paymentLines = computed(() => [
  { tone: 'neutral', text: t('showcase.howPayment1') },
  { tone: 'warn', text: t('showcase.howPayment2') },
  { tone: 'ok', text: t('showcase.howPayment3') },
]);

function applyScenarios(list: DemoScenarioSummary[]) {
  scenarios.value = list;
  if (list[0]) currentOrderNumber.value = list[0].orderNumber;
}

async function loadScenarios() {
  loading.value = true;
  errorKey.value = null;
  try {
    applyScenarios(await getDemoScenarios());
  } catch (error) {
    errorKey.value = apiErrorReason(error);
  } finally {
    loading.value = false;
  }
}

async function handleReset() {
  if (resetting.value) return;
  resetting.value = true;
  resetErrorKey.value = null;
  resetDone.value = false;
  try {
    applyScenarios(await resetDemo());
    resetDone.value = true;
  } catch (error) {
    resetErrorKey.value = apiErrorReason(error);
  } finally {
    resetting.value = false;
  }
}

function actionChipClass(scenario: DemoScenarioSummary): string {
  if (scenario.action !== 'none') return 'chip--warn';
  if (scenario.paymentStatus === 'paid') return 'chip--ok';
  return 'chip--neutral';
}

onMounted(() => {
  void loadScenarios();
});
</script>

<template>
  <main id="main" class="showcase">
    <div class="container">
      <section class="showcase-hero">
        <div class="showcase-hero__copy">
          <p class="eyebrow">{{ t('showcase.eyebrow', { number: orderNumber || '…' }) }}</p>
          <h1>{{ t('showcase.title') }}</h1>
          <p class="showcase-hero__lead">{{ t('showcase.lead') }}</p>
          <div class="showcase-hero__actions">
            <RouterLink
              :to="{ path: '/order', query: { state: DEFAULT_SCENARIO_ID } }"
              class="btn btn--primary btn--lg"
            >
              {{ t('common.openCabinet') }}
              <svg viewBox="0 0 20 20" width="18" height="18" fill="none" aria-hidden="true">
                <path
                  d="M4 10h11m0 0-4.2-4.2M15 10l-4.2 4.2"
                  stroke="currentColor"
                  stroke-width="1.8"
                  stroke-linecap="round"
                  stroke-linejoin="round"
                />
              </svg>
            </RouterLink>
            <a href="#scenarios" class="btn btn--ghost btn--lg">
              {{ t('showcase.scenariosTitle') }}
            </a>
          </div>
        </div>

        <aside class="hero-preview" :aria-label="t('showcase.preview.statusLabel')">
          <div class="hero-preview__top">
            <span class="hero-preview__brand">{{ t('brand.name') }}</span>
            <span class="hero-preview__num">№ {{ orderNumber || '…' }}</span>
          </div>
          <p class="hero-preview__label">{{ t('showcase.preview.statusLabel') }}</p>
          <p class="hero-preview__status">{{ previewStatus }}</p>
          <div class="hero-preview__track" aria-hidden="true">
            <span :style="{ width: `${previewPercent}%` }"></span>
          </div>
          <p class="hero-preview__progress">
            {{
              previewScenario
                ? t('showcase.preview.progress', {
                    matched: previewScenario.matchedCount,
                    total: previewScenario.totalCount,
                  })
                : t('common.loading')
            }}
          </p>
          <div class="hero-preview__total">
            <p class="hero-preview__label">{{ t('showcase.preview.totalLabel') }}</p>
            <p class="hero-preview__amount">{{ previewTotal }}</p>
          </div>
          <div class="hero-preview__invoice">
            <svg viewBox="0 0 20 20" width="16" height="16" fill="none" aria-hidden="true">
              <path
                d="M5.5 2.8h6.4l3.1 3.1v11.3h-9.5V2.8Z"
                stroke="currentColor"
                stroke-width="1.5"
                stroke-linejoin="round"
              />
              <path
                d="M11.6 2.9v3.2h3.2M7.8 10h4.6M7.8 12.8h4.6"
                stroke="currentColor"
                stroke-width="1.5"
                stroke-linecap="round"
              />
            </svg>
            <span>{{ previewInvoice }}</span>
            <span class="hero-preview__pdf">PDF</span>
          </div>
          <p class="hero-preview__disclaimer">{{ t('showcase.preview.disclaimer') }}</p>
        </aside>
      </section>

      <section id="scenarios" class="showcase-section" aria-labelledby="scenarios-title">
        <div class="section-heading">
          <div>
            <p class="eyebrow">{{ t('common.demo') }}</p>
            <h2 id="scenarios-title">{{ t('showcase.scenariosTitle') }}</h2>
          </div>
          <p class="section-lead">{{ t('showcase.scenariosLead') }}</p>
        </div>

        <div class="demo-controls">
          <p class="demo-controls__status">
            <span class="demo-controls__dot" aria-hidden="true"></span>
            {{ t('showcase.live') }}
          </p>
          <div class="demo-controls__actions">
            <span v-if="resetDone" class="demo-controls__done" role="status">
              {{ t('showcase.resetDone') }}
            </span>
            <button
              type="button"
              class="btn btn--secondary demo-controls__btn"
              :disabled="resetting || loading"
              :aria-busy="resetting ? 'true' : undefined"
              @click="handleReset"
            >
              <span v-if="resetting" class="spinner" aria-hidden="true"></span>
              {{ resetting ? t('showcase.resetting') : t('showcase.reset') }}
            </button>
          </div>
        </div>
        <p class="demo-controls__hint">{{ t('showcase.resetHint') }}</p>
        <p v-if="resetErrorKey" class="inline-error" role="alert">
          {{ t(`errors.${resetErrorKey}`) }}
        </p>

        <div v-if="loading" class="state-panel state-panel--compact" role="status" aria-live="polite">
          <span class="spinner" aria-hidden="true"></span>
          <h2>{{ t('common.loading') }}</h2>
          <p>{{ t('showcase.loadingHint') }}</p>
        </div>

        <div v-else-if="errorKey" class="state-panel state-panel--compact state-panel--error" role="alert">
          <span class="state-panel__icon" aria-hidden="true">
            <svg viewBox="0 0 24 24" width="22" height="22" fill="none">
              <circle cx="12" cy="12" r="8.5" stroke="currentColor" stroke-width="1.7" />
              <path d="M12 7.6v5" stroke="currentColor" stroke-width="1.9" stroke-linecap="round" />
              <circle cx="12" cy="16.1" r="1" fill="currentColor" />
            </svg>
          </span>
          <h2>{{ t('errors.loadTitle') }}</h2>
          <p>{{ t(`errors.${errorKey}`) }}</p>
          <button type="button" class="btn btn--secondary" @click="loadScenarios">
            {{ t('common.retry') }}
          </button>
        </div>

        <div v-else class="scenario-grid">
          <RouterLink
            v-for="card in cards"
            :key="card.scenario.publicId"
            :to="{ path: '/order', query: { state: card.scenario.publicId } }"
            class="scenario-card"
            :class="{
              'scenario-card--action': card.scenario.action !== 'none',
              'scenario-card--paid': card.scenario.paymentStatus === 'paid',
            }"
          >
            <div class="scenario-card__top">
              <span class="scenario-card__num">{{ pad2(card.index + 1) }}</span>
              <span class="chip" :class="actionChipClass(card.scenario)">
                {{ t(`scenarios.${card.scenario.scenarioId}.action`) }}
              </span>
            </div>
            <h3 class="scenario-card__title">
              {{ t(`scenarios.${card.scenario.scenarioId}.name`) }}
            </h3>
            <p class="scenario-card__desc">
              {{ t(`scenarios.${card.scenario.scenarioId}.summary`) }}
            </p>
            <div class="scenario-card__meta">
              <span>
                {{
                  t('showcase.positionsCount', {
                    matched: card.scenario.matchedCount,
                    total: card.scenario.totalCount,
                  })
                }}
              </span>
              <span v-if="!card.scenario.noneMatched" class="mono scenario-card__amount">
                {{ formatMoney(card.scenario.totalKopecks, currentLocale) }}
              </span>
            </div>
            <div class="scenario-card__footer">
              <PaymentBadge :payment="card.scenario.paymentStatus" />
              <span class="scenario-card__open">
                {{ t('common.openScenario') }}
                <svg viewBox="0 0 20 20" width="16" height="16" fill="none" aria-hidden="true">
                  <path
                    d="M4.5 10h10m0 0-3.8-3.8M14.5 10l-3.8 3.8"
                    stroke="currentColor"
                    stroke-width="1.8"
                    stroke-linecap="round"
                    stroke-linejoin="round"
                  />
                </svg>
              </span>
            </div>
          </RouterLink>
        </div>
      </section>

      <section class="how-section" aria-labelledby="how-title">
        <div class="section-heading">
          <div>
            <p class="eyebrow">{{ t('common.demo') }}</p>
            <h2 id="how-title">{{ t('showcase.howTitle') }}</h2>
          </div>
          <p class="section-lead">{{ t('showcase.howLead') }}</p>
        </div>

        <div class="how-grid">
          <div class="how-card">
            <h3>{{ t('showcase.howProcessingTitle') }}</h3>
            <ol class="how-steps">
              <li v-for="(step, index) in STEP_ORDER" :key="step">
                <span class="how-step-num" aria-hidden="true">{{ index + 1 }}</span>
                <span>{{ t(`statuses.${step}`) }}</span>
              </li>
            </ol>
          </div>
          <div class="how-card">
            <h3>{{ t('showcase.howPaymentTitle') }}</h3>
            <ul class="how-payments">
              <li v-for="line in paymentLines" :key="line.tone">
                <span class="how-pay-dot" :class="`how-pay-dot--${line.tone}`" aria-hidden="true"></span>
                <span>{{ line.text }}</span>
              </li>
            </ul>
          </div>
        </div>
      </section>
    </div>
  </main>
</template>

<style scoped>
.showcase {
  padding-top: clamp(20px, 4vw, 44px);
}

.showcase-hero {
  display: grid;
  grid-template-columns: minmax(0, 1.1fr) minmax(0, 410px);
  align-items: center;
  gap: clamp(24px, 5vw, 64px);
  padding-bottom: clamp(34px, 5vw, 56px);
}

.showcase-hero h1 {
  margin-top: 14px;
  max-width: 15ch;
  font-size: clamp(2.1rem, 4.7vw, 3.45rem);
  font-weight: 800;
  line-height: 1.04;
  letter-spacing: -0.042em;
  color: var(--ink);
  text-wrap: balance;
}

.showcase-hero__lead {
  margin-top: 18px;
  max-width: 54ch;
  font-size: clamp(1rem, 1.3vw, 1.1rem);
  line-height: 1.6;
  color: var(--ink-soft);
}

.showcase-hero__actions {
  display: flex;
  flex-wrap: wrap;
  gap: 12px;
  margin-top: 26px;
}

.hero-preview {
  position: relative;
  overflow: hidden;
  padding: 26px;
  border-radius: var(--radius-xl);
  background: linear-gradient(140deg, #123f36 0%, #0e352d 58%, #0a2a23 100%);
  color: var(--cream);
  box-shadow: var(--shadow-hero);
}

.hero-preview::before {
  content: '';
  position: absolute;
  inset: 0;
  background:
    radial-gradient(300px 220px at 100% 0%, rgba(232, 163, 61, 0.24), transparent 65%),
    radial-gradient(260px 220px at 84% 120%, rgba(255, 255, 255, 0.08), transparent 70%);
  pointer-events: none;
}

.hero-preview > * {
  position: relative;
  z-index: 1;
}

.hero-preview__top {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 10px;
}

.hero-preview__brand {
  font-size: 0.76rem;
  font-weight: 800;
  letter-spacing: 0.09em;
  text-transform: uppercase;
  color: rgba(246, 242, 232, 0.78);
}

.hero-preview__num {
  font-size: 0.78rem;
  font-weight: 650;
  color: rgba(246, 242, 232, 0.7);
  font-variant-numeric: tabular-nums;
}

.hero-preview__label {
  margin-top: 24px;
  font-size: 10.5px;
  font-weight: 750;
  letter-spacing: 0.09em;
  text-transform: uppercase;
  color: rgba(246, 242, 232, 0.66);
}

.hero-preview__status {
  margin-top: 6px;
  font-size: 1.7rem;
  font-weight: 800;
  line-height: 1.15;
  letter-spacing: -0.03em;
  color: #fffdf7;
}

.hero-preview__track {
  height: 8px;
  margin-top: 18px;
  border-radius: 99px;
  background: rgba(246, 242, 232, 0.14);
  overflow: hidden;
}

.hero-preview__track span {
  display: block;
  height: 100%;
  border-radius: inherit;
  background: #e8a33d;
}

.hero-preview__progress {
  margin-top: 8px;
  font-size: 0.8rem;
  font-weight: 600;
  color: rgba(246, 242, 232, 0.68);
}

.hero-preview__total {
  margin-top: 22px;
  padding-top: 18px;
  border-top: 1px solid rgba(246, 242, 232, 0.14);
}

.hero-preview__total .hero-preview__label {
  margin-top: 0;
}

.hero-preview__amount {
  margin-top: 6px;
  font-size: clamp(2rem, 3.4vw, 2.5rem);
  font-weight: 800;
  line-height: 1.05;
  letter-spacing: -0.045em;
  font-variant-numeric: tabular-nums;
  color: #fffdf7;
}

.hero-preview__invoice {
  display: flex;
  align-items: center;
  gap: 9px;
  margin-top: 18px;
  padding: 10px 12px;
  border: 1px solid rgba(246, 242, 232, 0.16);
  border-radius: 12px;
  background: rgba(255, 255, 255, 0.06);
  font-size: 0.82rem;
  font-weight: 600;
  color: rgba(246, 242, 232, 0.88);
}

.hero-preview__invoice svg {
  flex: none;
  color: rgba(246, 242, 232, 0.65);
}

.hero-preview__pdf {
  margin-left: auto;
  padding: 2px 6px;
  border-radius: 5px;
  background: rgba(232, 163, 61, 0.2);
  font-size: 0.64rem;
  font-weight: 800;
  letter-spacing: 0.06em;
  color: #ffd9a5;
}

.hero-preview__disclaimer {
  margin-top: 15px;
  font-size: 0.7rem;
  line-height: 1.4;
  color: rgba(246, 242, 232, 0.64);
}

.showcase-section {
  padding-top: 12px;
  scroll-margin-top: calc(var(--header-h) + 16px);
}

.section-heading {
  display: flex;
  align-items: flex-end;
  justify-content: space-between;
  gap: 14px 40px;
  flex-wrap: wrap;
  margin-bottom: 20px;
}

.section-heading h2 {
  margin-top: 6px;
  font-size: clamp(1.5rem, 2.7vw, 2rem);
  font-weight: 800;
  line-height: 1.15;
  letter-spacing: -0.03em;
  color: var(--ink);
}

.section-lead {
  max-width: 52ch;
  font-size: 0.92rem;
  line-height: 1.55;
  color: var(--muted);
}

.demo-controls {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px 18px;
  flex-wrap: wrap;
  padding: 12px 14px;
  border: 1px solid var(--line);
  border-radius: var(--radius-md);
  background: rgba(255, 255, 255, 0.58);
}

.demo-controls__status {
  display: inline-flex;
  align-items: center;
  gap: 9px;
  font-size: 0.82rem;
  font-weight: 650;
  line-height: 1.4;
  color: var(--ink-soft);
}

.demo-controls__dot {
  width: 8px;
  height: 8px;
  flex: none;
  border-radius: 50%;
  background: #2f8b6b;
  box-shadow: 0 0 0 4px rgba(47, 139, 107, 0.14);
}

.demo-controls__actions {
  display: inline-flex;
  align-items: center;
  gap: 10px 12px;
  flex-wrap: wrap;
}

.demo-controls__done {
  font-size: 0.8rem;
  font-weight: 700;
  color: var(--ok);
}

.demo-controls__btn {
  min-height: 38px;
  padding: 7px 14px;
  font-size: 0.82rem;
}

.demo-controls__hint {
  margin-top: 8px;
  font-size: 0.78rem;
  line-height: 1.45;
  color: var(--muted);
}

.demo-controls + .state-panel,
.demo-controls + .inline-error + .state-panel,
.demo-controls + .state-panel + .scenario-grid {
  margin-top: 16px;
}

.demo-controls + .inline-error,
.demo-controls + .inline-error + .state-panel {
  margin-top: 10px;
}

.demo-controls + .demo-controls__hint + .state-panel,
.demo-controls + .demo-controls__hint + .inline-error + .state-panel {
  margin-top: 16px;
}

.demo-controls__hint + .state-panel,
.demo-controls__hint + .inline-error + .state-panel {
  margin-top: 16px;
}

.demo-controls__hint + .scenario-grid {
  margin-top: 16px;
}

.scenario-grid {
  display: grid;
  grid-template-columns: repeat(3, minmax(0, 1fr));
  gap: 18px;
  margin-top: 18px;
}

.scenario-card {
  display: flex;
  flex-direction: column;
  min-width: 0;
  padding: 22px;
  border: 1px solid var(--line);
  border-radius: var(--radius-lg);
  background: var(--surface-strong);
  box-shadow: var(--shadow-card);
  transition:
    transform 0.18s ease,
    border-color 0.18s ease,
    box-shadow 0.18s ease;
}

.scenario-card:hover {
  transform: translateY(-3px);
  border-color: var(--line-strong);
  box-shadow: 0 2px 4px rgba(23, 33, 29, 0.04), 0 26px 44px -30px rgba(23, 33, 29, 0.38);
}

.scenario-card--action {
  border-color: var(--accent-line);
  background: linear-gradient(180deg, #fffdf8 0%, #fbf3e6 100%);
}

.scenario-card--paid:not(.scenario-card--action) {
  background: linear-gradient(180deg, #ffffff 0%, #f4faf6 100%);
}

.scenario-card__top {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px;
}

.scenario-card__num {
  display: inline-grid;
  place-items: center;
  min-width: 32px;
  height: 24px;
  padding: 0 7px;
  border-radius: 8px;
  background: #f0ece2;
  font-size: 11px;
  font-weight: 800;
  letter-spacing: 0.04em;
  color: var(--muted);
  font-variant-numeric: tabular-nums;
}

.scenario-card__title {
  margin-top: 16px;
  font-size: 1.2rem;
  font-weight: 800;
  line-height: 1.25;
  letter-spacing: -0.022em;
  color: var(--ink);
}

.scenario-card__desc {
  flex: 1;
  margin-top: 8px;
  font-size: 0.89rem;
  line-height: 1.52;
  color: var(--ink-soft);
}

.scenario-card__meta {
  display: flex;
  align-items: baseline;
  justify-content: space-between;
  gap: 8px 12px;
  flex-wrap: wrap;
  margin-top: 16px;
  padding-top: 12px;
  border-top: 1px dashed var(--line-strong);
  font-size: 0.8rem;
  font-weight: 650;
  color: var(--muted);
}

.scenario-card__amount {
  font-size: 0.92rem;
  font-weight: 800;
  color: var(--ink);
}

.scenario-card__footer {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 8px 10px;
  flex-wrap: wrap;
  margin-top: 14px;
}

.scenario-card__footer :deep(.payment-badge) {
  padding: 5px 10px;
  font-size: 11.5px;
}

.scenario-card__open {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  margin-left: auto;
  font-size: 0.82rem;
  font-weight: 750;
  color: var(--brand);
}

.scenario-card__open svg {
  transition: transform 0.18s ease;
}

.scenario-card:hover .scenario-card__open svg {
  transform: translateX(3px);
}

.how-section {
  margin-top: clamp(36px, 5vw, 56px);
}

.how-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 18px;
}

.how-card {
  padding: 24px;
  border: 1px solid var(--line);
  border-radius: var(--radius-lg);
  background: rgba(251, 250, 246, 0.76);
}

.how-card h3 {
  font-size: 1.02rem;
  font-weight: 800;
  letter-spacing: -0.015em;
  color: var(--ink);
}

.how-steps,
.how-payments {
  margin-top: 14px;
}

.how-steps li,
.how-payments li {
  display: flex;
  align-items: center;
  gap: 10px;
  padding: 9px 0;
  border-top: 1px solid var(--line);
  font-size: 0.89rem;
  line-height: 1.4;
  color: var(--ink-soft);
}

.how-steps li:first-child,
.how-payments li:first-child {
  border-top: 0;
}

.how-step-num {
  display: inline-grid;
  place-items: center;
  width: 24px;
  height: 24px;
  flex: none;
  border-radius: 50%;
  background: var(--brand-soft);
  color: var(--brand);
  font-size: 11px;
  font-weight: 800;
  font-variant-numeric: tabular-nums;
}

.how-pay-dot {
  width: 9px;
  height: 9px;
  flex: none;
  border-radius: 50%;
}

.how-pay-dot--neutral {
  background: #98a09a;
}

.how-pay-dot--warn {
  background: #cc852f;
}

.how-pay-dot--ok {
  background: #2f8b6b;
}

@media (max-width: 980px) {
  .showcase-hero {
    grid-template-columns: minmax(0, 1fr);
  }

  .hero-preview {
    max-width: 460px;
  }

  .scenario-grid {
    grid-template-columns: repeat(2, minmax(0, 1fr));
  }
}

@media (max-width: 660px) {
  .scenario-grid,
  .how-grid {
    grid-template-columns: minmax(0, 1fr);
  }

  .hero-preview {
    max-width: none;
    padding: 22px 20px;
  }

  .section-heading {
    align-items: flex-start;
  }

  .scenario-card {
    padding: 18px;
  }

  .how-card {
    padding: 18px;
  }
}
</style>
