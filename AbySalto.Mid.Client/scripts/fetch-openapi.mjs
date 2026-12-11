// Downloads the API's OpenAPI document into openapi.json, the input for `npm run api:generate` (Orval).
// The API must be running (Development environment, where Swagger is enabled).
//   npm run api:spec                                   from http://localhost:5269
//   API_URL=http://localhost:5000 npm run api:spec     from elsewhere
import { writeFile } from 'node:fs/promises'

const apiUrl = process.env.API_URL ?? 'http://localhost:5269'
const source = `${apiUrl}/swagger/v1/swagger.json`

const response = await fetch(source).catch((error) => {
  console.error(`Could not reach ${source}. Is the API running?\n${error.message}`)
  process.exit(1)
})
if (!response.ok) {
  console.error(`${source} returned ${response.status} ${response.statusText}`)
  process.exit(1)
}

const spec = await response.json()
await writeFile(new URL('../openapi.json', import.meta.url), `${JSON.stringify(spec, null, 2)}\n`)
console.log(`Saved openapi.json from ${source}`)
