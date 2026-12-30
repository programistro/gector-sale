<script setup lang="ts">
import { useI18n } from 'vue-i18n';
import { STEP_ORDER, stepIndexOf } from '@/domain/scenarios';
import type { StepId } from '@/domain/types';

const props = defineProps<{ step: StepId; confirmed: boolean }>();
const { t } = useI18n();

function stateOf(id: StepId): 'done' | 'current' | 'upcoming' {
  const currentIndex = stepIndexOf(props.step);
  const index = stepIndexOf(id);
  if (index < currentIndex) return 'done';
  if (index === currentIndex) return 'current';
  return 'upcoming';
}

function hintFor(id: StepId): string {
  if (id === 'offer' && props.confirmed) return t('common.awaitingPayment');
  return t('common.current');
}
</script>

<template>
  <div class="stepper" role="group" :aria-label="t('order.stepper.label')">
    <ol class="steps">
      <li
        v-for="(id, index) in STEP_ORDER"
        :key="id"
        class="step"
        :class="`is-${stateOf(id)}`"
        :aria-current="stateOf(id) === 'current' ? 'step' : undefined"
      >
        <span class="step__marker" aria-hidden="true">
          <svg
            v-if="stateOf(id) === 'done'"
            viewBox="0 0 16 16"
            width="14"
            height="14"
            fill="none"
          >
            <path
              d="M3.2 8.4 6.5 11.6 12.8 4.6"
              stroke="currentColor"
              stroke-width="2.2"
              stroke-linecap="round"
              stroke-linejoin="round"
            />
          </svg>
          <template v-else>{{ index + 1 }}</template>
        </span>
        <span class="step__text">
          <span class="step__label">{{ t(`statuses.${id}`) }}</span>
          <span v-if="stateOf(id) === 'current'" class="step__hint">{{ hintFor(id) }}</span>
        </span>
      </li>
    </ol>
  </div>
</template>

<style scoped>
.stepper {
  margin-top: 26px;
  padding-top: 24px;
  border-top: 1px solid rgba(246, 242, 232, 0.14);
}

.steps {
  display: flex;
  align-items: flex-start;
}

.step {
  position: relative;
  flex: 1;
  min-width: 0;
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 9px;
  padding-inline: 6px;
  text-align: center;
}

.step:not(:last-child)::after {
  content: '';
  position: absolute;
  top: 13px;
  left: calc(50% + 22px);
  width: calc(100% - 44px);
  height: 2px;
  border-radius: 2px;
  background: rgba(246, 242, 232, 0.16);
}

.step.is-done:not(:last-child)::after {
  background: rgba(246, 242, 232, 0.52);
}

.step__marker {
  position: relative;
  z-index: 1;
  width: 28px;
  height: 28px;
  display: grid;
  place-items: center;
  border-radius: 50%;
  border: 1.5px solid rgba(246, 242, 232, 0.28);
  background: transparent;
  color: rgba(246, 242, 232, 0.62);
  font-size: 12px;
  font-weight: 800;
  font-variant-numeric: tabular-nums;
}

.step.is-done .step__marker {
  border-color: transparent;
  background: rgba(246, 242, 232, 0.9);
  color: var(--brand);
}

.step.is-current .step__marker {
  border-color: #e8a33d;
  background: #e8a33d;
  color: #2a1c08;
  box-shadow: 0 0 0 5px rgba(232, 163, 61, 0.18);
}

.step__text {
  display: flex;
  flex-direction: column;
  gap: 3px;
}

.step__label {
  max-width: 150px;
  font-size: 0.8rem;
  font-weight: 650;
  line-height: 1.3;
  color: rgba(246, 242, 232, 0.58);
}

.step.is-done .step__label {
  color: rgba(246, 242, 232, 0.86);
}

.step.is-current .step__label {
  color: #fffdf7;
  font-weight: 750;
}

.step__hint {
  font-size: 0.62rem;
  font-weight: 800;
  letter-spacing: 0.09em;
  text-transform: uppercase;
  color: #ffd08a;
}

@media (max-width: 760px) {
  .stepper {
    margin-top: 20px;
    padding-top: 18px;
  }

  .steps {
    flex-direction: column;
  }

  .step {
    flex-direction: row;
    align-items: flex-start;
    gap: 12px;
    padding: 0 0 16px;
    text-align: left;
  }

  .step:last-child {
    padding-bottom: 0;
  }

  .step:not(:last-child)::after {
    top: 31px;
    left: 13px;
    width: 2px;
    height: calc(100% - 34px);
  }

  .step__text {
    padding-top: 3px;
  }

  .step__label {
    max-width: none;
    font-size: 0.88rem;
  }
}
</style>
