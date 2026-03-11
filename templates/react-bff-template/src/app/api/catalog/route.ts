// =============================================================================
// BFF API Route — Catalog Aggregation
// Server-side route handler that aggregates Catalog + Inventory for client components
// =============================================================================
import { NextRequest, NextResponse } from 'next/server';

const CATALOG_URL = process.env.CATALOG_SERVICE_URL ?? 'http://localhost:5001';
const INVENTORY_URL = process.env.INVENTORY_SERVICE_URL ?? 'http://localhost:5002';

export async function GET(request: NextRequest) {
  const { searchParams } = new URL(request.url);
  const page = searchParams.get('page') ?? '1';
  const pageSize = searchParams.get('pageSize') ?? '10';

  try {
    // Fetch catalog items
    const catalogRes = await fetch(
      `${CATALOG_URL}/api/catalog?page=${encodeURIComponent(page)}&pageSize=${encodeURIComponent(pageSize)}`,
      {
        headers: {
          Authorization: request.headers.get('Authorization') ?? '',
          'Content-Type': 'application/json',
        },
      }
    );

    if (!catalogRes.ok) {
      return NextResponse.json(
        { error: 'Catalog service unavailable' },
        { status: catalogRes.status }
      );
    }

    const catalogItems = await catalogRes.json();

    // Enrich with inventory data (parallel fetches)
    const enrichedItems = await Promise.all(
      catalogItems.map(async (item: { id: number }) => {
        try {
          const stockRes = await fetch(
            `${INVENTORY_URL}/api/inventory/stock/${encodeURIComponent(item.id)}`,
            { signal: AbortSignal.timeout(3000) }
          );
          const stock = stockRes.ok ? await stockRes.json() : null;
          return {
            ...item,
            availableStock: stock?.quantityAvailable ?? 0,
            isInStock: (stock?.quantityAvailable ?? 0) > 0,
          };
        } catch {
          // Circuit-breaker fallback: return item without stock data
          return { ...item, availableStock: 0, isInStock: false };
        }
      })
    );

    return NextResponse.json(enrichedItems);
  } catch {
    return NextResponse.json({ error: 'Internal server error' }, { status: 500 });
  }
}
