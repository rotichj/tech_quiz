import { notFound } from "next/navigation";
import CustomerForm from "@/components/CustomerForm";
import DeleteCustomerButton from "@/components/DeleteCustomerButton";
import { getCustomerById } from "@/lib/api";
import { updateCustomerAction } from "@/lib/actions";

export default async function EditCustomerPage({
  params,
}: {
  params: Promise<{ id: string }>;
}) {
  const { id: idParam } = await params;
  const id = Number(idParam);

  if (!Number.isInteger(id)) {
    notFound();
  }

  const customer = await getCustomerById(id);
  if (!customer) {
    notFound();
  }

  const action = updateCustomerAction.bind(null, id);
  const fullName = `${customer.firstName}${customer.middleName ? ` ${customer.middleName}` : ""}`;

  return (
    <div className="mx-auto max-w-2xl px-6 py-10">
      <h1 className="mb-6 text-2xl font-semibold">Edit {fullName}</h1>
      <CustomerForm mode="edit" action={action} customer={customer} />

      <div className="mt-10 rounded-md border border-red-200 p-5 dark:border-red-900">
        <h2 className="mb-1 text-sm font-semibold text-red-800 dark:text-red-300">Danger zone</h2>
        <p className="mb-4 text-sm text-zinc-600 dark:text-zinc-400">
          Deleting removes this customer from all lists and searches. This can only be undone
          directly in the database.
        </p>
        <DeleteCustomerButton
          id={customer.id}
          name={fullName}
          redirectTo="/customers"
          className="rounded-md border border-red-300 px-4 py-2 text-sm font-medium text-red-700 transition-colors hover:bg-red-50 disabled:cursor-not-allowed disabled:opacity-60 dark:border-red-900 dark:text-red-400 dark:hover:bg-red-950"
        />
      </div>
    </div>
  );
}
