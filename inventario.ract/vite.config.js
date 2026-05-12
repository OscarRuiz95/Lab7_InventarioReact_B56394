import { defineConfig } from 'vite';
import plugin from '@vitejs/plugin-react';

// https://vitejs.dev/config/
export default defineConfig({
    plugins: [plugin()],
    server: {
        port: 51406,
        proxy: {
            '/api': {
                // Use HTTP backend address from launchSettings (5211) to avoid HTTPS cert issues
                target: 'http://localhost:5211',
                changeOrigin: true,
                secure: false,
            },
        },
    }
})