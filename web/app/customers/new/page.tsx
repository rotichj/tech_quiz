import CustomerForm from "@/components/CustomerForm";
import { createCustomerAction } from "@/lib/actions";

export const metadata = {
  title: "New customer",
};

export default function NewCustomerPage() {
  return (
    <div className="mx-auto max-w-2xl px-6 py-10">
      <h1 className="mb-6 text-2xl font-semibold">New customer</h1>
      <CustomerForm mode="create" action={createCustomerAction} />
    </div>
  );
}
