import { defineConfig } from 'orval'

// Generates typed fetch functions and TanStack Query hooks from the API's OpenAPI document.
//   npm run api:spec      refresh openapi.json from a running API (http://localhost:5269)
//   npm run api:generate  regenerate src/api/generated from openapi.json
export default defineConfig({
  api: {
    input: {
      target: './openapi.json',
    },
    output: {
      mode: 'tags-split',
      target: './src/api/generated/endpoints.ts',
      schemas: './src/api/generated/model',
      client: 'react-query',
      httpClient: 'fetch',
      clean: true,
      override: {
        // All requests go through our fetch wrapper: base URL, JWT header, ProblemDetails errors.
        mutator: {
          path: './src/api/http.ts',
          name: 'apiFetch',
        },
        fetch: {
          // Hooks resolve to the response body itself rather than a { data, status, headers } envelope.
          includeHttpResponseReturnType: false,
        },
      },
    },
  },
})
