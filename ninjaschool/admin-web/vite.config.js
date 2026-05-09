import { defineConfig } from 'vite';
import react from '@vitejs/plugin-react';

export default defineConfig({
  plugins: [react()],
  // Use relative paths for assets so the same build works whether served at "/"
  // (production via embedded HttpServer) or any other prefix.
  base: './',
  build: {
    outDir: 'dist',
    emptyOutDir: true,
    // Single-file output keeps deployment trivial — AdminWeb.java just serves index.html + one JS + one CSS.
    rollupOptions: {
      output: {
        entryFileNames: 'assets/app.js',
        chunkFileNames: 'assets/[name].js',
        assetFileNames: 'assets/[name].[ext]',
      },
    },
  },
  server: {
    port: 5173,
    // npm run dev → React on :5173, but /api/* is proxied to the Java HttpServer on :8088
    proxy: {
      '/api': 'http://localhost:8088',
    },
  },
});
