import react, { reactCompilerPreset } from "@vitejs/plugin-react";
import babel from "@rolldown/plugin-babel";
import { defineConfig } from "vite";

// https://vite.dev/config/
export default defineConfig({
  plugins: [
    react(),
    babel({
      presets: [reactCompilerPreset()],
    }),
  ],
  server: {
    port: 5173,
    strictPort: true,
    proxy: {
      "/api": {
        target: "https://localhost:7057",
        changeOrigin: true,
        secure: false,
      },
      "/swagger": {
        target: "https://localhost:7057",
        changeOrigin: true,
        secure: false,
      },
      "/health": {
        target: "https://localhost:7057",
        changeOrigin: true,
        secure: false,
      },
    },
  },
});
