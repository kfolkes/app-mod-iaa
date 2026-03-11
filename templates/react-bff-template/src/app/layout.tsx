// =============================================================================
// React BFF — Root Layout (Server Component)
// Next.js 15 App Router — follows react-bff-rules.md
// =============================================================================
import type { Metadata } from 'next';
import { MsalProvider } from './providers/msal-provider';
import './globals.css';

export const metadata: Metadata = {
  title: 'eShop — React BFF',
  description: 'eShop modernized frontend with Next.js 15 BFF pattern',
};

export default function RootLayout({ children }: { children: React.ReactNode }) {
  return (
    <html lang="en">
      <body className="bg-gray-50 text-gray-900 antialiased">
        <MsalProvider>
          <header className="border-b bg-white px-6 py-4 shadow-sm">
            <nav className="mx-auto flex max-w-7xl items-center justify-between">
              <h1 className="text-xl font-bold text-blue-700">eShop</h1>
              <div className="flex gap-4">
                <a href="/catalog" className="hover:text-blue-600">Catalog</a>
                <a href="/inventory" className="hover:text-blue-600">Inventory</a>
              </div>
            </nav>
          </header>
          <main className="mx-auto max-w-7xl px-6 py-8">{children}</main>
        </MsalProvider>
      </body>
    </html>
  );
}
