# React BFF Base Template Rules

> Reference: [Microsoft Architecture Center — Web Application Architecture](https://learn.microsoft.com/en-us/azure/architecture/web-apps/app-service/architectures/basic-web-app)  
> Companion: [BFF Rules](bff-rules.md) — read that first for pattern-level rules.

## Framework Choice

**Next.js 15 with App Router** — mandatory for this demo.

- Server Components provide the BFF layer (data fetching on the server, no client-side API keys).
- API Route Handlers (`app/api/`) aggregate downstream .NET 10 service calls.
- TypeScript REQUIRED — no plain JavaScript.

## Project Structure

```
react-bff/
├── next.config.ts
├── package.json
├── tsconfig.json
├── tailwind.config.ts
├── .eslintrc.json                 # Security rules enabled
├── Dockerfile                     # Multi-stage build (node → production)
├── middleware.ts                   # Auth guard (MSAL.js redirect)
├── app/
│   ├── layout.tsx                 # Root layout with MsalProvider
│   ├── page.tsx                   # Home / Catalog listing (Server Component)
│   ├── catalog/
│   │   ├── page.tsx               # Catalog browse (Server Component — fetches from BFF API)
│   │   ├── [id]/
│   │   │   └── page.tsx           # Catalog detail
│   │   ├── create/
│   │   │   └── page.tsx           # Create form (Client Component)
│   │   └── edit/
│   │       └── page.tsx           # Edit form (Client Component)
│   ├── inventory/
│   │   └── page.tsx               # Inventory dashboard
│   ├── api/
│   │   ├── catalog/
│   │   │   ├── route.ts           # BFF: GET/POST → CatalogService
│   │   │   └── [id]/
│   │   │       └── route.ts       # BFF: GET/PUT/DELETE → CatalogService
│   │   └── inventory/
│   │       └── [id]/
│   │           └── adjust/
│   │               └── route.ts   # BFF: POST → InventoryService
│   └── auth/
│       ├── signin/page.tsx
│       └── signout/page.tsx
├── components/
│   ├── ui/                        # Shared UI components (buttons, cards, tables)
│   ├── CatalogGrid.tsx            # Client Component — interactive catalog grid
│   ├── InventoryForm.tsx          # Client Component — stock adjustment form
│   └── AuthGuard.tsx              # Client Component — auth state wrapper
├── lib/
│   ├── auth.ts                    # MSAL.js configuration + token helpers
│   ├── api-client.ts              # Typed fetch wrapper for BFF API routes
│   └── service-clients/
│       ├── catalog-client.ts      # Server-side: calls .NET 10 Catalog Service
│       └── inventory-client.ts    # Server-side: calls .NET 10 Inventory Service
├── types/
│   ├── catalog.ts                 # CatalogItem, CatalogBrand, CatalogType
│   └── inventory.ts               # InventoryAdjustment, StockStatus
└── __tests__/
    ├── api/catalog.test.ts
    └── components/CatalogGrid.test.tsx
```

## Mandatory Conventions

### TypeScript
- **Strict mode** enabled: `"strict": true` in `tsconfig.json`.
- All API responses typed — never use `any`. Use `unknown` for external data and validate with Zod or `zod`.
- Interface-first design: define types in `types/` before implementing components.

### Server Components (BFF Layer)
```typescript
// app/catalog/page.tsx — Server Component (default in App Router)
import { getCatalogItems } from '@/lib/service-clients/catalog-client';

export default async function CatalogPage() {
  const items = await getCatalogItems(); // Fetches from .NET 10 service on the SERVER
  return <CatalogGrid items={items} />;  // Passes data to Client Component
}
```
- **Server Components fetch data** — they ARE the BFF. No API calls from the browser for read operations.
- **Client Components handle interactivity** — forms, modals, real-time updates.
- Never import `'use client'` components into server-side data fetching logic.

### API Route Handlers (BFF Aggregation)
```typescript
// app/api/catalog/route.ts — BFF aggregation endpoint
import { getToken } from '@/lib/auth';
import { getCatalogWithInventory } from '@/lib/service-clients/catalog-client';

export async function GET(request: Request) {
  const token = await getToken(request);
  if (!token) return Response.json({ error: 'Unauthorized' }, { status: 401 });

  const data = await getCatalogWithInventory(token);
  return Response.json(data);
}
```
- API routes handle **write operations** and **complex aggregations** that Server Components can't do inline.
- Always validate auth before calling downstream services.
- Return proper HTTP status codes (400, 401, 403, 404, 500).

### Authentication (MSAL.js + Entra ID)
```typescript
// lib/auth.ts
import { PublicClientApplication } from '@azure/msal-browser';
import { MsalProvider } from '@azure/msal-react';

export const msalConfig = {
  auth: {
    clientId: process.env.NEXT_PUBLIC_AZURE_CLIENT_ID!,
    authority: `https://login.microsoftonline.com/${process.env.NEXT_PUBLIC_AZURE_TENANT_ID}`,
    redirectUri: process.env.NEXT_PUBLIC_REDIRECT_URI,
  },
};
```
- **MSAL.js** (`@azure/msal-react`) for browser-side auth.
- **MSAL Node** (`@azure/msal-node`) for server-side token exchange in API routes.
- Auth tokens NEVER stored in `localStorage` — use MSAL's secure token cache.
- Environment variables for all auth configuration — never hardcode client IDs or tenant IDs.

### Styling
- **Tailwind CSS** — utility-first, no custom CSS files unless absolutely necessary.
- Dark mode support via `dark:` prefix classes.
- Responsive design: mobile-first breakpoints (`sm:`, `md:`, `lg:`).

### Security (ESLint Rules — MANDATORY)
```json
// .eslintrc.json
{
  "extends": ["next/core-web-vitals", "next/typescript"],
  "rules": {
    "react/no-danger": "error",
    "no-eval": "error",
    "no-implied-eval": "error",
    "no-new-func": "error"
  }
}
```
- **NEVER** use `dangerouslySetInnerHTML` — use DOMPurify if raw HTML is absolutely required.
- **NEVER** use `eval()`, `new Function()`, or `setTimeout(string)`.
- All user input validated on the server (API routes) before forwarding to domain services.
- CSP headers configured in `next.config.ts`:
```typescript
const securityHeaders = [
  { key: 'X-Frame-Options', value: 'DENY' },
  { key: 'X-Content-Type-Options', value: 'NOSNIFF' },
  { key: 'Referrer-Policy', value: 'strict-origin-when-cross-origin' },
  { key: 'Content-Security-Policy', value: "default-src 'self'; script-src 'self'; style-src 'self' 'unsafe-inline';" },
];
```

### Observability
- OpenTelemetry via `@opentelemetry/sdk-node` for server-side tracing.
- Propagate `traceparent` header to all downstream service calls.
- Client-side: Web Vitals reporting to Azure Monitor.
- Structured logging via `pino` (server-side) — JSON format for Azure Monitor ingestion.

### Docker
```dockerfile
FROM node:20-alpine AS base
FROM base AS deps
WORKDIR /app
COPY package.json package-lock.json ./
RUN npm ci --only=production

FROM base AS builder
WORKDIR /app
COPY --from=deps /app/node_modules ./node_modules
COPY . .
RUN npm run build

FROM base AS runner
WORKDIR /app
ENV NODE_ENV=production
COPY --from=builder /app/.next/standalone ./
COPY --from=builder /app/.next/static ./.next/static
COPY --from=builder /app/public ./public
EXPOSE 3000
CMD ["node", "server.js"]
```

## Anti-Patterns (NEVER do these)

- **Client-side API keys**: Never expose service URLs or API keys in browser JavaScript. All service calls go through Server Components or API routes.
- **Business logic in React**: React renders UI. Domain logic lives in .NET 10 services.
- **Prop drilling auth tokens**: Use MSAL context provider — never pass tokens as props.
- **`any` types**: TypeScript strict mode — no exceptions.
- **Direct service calls from Client Components**: Client Components call `/api/` routes (BFF). Server Components call services directly.
- **CSS-in-JS libraries**: Use Tailwind. No styled-components, emotion, or CSS modules.

## Testing Standards

- **Component tests**: React Testing Library + Jest — test user interactions, not implementation.
- **API route tests**: Mock downstream service clients, verify response shapes and status codes.
- **E2E tests**: Playwright for critical user flows (login → browse catalog → adjust inventory).
- **Minimum coverage**: 80% on API routes and aggregation logic.
