// =============================================================================
// MSAL Configuration for Azure Entra ID
// =============================================================================
import { Configuration, LogLevel } from '@azure/msal-browser';

export const msalConfig: Configuration = {
  auth: {
    clientId: process.env.NEXT_PUBLIC_AZURE_AD_CLIENT_ID ?? '',
    authority: `https://login.microsoftonline.com/${process.env.NEXT_PUBLIC_AZURE_AD_TENANT_ID ?? 'common'}`,
    redirectUri: process.env.NEXT_PUBLIC_REDIRECT_URI ?? 'http://localhost:3000',
    postLogoutRedirectUri: '/',
  },
  cache: {
    cacheLocation: 'sessionStorage', // SECURITY: Use sessionStorage instead of localStorage
    storeAuthStateInCookie: false,
  },
  system: {
    loggerOptions: {
      logLevel: LogLevel.Warning,
    },
  },
};

export const loginRequest = {
  scopes: ['openid', 'profile', 'email', 'api://eshop-api/Catalog.Read'],
};

export const apiScopes = {
  catalog: ['api://eshop-api/Catalog.Read', 'api://eshop-api/Catalog.Write'],
  inventory: ['api://eshop-api/Inventory.Read'],
};
