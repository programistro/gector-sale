<script setup lang="ts">
import { watch } from 'vue';
import { useRoute } from 'vue-router';
import { useI18n } from 'vue-i18n';
import AppHeader from '@/components/AppHeader.vue';
import AppFooter from '@/components/AppFooter.vue';
import { order } from '@/domain/scenarios';

const route = useRoute();
const { t, locale } = useI18n();

function updateDocumentMeta() {
  const key = route.name === 'order' ? 'meta.orderTitle' : 'meta.showcaseTitle';
  document.title = t(key, { number: order.number });
  document.documentElement.lang = locale.value;
}

watch([() => route.fullPath, locale], updateDocumentMeta, { immediate: true });
</script>

<template>
  <a class="skip-link" href="#main">{{ t('common.skipToContent') }}</a>
  <AppHeader />
  <RouterView v-slot="{ Component }">
    <component :is="Component" :key="route.path" />
  </RouterView>
  <AppFooter />
</template>
