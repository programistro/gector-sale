import { createRouter, createWebHistory } from 'vue-router';
import ShowcasePage from '@/pages/ShowcasePage.vue';
import OrderPage from '@/pages/OrderPage.vue';

export const router = createRouter({
  history: createWebHistory(import.meta.env.BASE_URL),
  routes: [
    { path: '/', name: 'showcase', component: ShowcasePage },
    { path: '/order', name: 'order', component: OrderPage },
    { path: '/:pathMatch(.*)*', redirect: '/' },
  ],
  scrollBehavior(to, from, savedPosition) {
    if (savedPosition) return savedPosition;
    // Переключение демо-состояния не должно сбрасывать прокрутку
    if (to.path === from.path) return undefined;
    return { top: 0 };
  },
});
