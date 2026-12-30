import { createI18n } from 'vue-i18n';
import ru from './ru';
import en from './en';

export type AppLocale = 'ru' | 'en';

const STORAGE_KEY = 'gector-sale-locale';

function detectInitialLocale(): AppLocale {
  if (typeof window === 'undefined') return 'ru';
  try {
    const saved = window.localStorage.getItem(STORAGE_KEY);
    if (saved === 'ru' || saved === 'en') return saved;
  } catch {
    // localStorage may be unavailable
  }
  return 'ru';
}

export const i18n = createI18n({
  legacy: false,
  locale: detectInitialLocale(),
  fallbackLocale: 'ru',
  messages: { ru, en },
});

export function currentLocale(): AppLocale {
  return i18n.global.locale.value as AppLocale;
}

export function setLocale(locale: AppLocale): void {
  i18n.global.locale.value = locale;
  try {
    window.localStorage.setItem(STORAGE_KEY, locale);
  } catch {
    // ignore storage errors
  }
  document.documentElement.lang = locale;
}

export function syncDocumentLang(): void {
  document.documentElement.lang = currentLocale();
}
