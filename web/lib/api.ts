import { API_BASE_URL } from "./config";
import type { Customer, PagedResult } from "./types";

/** Thrown when the API responds with a non-OK status the caller isn't handling explicitly. */
export class ApiError extends Error {
  constructor(
    message: string,
    public readonly status: number,
  ) {
    super(message);
    this.name = "ApiError";
  }
}

export interface CustomerListParams {
  page?: number;
  pageSize?: number;
  search?: string;
}

/** Server-side only: fetches a page of customers straight from the .NET API. */
export async function getCustomers({
  page = 1,
  pageSize = 10,
  search,
}: CustomerListParams): Promise<PagedResult<Customer>> {
  const url = new URL("/api/customers", API_BASE_URL);
  url.searchParams.set("pageNumber", String(page));
  url.searchParams.set("pageSize", String(pageSize));
  if (search) {
    url.searchParams.set("search", search);
  }

  let response: Response;
  try {
    response = await fetch(url, { cache: "no-store" });
  } catch {
    throw new ApiError(
      `Could not reach the customers API at ${API_BASE_URL}. Is it running?`,
      0,
    );
  }

  if (!response.ok) {
    throw new ApiError(`Failed to load customers (HTTP ${response.status}).`, response.status);
  }

  return response.json();
}

/** Server-side only: fetches a single customer, or null if it doesn't exist. */
export async function getCustomerById(id: number): Promise<Customer | null> {
  let response: Response;
  try {
    response = await fetch(new URL(`/api/customers/${id}`, API_BASE_URL), {
      cache: "no-store",
    });
  } catch {
    throw new ApiError(
      `Could not reach the customers API at ${API_BASE_URL}. Is it running?`,
      0,
    );
  }

  if (response.status === 404) {
    return null;
  }

  if (!response.ok) {
    throw new ApiError(`Failed to load customer (HTTP ${response.status}).`, response.status);
  }

  return response.json();
}
