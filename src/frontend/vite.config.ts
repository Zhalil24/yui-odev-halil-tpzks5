import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

// In development /api is proxied to the backend, so the browser talks to one origin (no CORS).
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': 'http://localhost:5080',
    },
  },
});
