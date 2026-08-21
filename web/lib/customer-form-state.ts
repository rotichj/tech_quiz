// Kept out of lib/actions.ts on purpose: a "use server" file may only export
// async functions, so the shared state type/default live here instead.
export interface CustomerFormState {
  status: "idle" | "error";
  message?: string;
  /** Field name (lowercased) -> validation messages, sourced from the API's ValidationProblemDetails. */
  fieldErrors?: Record<string, string[]>;
  /** Echoes what the user submitted so the form can be repopulated after an error. */
  values?: Record<string, string>;
}

export const initialCustomerFormState: CustomerFormState = { status: "idle" };

export interface DeleteCustomerResult {
  status: "ok" | "error";
  message?: string;
}
