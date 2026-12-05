import {defineConfig} from 'vite'
import react from '@vitejs/plugin-react'
import tailwindcss from "@tailwindcss/vite";

export default defineConfig({
    plugins: [react(), tailwindcss()],
    resolve: {
        dedupe: ['react', 'react-dom'],
    },
    base: '/app/',
    build: {
        outDir: '../wwwroot/app',
        emptyOutDir: true,
        cssCodeSplit: false,
        rollupOptions: {
            output: {
                entryFileNames: 'main.js',
                assetFileNames: '[name][extname]',
            },
        },
    },
})