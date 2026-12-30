<script setup lang="ts">
import { useI18n } from 'vue-i18n';

const { t } = useI18n();
const year = new Date().getFullYear();
</script>

<template>
  <footer class="site-footer">
    <div class="container site-footer__inner">
      <p>{{ t('footer.left', { year }) }}</p>
      <p class="site-footer__right">{{ t('footer.right') }}</p>
    </div>
  </footer>
</template>

<style scoped>
.site-footer {
  margin-top: 56px;
  border-top: 1px solid var(--line);
  padding: 22px 0 26px;
  font-size: 0.8rem;
  color: var(--muted);
}

.site-footer__inner {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 10px 24px;
  flex-wrap: wrap;
}

.site-footer__right {
  text-align: right;
}

@media (max-width: 560px) {
  .site-footer__inner {
    flex-direction: column;
    align-items: flex-start;
  }

  .site-footer__right {
    text-align: left;
  }
}
</style>
