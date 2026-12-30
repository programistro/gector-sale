<script setup lang="ts">
import { useI18n } from 'vue-i18n';
import { setLocale, type AppLocale } from '@/i18n';

const { t, locale } = useI18n();

const locales: { code: AppLocale; label: string }[] = [
  { code: 'ru', label: 'RU' },
  { code: 'en', label: 'EN' },
];
</script>

<template>
  <header class="site-header">
    <div class="container site-header__inner">
      <RouterLink
        to="/"
        class="brand"
        :aria-label="`${t('brand.name')} — ${t('brand.cabinet')}`"
      >
        <span class="brand__mark" aria-hidden="true">
          <svg viewBox="0 0 40 40" width="40" height="40" fill="none">
            <rect width="40" height="40" rx="11" fill="currentColor" />
            <path
              d="M11 12.5h18v4.4h-12.6v6.2h6.3v-2.6h-4.6v-4.2h9.3v11.2H11V12.5Z"
              fill="#F6F2E8"
            />
            <circle cx="29.2" cy="10.8" r="3" fill="#E8A33D" />
          </svg>
        </span>
        <span class="brand__text">
          <span class="brand__name">{{ t('brand.name') }}</span>
          <span class="brand__sub">{{ t('brand.cabinet') }}</span>
        </span>
      </RouterLink>

      <div class="site-header__right">
        <RouterLink to="/" class="header-link">{{ t('common.toScenarios') }}</RouterLink>
        <div class="lang-switch" role="group" :aria-label="t('common.language')">
          <button
            v-for="item in locales"
            :key="item.code"
            type="button"
            class="lang-switch__btn"
            :class="{ 'is-active': locale === item.code }"
            :aria-pressed="locale === item.code"
            @click="setLocale(item.code)"
          >
            {{ item.label }}
          </button>
        </div>
      </div>
    </div>
  </header>
</template>

<style scoped>
.site-header {
  position: sticky;
  top: 0;
  z-index: 40;
  background: rgba(243, 240, 233, 0.84);
  border-bottom: 1px solid rgba(223, 218, 205, 0.8);
  backdrop-filter: blur(14px);
  -webkit-backdrop-filter: blur(14px);
}

.site-header__inner {
  min-height: var(--header-h);
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 16px;
}

.brand {
  display: inline-flex;
  align-items: center;
  gap: 12px;
  color: var(--brand);
  border-radius: 12px;
}

.brand__mark {
  width: 40px;
  height: 40px;
  flex: none;
  filter: drop-shadow(0 8px 14px rgba(18, 63, 54, 0.22));
}

.brand__mark svg {
  width: 100%;
  height: 100%;
}

.brand__text {
  display: flex;
  flex-direction: column;
  line-height: 1.15;
}

.brand__name {
  font-size: 1.13rem;
  font-weight: 800;
  letter-spacing: -0.025em;
  color: var(--ink);
}

.brand__sub {
  font-size: 0.76rem;
  font-weight: 600;
  letter-spacing: 0.01em;
  color: var(--muted);
}

.site-header__right {
  display: flex;
  align-items: center;
  gap: 18px;
}

.header-link {
  font-size: 0.88rem;
  font-weight: 650;
  color: var(--ink-soft);
  padding: 6px 2px;
  border-radius: 6px;
  transition: color 0.15s ease;
}

.header-link:hover {
  color: var(--brand);
}

.lang-switch {
  display: inline-flex;
  padding: 3px;
  gap: 2px;
  border: 1px solid var(--line);
  border-radius: var(--radius-pill);
  background: rgba(255, 255, 255, 0.55);
}

.lang-switch__btn {
  border: 0;
  background: transparent;
  border-radius: var(--radius-pill);
  padding: 5px 11px;
  font-size: 0.75rem;
  font-weight: 750;
  letter-spacing: 0.04em;
  color: var(--muted);
  cursor: pointer;
  transition:
    background-color 0.15s ease,
    color 0.15s ease;
}

.lang-switch__btn:hover {
  color: var(--ink);
}

.lang-switch__btn.is-active {
  background: var(--brand);
  color: var(--cream);
}

@media (max-width: 640px) {
  .site-header__inner {
    min-height: 66px;
  }

  .brand__mark {
    width: 34px;
    height: 34px;
  }

  .brand__name {
    font-size: 1rem;
  }

  .brand__sub {
    display: none;
  }

  .header-link {
    display: none;
  }
}
</style>
