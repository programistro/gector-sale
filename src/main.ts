import '@fontsource-variable/manrope';
import './styles/tokens.css';
import './styles/base.css';

import { createApp } from 'vue';
import App from './App.vue';
import { router } from './router';
import { i18n, syncDocumentLang } from './i18n';

syncDocumentLang();

createApp(App).use(router).use(i18n).mount('#app');
