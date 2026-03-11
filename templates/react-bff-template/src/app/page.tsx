export default function Home() {
  return (
    <div className="space-y-6">
      <h2 className="text-3xl font-bold">Welcome to eShop</h2>
      <p className="text-gray-600">
        Modernized with Next.js 15 App Router, React 19 Server Components, and the BFF pattern.
      </p>
      <div className="grid grid-cols-1 gap-6 md:grid-cols-2">
        <a
          href="/catalog"
          className="rounded-lg border bg-white p-6 shadow-sm transition hover:shadow-md"
        >
          <h3 className="text-lg font-semibold">Catalog</h3>
          <p className="text-sm text-gray-500">Browse products with real-time inventory data</p>
        </a>
        <a
          href="/inventory"
          className="rounded-lg border bg-white p-6 shadow-sm transition hover:shadow-md"
        >
          <h3 className="text-lg font-semibold">Inventory</h3>
          <p className="text-sm text-gray-500">View stock levels across warehouses</p>
        </a>
      </div>
    </div>
  );
}
