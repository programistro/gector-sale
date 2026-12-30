import { fileURLToPath, URL } from 'node:url';
import { defineConfig } from 'vite';
import vue from '@vitejs/plugin-vue';

const apiProxyTarget = process.env.VITE_API_PROXY_TARGET ?? 'http://127.0.0.1:8081';

const proxy = {
  '/api': { target: apiProxyTarget, changeOrigin: true },
  '/swagger': { target: apiProxyTarget, changeOrigin: true },
  '/health': { target: apiProxyTarget, changeOrigin: true },
};

export default defineConfig({
  plugins: [vue()],
  resolve: {
    alias: {
      '@': fileURLToPath(new URL('./src', import.meta.url)),
    },
  },
  server: { port: 5173, proxy },
  preview: { port: 4173, proxy },
});
