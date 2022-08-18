do $$
begin

  -- Add Invoice To Contact Id field/column on Invoices
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoices')) then
    alter table public.invoices add column if not exists invoice_to_contact_id uuid;
  end if;
end;
$$