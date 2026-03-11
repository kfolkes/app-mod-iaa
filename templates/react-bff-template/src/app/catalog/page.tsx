// =============================================================================
// BFF Server Component — Catalog Page
// Data fetching happens server-side (React Server Component = BFF layer)
// =============================================================================

interface CatalogItem {
  id: number;
  name: string;
  description: string;
  price: number;
  pictureUri: string | null;
  brandName: string | null;
  typeName: string | null;
  availableStock: number;
  isInStock: boolean;
}

async function getCatalogItems(): Promise<CatalogItem[]> {
  const baseUrl = process.env.CATALOG_SERVICE_URL ?? 'http://localhost:5001';
  const res = await fetch(`${baseUrl}/api/catalog`, {
    next: { revalidate: 30 }, // ISR: revalidate every 30 seconds
    headers: { 'Content-Type': 'application/json' },
  });

  if (!res.ok) {
    throw new Error(`Catalog service returned ${res.status}`);
  }
  return res.json();
}

export default async function CatalogPage() {
  let items: CatalogItem[] = [];
  let error: string | null = null;

  try {
    items = await getCatalogItems();
  } catch (e) {
    error = e instanceof Error ? e.message : 'Failed to load catalog';
  }

  return (
    <div className="space-y-6">
      <h2 className="text-2xl font-bold">Product Catalog</h2>

      {error && (
        <div className="rounded-md border-l-4 border-red-500 bg-red-50 p-4 text-red-700">
          {error}
        </div>
      )}

      <div className="grid grid-cols-1 gap-4 sm:grid-cols-2 lg:grid-cols-3">
        {items.map((item) => (
          <div key={item.id} className="rounded-lg border bg-white p-4 shadow-sm">
            <h3 className="font-semibold">{item.name}</h3>
            <p className="text-sm text-gray-500">{item.brandName} &middot; {item.typeName}</p>
            <p className="mt-2 text-lg font-bold">${item.price.toFixed(2)}</p>
            <p className={`mt-1 text-sm ${item.isInStock ? 'text-green-600' : 'text-red-600'}`}>
              {item.isInStock ? `In Stock (${item.availableStock})` : 'Out of Stock'}
            </p>
          </div>
        ))}
      </div>
    </div>
  );
}
