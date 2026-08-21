import Link from "next/link";
import type { ReactNode } from "react";
import DeleteCustomerButton from "@/components/DeleteCustomerButton";
import { getCustomers } from "@/lib/api";
import type { Customer } from "@/lib/types";

const PAGE_SIZE = 10;

function buildHref(params: { page?: number; search?: string }) {
  const usp = new URLSearchParams();
  if (params.page && params.page > 1) usp.set("page", String(params.page));
  if (params.search) usp.set("search", params.search);
  const qs = usp.toString();
  return qs ? `/customers?${qs}` : "/customers";
}

export default async function CustomersPage({
  searchParams,
}: {
  searchParams: Promise<{ page?: string; search?: string }>;
}) {
  const resolved = await searchParams;
  const page = Math.max(1, Number(resolved.page ?? "1") || 1);
  const search = resolved.search?.trim() || undefined;

  const result = await getCustomers({ page, pageSize: PAGE_SIZE, search });

  return (
    <div className="mx-auto max-w-5xl px-6 py-10">
      <div className="mb-6 flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold">Customers</h1>
          <p className="text-sm text-zinc-600 dark:text-zinc-400">{result.totalCount} total</p>
        </div>
        <Link
          href="/customers/new"
          className="rounded-md bg-foreground px-4 py-2 text-sm font-medium text-background transition-colors hover:bg-[#383838] dark:hover:bg-[#ccc]"
        >
          + New customer
        </Link>
      </div>

      <form className="mb-6 flex flex-wrap gap-2">
        <input
          type="search"
          name="search"
          defaultValue={search}
          placeholder="Search by name, email, phone, or country…"
          className="w-full max-w-sm rounded-md border border-black/15 bg-background px-3 py-2 text-sm outline-none focus:border-foreground dark:border-white/20"
        />
        <button
          type="submit"
          className="rounded-md border border-black/15 px-4 py-2 text-sm font-medium transition-colors hover:bg-black/[.04] dark:border-white/20 dark:hover:bg-white/[.06]"
        >
          Search
        </button>
        {search && (
          <Link
            href="/customers"
            className="rounded-md px-4 py-2 text-sm font-medium text-zinc-600 hover:underline dark:text-zinc-400"
          >
            Clear
          </Link>
        )}
      </form>

      {result.items.length === 0 ? (
        <p className="rounded-md border border-dashed border-black/15 px-4 py-10 text-center text-sm text-zinc-600 dark:border-white/20 dark:text-zinc-400">
          {search ? `No customers match "${search}".` : "No customers yet."}
        </p>
      ) : (
        <div className="overflow-x-auto rounded-md border border-black/10 dark:border-white/10">
          <table className="w-full text-left text-sm">
            <thead className="bg-black/[.03] dark:bg-white/[.06]">
              <tr>
                <Th>Name</Th>
                <Th>Email</Th>
                <Th>Phone</Th>
                <Th>Country</Th>
                <Th>Gender</Th>
                <Th className="text-right">Actions</Th>
              </tr>
            </thead>
            <tbody>
              {result.items.map((customer) => (
                <CustomerRow key={customer.id} customer={customer} />
              ))}
            </tbody>
          </table>
        </div>
      )}

      <div className="mt-6 flex items-center justify-between text-sm">
        <p className="text-zinc-600 dark:text-zinc-400">
          Page {result.pageNumber} of {Math.max(result.totalPages, 1)}
        </p>
        <div className="flex gap-2">
          <PageLink disabled={!result.hasPrevious} href={buildHref({ page: page - 1, search })}>
            ← Previous
          </PageLink>
          <PageLink disabled={!result.hasNext} href={buildHref({ page: page + 1, search })}>
            Next →
          </PageLink>
        </div>
      </div>
    </div>
  );
}

function Th({ children, className }: { children: ReactNode; className?: string }) {
  return (
    <th className={`px-4 py-3 font-medium text-zinc-700 dark:text-zinc-300 ${className ?? ""}`}>
      {children}
    </th>
  );
}

function CustomerRow({ customer }: { customer: Customer }) {
  const fullName = [customer.firstName, customer.middleName].filter(Boolean).join(" ");
  return (
    <tr className="border-t border-black/10 dark:border-white/10">
      <td className="px-4 py-3">{fullName}</td>
      <td className="px-4 py-3">{customer.email}</td>
      <td className="px-4 py-3">{customer.phone}</td>
      <td className="px-4 py-3">{customer.country}</td>
      <td className="px-4 py-3">{customer.gender}</td>
      <td className="px-4 py-3">
        <div className="flex justify-end gap-4">
          <Link
            href={`/customers/${customer.id}/edit`}
            className="font-medium text-blue-600 hover:underline dark:text-blue-400"
          >
            Edit
          </Link>
          <DeleteCustomerButton id={customer.id} name={fullName || customer.email} />
        </div>
      </td>
    </tr>
  );
}

function PageLink({
  href,
  disabled,
  children,
}: {
  href: string;
  disabled: boolean;
  children: ReactNode;
}) {
  if (disabled) {
    return (
      <span className="cursor-not-allowed rounded-md border border-black/10 px-3 py-1.5 text-zinc-400 dark:border-white/10 dark:text-zinc-600">
        {children}
      </span>
    );
  }
  return (
    <Link
      href={href}
      className="rounded-md border border-black/15 px-3 py-1.5 transition-colors hover:bg-black/[.04] dark:border-white/20 dark:hover:bg-white/[.06]"
    >
      {children}
    </Link>
  );
}
