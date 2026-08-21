import Link from "next/link";

export default function CustomerNotFound() {
  return (
    <div className="mx-auto max-w-2xl px-6 py-16 text-center">
      <h1 className="mb-2 text-2xl font-semibold">Customer not found</h1>
      <p className="mb-6 text-sm text-zinc-600 dark:text-zinc-400">
        It may have been deleted, or the link is incorrect.
      </p>
      <Link
        href="/customers"
        className="text-sm font-medium text-blue-600 hover:underline dark:text-blue-400"
      >
        ← Back to customers
      </Link>
    </div>
  );
}
