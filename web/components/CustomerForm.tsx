"use client";

import Link from "next/link";
import { useActionState, useState, type FormEvent } from "react";
import { COUNTRY_OPTIONS, GENDER_OPTIONS } from "@/lib/types";
import type { Customer } from "@/lib/types";
import type { CustomerFormState } from "@/lib/customer-form-state";
import { initialCustomerFormState } from "@/lib/customer-form-state";
import { isValidPhone, phoneHint } from "@/lib/phone";

type CustomerAction = (
  state: CustomerFormState,
  formData: FormData,
) => Promise<CustomerFormState>;

interface CustomerFormProps {
  mode: "create" | "edit";
  action: CustomerAction;
  customer?: Customer;
}

function fieldError(state: CustomerFormState, name: string): string | undefined {
  return state.fieldErrors?.[name.toLowerCase()]?.[0];
}

/** Prefers what the user just typed (on error re-render) over the original record's value. */
function fieldValue(state: CustomerFormState, name: string, fallback?: string | null): string {
  return state.values?.[name] ?? fallback ?? "";
}

export default function CustomerForm({ mode, action, customer }: CustomerFormProps) {
  const [state, formAction, pending] = useActionState(action, initialCustomerFormState);

  const [country, setCountry] = useState(() => fieldValue(state, "country", customer?.country));
  const [phone, setPhone] = useState(() => fieldValue(state, "phone", customer?.phone));
  const [phoneError, setPhoneError] = useState<string | null>(null);

  function validatePhone(): boolean {
    if (!isValidPhone(phone, country)) {
      setPhoneError(`Enter a valid phone number (${phoneHint(country)}).`);
      return false;
    }
    setPhoneError(null);
    return true;
  }

  function handleSubmit(event: FormEvent<HTMLFormElement>) {
    // Client-side validation runs first; the server still re-validates everything
    // (including phone format) so this is purely a fast-feedback layer, not the
    // only line of defense.
    if (!validatePhone()) {
      event.preventDefault();
    }
  }

  return (
    // Keying on `state` forces the uncontrolled inputs below to remount (and pick up
    // fresh defaultValues) whenever the server returns a new error — otherwise React's
    // automatic form reset after a Server Action would leave the fields blank.
    <form
      key={JSON.stringify(state)}
      action={formAction}
      onSubmit={handleSubmit}
      className="space-y-6"
      noValidate
    >
      {state.status === "error" && state.message && (
        <p
          role="alert"
          aria-live="polite"
          className="rounded-md border border-red-300 bg-red-50 px-4 py-3 text-sm text-red-800 dark:border-red-900 dark:bg-red-950 dark:text-red-200"
        >
          {state.message}
        </p>
      )}

      <div className="grid grid-cols-1 gap-5 sm:grid-cols-2">
        <Field
          label="First name"
          name="firstName"
          required
          defaultValue={fieldValue(state, "firstName", customer?.firstName)}
          error={fieldError(state, "firstName")}
        />
        <Field
          label="Middle name"
          name="middleName"
          defaultValue={fieldValue(state, "middleName", customer?.middleName)}
          error={fieldError(state, "middleName")}
        />
        <Field
          label="Email"
          name="email"
          type="email"
          required
          defaultValue={fieldValue(state, "email", customer?.email)}
          error={fieldError(state, "email")}
        />

        <div>
          <label htmlFor="phone" className="mb-1 block text-sm font-medium text-foreground">
            Phone <span className="text-red-600">*</span>
          </label>
          <input
            id="phone"
            name="phone"
            type="tel"
            required
            value={phone}
            onChange={(event) => {
              setPhone(event.target.value);
              if (phoneError) {
                setPhoneError(null);
              }
            }}
            onBlur={validatePhone}
            placeholder={phoneHint(country)}
            aria-invalid={Boolean(phoneError || fieldError(state, "phone"))}
            className="w-full rounded-md border border-black/15 bg-background px-3 py-2 text-sm outline-none focus:border-foreground dark:border-white/20"
          />
          {(phoneError || fieldError(state, "phone")) && (
            <p className="mt-1 text-sm text-red-600">{phoneError ?? fieldError(state, "phone")}</p>
          )}
        </div>

        <div>
          <label htmlFor="country" className="mb-1 block text-sm font-medium text-foreground">
            Country <span className="text-red-600">*</span>
          </label>
          <select
            id="country"
            name="country"
            required
            value={country}
            onChange={(event) => setCountry(event.target.value)}
            className="w-full rounded-md border border-black/15 bg-background px-3 py-2 text-sm outline-none focus:border-foreground dark:border-white/20"
          >
            <option value="" disabled>
              Select a country
            </option>
            {COUNTRY_OPTIONS.map((option) => (
              <option key={option} value={option}>
                {option}
              </option>
            ))}
          </select>
          {fieldError(state, "country") && (
            <p className="mt-1 text-sm text-red-600">{fieldError(state, "country")}</p>
          )}
        </div>

        <div>
          <label htmlFor="gender" className="mb-1 block text-sm font-medium text-foreground">
            Gender <span className="text-red-600">*</span>
          </label>
          <select
            id="gender"
            name="gender"
            required
            defaultValue={fieldValue(state, "gender", customer?.gender)}
            className="w-full rounded-md border border-black/15 bg-background px-3 py-2 text-sm outline-none focus:border-foreground dark:border-white/20"
          >
            <option value="" disabled>
              Select a gender
            </option>
            {GENDER_OPTIONS.map((option) => (
              <option key={option} value={option}>
                {option}
              </option>
            ))}
          </select>
          {fieldError(state, "gender") && (
            <p className="mt-1 text-sm text-red-600">{fieldError(state, "gender")}</p>
          )}
        </div>

        <div className="sm:col-span-2">
          <Field
            label="Address"
            name="address"
            defaultValue={fieldValue(state, "address", customer?.address)}
            error={fieldError(state, "address")}
          />
        </div>
      </div>

      <div className="flex items-center gap-3 pt-2">
        <button
          type="submit"
          disabled={pending}
          className="rounded-md bg-foreground px-5 py-2 text-sm font-medium text-background transition-colors hover:bg-[#383838] disabled:cursor-not-allowed disabled:opacity-60 dark:hover:bg-[#ccc]"
        >
          {pending ? "Saving…" : mode === "create" ? "Create customer" : "Save changes"}
        </button>
        <Link
          href="/customers"
          className="rounded-md border border-black/15 px-5 py-2 text-sm font-medium transition-colors hover:bg-black/[.04] dark:border-white/20 dark:hover:bg-white/[.06]"
        >
          Cancel
        </Link>
      </div>
    </form>
  );
}

interface FieldProps {
  label: string;
  name: string;
  type?: string;
  required?: boolean;
  defaultValue?: string;
  error?: string;
}

function Field({ label, name, type = "text", required, defaultValue, error }: FieldProps) {
  return (
    <div>
      <label htmlFor={name} className="mb-1 block text-sm font-medium text-foreground">
        {label} {required && <span className="text-red-600">*</span>}
      </label>
      <input
        id={name}
        name={name}
        type={type}
        required={required}
        defaultValue={defaultValue}
        aria-invalid={Boolean(error)}
        className="w-full rounded-md border border-black/15 bg-background px-3 py-2 text-sm outline-none focus:border-foreground dark:border-white/20"
      />
      {error && <p className="mt-1 text-sm text-red-600">{error}</p>}
    </div>
  );
}
