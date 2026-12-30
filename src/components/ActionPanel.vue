<script setup lang="ts">
import { computed } from 'vue';
import { useI18n } from 'vue-i18n';
import type { Scenario } from '@/domain/types';

const props = defineProps<{ scenario: Scenario; busy?: boolean }>();
const emit = defineEmits<{ confirm: []; pay: [] }>();

const { t } = useI18n();

const action = computed(() => props.scenario.action);
const isActionRequired = computed(() => action.value !== 'none');

function onPrimaryClick() {
  if (props.busy) return;
  if (action.value === 'confirm') emit('confirm');
  if (action.value === 'pay') emit('pay');
}
</script>

<template>
  <section
    v-if="isActionRequired"
    class="action-panel action-panel--accent"
    aria-live="polite"
  >
    <span class="action-panel__icon" aria-hidden="true">
      <svg viewBox="0 0 24 24" width="22" height="22" fill="none">
        <path
          d="M12 3.5 3.8 18.2a1 1 0 0 0 .87 1.5h14.66a1 1 0 0 0 .87-1.5L12 3.5Z"
          stroke="currentColor"
          stroke-width="1.8"
          stroke-linejoin="round"
        />
        <path
          d="M12 9v4.4"
          stroke="currentColor"
          stroke-width="1.9"
          stroke-linecap="round"
        />
        <circle cx="12" cy="16.5" r="1.05" fill="currentColor" />
      </svg>
    </span>

    <div class="action-panel__body">
      <p class="eyebrow">{{ t(`order.action.${action}.eyebrow`) }}</p>
      <h2>{{ t(`order.action.${action}.title`) }}</h2>
      <p class="action-panel__text">{{ t(`order.action.${action}.text`) }}</p>
    </div>

    <div class="action-panel__controls">
      <button
        type="button"
        class="btn btn--primary"
        :disabled="busy"
        :aria-busy="busy ? 'true' : undefined"
        @click="onPrimaryClick"
      >
        <span v-if="busy" class="spinner" aria-hidden="true"></span>
        {{ busy ? t('order.action.processing') : t(`order.action.${action}.button`) }}
        <svg v-if="!busy" viewBox="0 0 20 20" width="18" height="18" fill="none" aria-hidden="true">
          <path
            d="M4 10h11m0 0-4.2-4.2M15 10l-4.2 4.2"
            stroke="currentColor"
            stroke-width="1.8"
            stroke-linecap="round"
            stroke-linejoin="round"
          />
        </svg>
      </button>
      <p class="action-panel__note">{{ t(`order.action.${action}.note`) }}</p>
    </div>
  </section>

  <section v-else class="action-panel action-panel--calm" aria-live="polite">
    <span class="action-panel__icon" aria-hidden="true">
      <svg viewBox="0 0 24 24" width="22" height="22" fill="none">
        <circle cx="12" cy="12" r="8.4" stroke="currentColor" stroke-width="1.7" />
        <path
          d="m8.4 12.3 2.4 2.3 4.8-5"
          stroke="currentColor"
          stroke-width="1.8"
          stroke-linecap="round"
          stroke-linejoin="round"
        />
      </svg>
    </span>
    <div class="action-panel__body">
      <h2>{{ t('order.action.none.title') }}</h2>
      <p class="action-panel__text">{{ t(`order.action.none.${scenario.step}`) }}</p>
    </div>
  </section>
</template>

<style scoped>
.action-panel {
  display: flex;
  align-items: center;
  gap: 20px;
  margin-top: 20px;
  padding: 22px 24px;
  border: 1px solid var(--line);
  border-radius: var(--radius-lg);
  background: rgba(251, 250, 246, 0.78);
}

.action-panel--accent {
  border-color: var(--accent-line);
  background: var(--accent-soft);
  box-shadow: 0 18px 38px -32px rgba(185, 101, 31, 0.6);
}

.action-panel__icon {
  width: 46px;
  height: 46px;
  flex: none;
  display: grid;
  place-items: center;
  border-radius: 14px;
  background: var(--brand-soft);
  color: var(--brand);
}

.action-panel--accent .action-panel__icon {
  background: var(--accent);
  color: #fff8ee;
  box-shadow: 0 12px 22px -14px rgba(138, 74, 18, 0.8);
}

.action-panel__body {
  flex: 1;
  min-width: 0;
}

.action-panel--accent .eyebrow {
  color: var(--accent-ink);
}

.action-panel h2 {
  margin-top: 3px;
  font-size: 1.14rem;
  font-weight: 800;
  letter-spacing: -0.022em;
  line-height: 1.25;
  color: var(--ink);
}

.action-panel__text {
  margin-top: 5px;
  max-width: 64ch;
  font-size: 0.92rem;
  line-height: 1.5;
  color: var(--ink-soft);
}

.action-panel__controls {
  display: flex;
  flex-direction: column;
  align-items: stretch;
  gap: 8px;
  flex: none;
  max-width: 300px;
}

.action-panel__controls .btn {
  min-width: 250px;
}

.action-panel__note {
  font-size: 0.76rem;
  line-height: 1.4;
  color: var(--muted);
  text-align: center;
}

@media (max-width: 860px) {
  .action-panel {
    flex-wrap: wrap;
    align-items: flex-start;
    padding: 18px;
    gap: 14px 16px;
  }

  .action-panel__controls {
    width: 100%;
    max-width: none;
  }

  .action-panel__controls .btn {
    width: 100%;
    min-width: 0;
  }

  .action-panel__note {
    text-align: left;
  }
}
</style>
