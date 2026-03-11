# React BFF Boilerplate Template (Next.js 15)

> Part of the eShop modernization demo — see [react-bff-rules.md](../../.github/rules/react-bff-rules.md)

## What This Template Provides

A ready-to-use React BFF with:

- **Next.js 15** App Router + React 19
- **React Server Components** as the BFF data-fetching layer
- **API Route Handlers** for client-component aggregation
- **MSAL.js** (`@azure/msal-react`) for Azure Entra ID authentication
- **TypeScript** strict mode
- **Tailwind CSS** for styling
- **CSP headers** + security headers in `next.config.mjs`
- **ISR** (Incremental Static Regeneration) for catalog pages
- **Docker**: Multi-stage build, standalone output, non-root user

## Project Structure

```
src/
├── app/
│   ├── layout.tsx           # Root layout with MSAL provider
│   ├── page.tsx             # Home page
│   ├── globals.css          # Tailwind imports
│   ├── catalog/
│   │   └── page.tsx         # Server Component — BFF data fetching
│   ├── api/
│   │   └── catalog/
│   │       └── route.ts     # API Route — aggregation endpoint
│   └── providers/
│       └── msal-provider.tsx # Client-side auth wrapper
└── lib/
    └── auth-config.ts       # MSAL configuration
```

## Quick Start

```bash
cd templates/react-bff-template
npm install
npm run dev
# App starts at http://localhost:3000
```

## Environment Variables

| Variable | Description |
|---|---|
| `NEXT_PUBLIC_AZURE_AD_CLIENT_ID` | Entra ID app registration client ID |
| `NEXT_PUBLIC_AZURE_AD_TENANT_ID` | Entra ID tenant ID |
| `NEXT_PUBLIC_REDIRECT_URI` | Auth redirect URI |
| `CATALOG_SERVICE_URL` | Backend catalog service URL |
| `INVENTORY_SERVICE_URL` | Backend inventory service URL |

## Architecture Alignment

| Pattern | Implementation | Reference |
|---|---|---|
| BFF | React Server Components + API Routes | [BFF Pattern](https://learn.microsoft.com/en-us/azure/architecture/patterns/backends-for-frontends) |
| Security | MSAL.js + CSP headers + sessionStorage | [Zero Trust](https://learn.microsoft.com/en-us/azure/architecture/guide/security/conditional-access-architecture) |
| Resilience | AbortSignal.timeout + fallback responses | [Circuit Breaker](https://learn.microsoft.com/en-us/azure/architecture/patterns/circuit-breaker) |
