// MSAL Provider — wraps the app with MSAL authentication context
'use client';

import { MsalProvider as MsalReactProvider } from '@azure/msal-react';
import { PublicClientApplication } from '@azure/msal-browser';
import { msalConfig } from '@/lib/auth-config';

const msalInstance = new PublicClientApplication(msalConfig);

export function MsalProvider({ children }: { children: React.ReactNode }) {
  return <MsalReactProvider instance={msalInstance}>{children}</MsalReactProvider>;
}
