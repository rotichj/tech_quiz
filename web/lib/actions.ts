"use server";

import { revalidatePath } from "next/cache";
import { redirect } from "next/navigation";
import { API_BASE_URL } from "./config";
import type { CustomerFormState, DeleteCustomerResult } from "./customer-form-state";
import type { Gender, ProblemDetails } from "./types";

function buildCustomerPayload(formData: FormData) {
  const middleName = (formData.get("middleName") as string | null)?.trim() ?? "";
  const address = (formData.get("address") as string | null)?.trim() ?? "";

  return {
    firstName: ((formData.get("firstName") as string | null) ?? "").trim(),
    middleName: middleName || null,
    email: ((formData.get("email") as string | null) ?? "").trim(),
    country: ((formData.get("country") as string | null) ?? "").trim(),
    phone: ((formData.get("phone") as string | null) ?? "").trim(),
    gender: formData.get("gender") as Gender,
    address: address || null,
  };
}

const FORM_FIELDS = [
  "firstName",
  "middleName",
  "email",
  "country",
  "phone",
  "gender",
  "address",
] as const;

/** Echoes back whatever the user typed, so a form re-render after an error doesn't lose it. */
function extractSubmittedValues(formData: FormData): Record<string, string> {
  const values: Record<string, string> = {};
  for (const field of FORM_FIELDS) {
    values[field] = (formData.get(field) as string | null) ?? "";
  }
  return values;
}

async function submitCustomer(
  url: string,
  method: "POST" | "PUT",
  formData: FormData,
): Promise<CustomerFormState> {
  const values = extractSubmittedValues(formData);

  let response: Response;
  try {
    response = await fetch(url, {
      method,
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(buildCustomerPayload(formData)),
    });
  } catch {
    return {
      status: "error",
      message: `Could not reach the customers API at ${API_BASE_URL}. Is it running?`,
      values,
    };
  }

  if (response.ok) {
    // Successful create/update — outside the try/catch above so this control-flow
    // exception isn't accidentally swallowed.
    revalidatePath("/customers");
    redirect("/customers");
  }

  const problem = (await response.json().catch(() => null)) as ProblemDetails | null;

  if (response.status === 400) {
    const fieldErrors: Record<string, string[]> = {};
    for (const [key, messages] of Object.entries(problem?.errors ?? {})) {
      fieldErrors[key.toLowerCase()] = messages;
    }
    return {
      status: "error",
      message: problem?.title ?? "Please fix the highlighted fields.",
      fieldErrors,
      values,
    };
  }

  if (response.status === 409) {
    return {
      status: "error",
      message: problem?.detail ?? "A customer with this email already exists.",
      values,
    };
  }

  if (response.status === 404) {
    return { status: "error", message: "This customer no longer exists.", values };
  }

  return {
    status: "error",
    message: problem?.detail ?? `Unexpected error (HTTP ${response.status}).`,
    values,
  };
}

export async function createCustomerAction(
  _prevState: CustomerFormState,
  formData: FormData,
): Promise<CustomerFormState> {
  return submitCustomer(`${API_BASE_URL}/api/customers`, "POST", formData);
}

export async function updateCustomerAction(
  id: number,
  _prevState: CustomerFormState,
  formData: FormData,
): Promise<CustomerFormState> {
  return submitCustomer(`${API_BASE_URL}/api/customers/${id}`, "PUT", formData);
}

/**
 * Soft-deletes a customer (DELETE /api/customers/{id}). Invoked directly from a Client
 * Component event handler rather than a <form action>, since there's no form data involved.
 */
export async function deleteCustomerAction(id: number): Promise<DeleteCustomerResult> {
  let response: Response;
  try {
    response = await fetch(`${API_BASE_URL}/api/customers/${id}`, { method: "DELETE" });
  } catch {
    return {
      status: "error",
      message: `Could not reach the customers API at ${API_BASE_URL}. Is it running?`,
    };
  }

  if (response.ok || response.status === 404) {
    // Already-gone (404) is treated as success too — the end state the user wanted is reached.
    revalidatePath("/customers");
    return { status: "ok" };
  }

  const problem = (await response.json().catch(() => null)) as ProblemDetails | null;
  return {
    status: "error",
    message: problem?.detail ?? `Unexpected error (HTTP ${response.status}).`,
  };
}
