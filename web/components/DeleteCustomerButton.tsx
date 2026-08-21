"use client";

import { useRouter } from "next/navigation";
import { useState, useTransition } from "react";
import { deleteCustomerAction } from "@/lib/actions";

interface DeleteCustomerButtonProps {
  id: number;
  name: string;
  /** Where to navigate after a successful delete. Omit to stay put (e.g. on the list page). */
  redirectTo?: string;
  className?: string;
}

const DEFAULT_CLASS =
  "font-medium text-red-600 transition-colors hover:underline disabled:cursor-not-allowed disabled:opacity-60 dark:text-red-400";

export default function DeleteCustomerButton({
  id,
  name,
  redirectTo,
  className,
}: DeleteCustomerButtonProps) {
  const router = useRouter();
  const [isPending, startTransition] = useTransition();
  const [error, setError] = useState<string | null>(null);

  function handleDelete() {
    if (!window.confirm(`Delete ${name}? They will no longer appear in the customer list.`)) {
      return;
    }
    setError(null);
    startTransition(async () => {
      const result = await deleteCustomerAction(id);
      if (result.status === "error") {
        setError(result.message ?? "Something went wrong.");
        return;
      }
      if (redirectTo) {
        router.push(redirectTo);
      }
    });
  }

  return (
    <span className="inline-flex flex-col items-end gap-1">
      <button
        type="button"
        onClick={handleDelete}
        disabled={isPending}
        className={className ?? DEFAULT_CLASS}
      >
        {isPending ? "Deleting…" : "Delete"}
      </button>
      {error && (
        <span role="alert" className="text-xs text-red-600 dark:text-red-400">
          {error}
        </span>
      )}
    </span>
  );
}
