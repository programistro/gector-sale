<script setup lang="ts">
import { computed } from 'vue';
import { useI18n } from 'vue-i18n';
import type { PaymentState } from '@/domain/types';

const props = defineProps<{ payment: PaymentState }>();
const { t } = useI18n();

const tone = computed(() => {
  if (props.payment === 'paid') return 'ok';
  if (props.payment === 'unpaid') return 'warn';
  return 'neutral';
});
</script>

<template>
  <span class="payment-badge" :class="`payment-badge--${tone}`">
    <span class="payment-badge__dot" aria-hidden="true"></span>
    {{ t(`payments.${payment}`) }}
  </span>
</template>
