// Server-only: the .NET API base URL. Never prefixed with NEXT_PUBLIC_ because
// every call to it happens on the server (Server Components / Server Actions),
// so the browser never needs to know this address.
export const API_BASE_URL = process.env.API_BASE_URL ?? "http://localhost:5114";
