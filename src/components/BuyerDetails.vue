<script setup lang="ts">
import { useI18n } from 'vue-i18n';
import type { Payer } from '@/domain/types';

defineProps<{ payer: Payer }>();
const { t } = useI18n();
</script>

<template>
  <section class="buyer-panel" aria-labelledby="buyer-title">
    <header class="buyer-head">
      <div>
        <h2 id="buyer-title">{{ t('order.buyer.title') }}</h2>
        <p class="buyer-sub">{{ t('order.buyer.subtitle') }}</p>
      </div>
      <span class="chip chip--neutral">{{ t('common.training') }}</span>
    </header>

    <dl class="buyer-grid">
      <div class="buyer-field buyer-field--wide">
        <dt>{{ t('order.buyer.name') }}</dt>
        <dd>{{ payer.name }}</dd>
      </div>
      <div class="buyer-field">
        <dt>{{ t('order.buyer.inn') }}</dt>
        <dd class="mono">{{ payer.inn }}</dd>
      </div>
      <div class="buyer-field">
        <dt>{{ t('order.buyer.kpp') }}</dt>
        <dd class="mono">{{ payer.kpp }}</dd>
      </div>
      <div class="buyer-field">
        <dt>{{ t('order.buyer.address') }}</dt>
        <dd>{{ payer.address }}</dd>
      </div>
      <div class="buyer-field">
        <dt>{{ t('order.buyer.email') }}</dt>
        <dd>{{ payer.email }}</dd>
      </div>
    </dl>

    <p class="buyer-note">
      <svg viewBox="0 0 20 20" width="17" height="17" fill="none" aria-hidden="true">
        <path
          d="M10 2.6 3.6 5.2v4.5c0 3.7 2.5 6.4 6.4 7.7 3.9-1.3 6.4-4 6.4-7.7V5.2L10 2.6Z"
          stroke="currentColor"
          stroke-width="1.5"
          stroke-linejoin="round"
        />
        <path
          d="m7.3 9.9 1.9 1.9 3.5-3.8"
          stroke="currentColor"
          stroke-width="1.6"
          stroke-linecap="round"
          stroke-linejoin="round"
        />
      </svg>
      <span>{{ t('order.buyer.note') }}</span>
    </p>
  </section>
</template>

<style scoped>
.buyer-panel {
  padding: 24px;
  background: var(--surface-strong);
  border: 1px solid var(--line);
  border-radius: var(--radius-xl);
  box-shadow: var(--shadow-card);
}

.buyer-head {
  display: flex;
  align-items: flex-start;
  justify-content: space-between;
  gap: 10px 16px;
  flex-wrap: wrap;
}

.buyer-head h2 {
  font-size: 1.3rem;
  font-weight: 800;
  letter-spacing: -0.025em;
  line-height: 1.2;
}

.buyer-sub {
  margin-top: 5px;
  font-size: 0.88rem;
  line-height: 1.45;
  color: var(--muted);
}

.buyer-grid {
  display: grid;
  grid-template-columns: repeat(2, minmax(0, 1fr));
  gap: 14px 24px;
  margin-top: 20px;
}

.buyer-field {
  padding-top: 11px;
  border-top: 1px solid var(--line);
  min-width: 0;
}

.buyer-field--wide {
  grid-column: 1 / -1;
}

.buyer-field dt {
  font-size: 10.5px;
  font-weight: 750;
  letter-spacing: 0.075em;
  text-transform: uppercase;
  color: var(--muted);
}

.buyer-field dd {
  margin-top: 3px;
  font-size: 0.98rem;
  font-weight: 650;
  line-height: 1.4;
  color: var(--ink);
  overflow-wrap: break-word;
}

.buyer-note {
  display: flex;
  align-items: flex-start;
  gap: 8px;
  margin-top: 18px;
  padding: 11px 13px;
  border: 1px solid var(--line);
  border-radius: 12px;
  background: #f5f2ea;
  font-size: 0.82rem;
  line-height: 1.45;
  color: var(--ink-soft);
}

.buyer-note svg {
  flex: none;
  margin-top: 1px;
  color: var(--brand-2);
}

@media (max-width: 560px) {
  .buyer-panel {
    padding: 18px 16px;
  }

  .buyer-grid {
    grid-template-columns: minmax(0, 1fr);
    gap: 12px;
    margin-top: 16px;
  }

  .buyer-field--wide {
    grid-column: auto;
  }
}
</style>
