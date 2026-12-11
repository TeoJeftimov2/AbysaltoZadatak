import { spawnSync } from 'node:child_process'
import { existsSync, mkdirSync, readFileSync } from 'node:fs'
import { homedir } from 'node:os'
import { join } from 'node:path'
import { tanstackRouter } from '@tanstack/router-plugin/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// The API the dev server proxies /api to. Override with API_URL=... npm run dev
const apiUrl = process.env.API_URL ?? 'http://localhost:5269'

/**
 * HTTPS for the dev server with the ASP.NET Core development certificate, which `dotnet dev-certs https --trust`
 * already made trusted for the API, so the browser shows no warning. It is exported once as PEM files to the
 * folder the ASP.NET Core SPA templates use.
 */
function devCertificate(): { cert: Buffer; key: Buffer } {
  const folder = process.env.APPDATA
    ? join(process.env.APPDATA, 'ASP.NET', 'https')
    : join(homedir(), '.aspnet', 'https')
  const name = 'AbySalto.Mid.Client'
  const certFile = join(folder, `${name}.pem`)
  const keyFile = join(folder, `${name}.key`)

  if (!existsSync(certFile) || !existsSync(keyFile)) {
    mkdirSync(folder, { recursive: true })
    const result = spawnSync(
      'dotnet',
      ['dev-certs', 'https', '--export-path', certFile, '--format', 'Pem', '--no-password'],
      { stdio: 'inherit' },
    )
    if (result.status !== 0) {
      throw new Error(
        'Could not export the ASP.NET Core development certificate. Run `dotnet dev-certs https --trust` and try again.',
      )
    }
  }

  return { cert: readFileSync(certFile), key: readFileSync(keyFile) }
}

// https://vite.dev/config/
export default defineConfig(({ command }) => ({
  plugins: [
    // File-based routing: generates src/routeTree.gen.ts from src/routes. Must come before the React plugin.
    tanstackRouter({ target: 'react', autoCodeSplitting: true }),
    react(),
  ],
  server: {
    port: 5173,
    // The API's SPA proxy waits for exactly this port, so fail instead of silently moving to 5174.
    strictPort: true,
    // Only the dev server needs the certificate; `vite build` doesn't, so building needs no .NET SDK.
    https: command === 'serve' ? devCertificate() : undefined,
    // Same-origin requests in development, so the browser needs no CORS (the API allows this origin anyway).
    proxy: {
      '/api': { target: apiUrl, changeOrigin: true },
    },
  },
}))
