do $$
begin

  -- Add Invoice To field/column on Invoices
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoices')) then
    alter table public.invoices drop column if exists invoice_to_id;
    alter table public.invoices add column if not exists invoice_to text;
  end if;

  -- Add Invoice To field/column on Invoice Line Item
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoice_line_items')) then
   alter table public.invoice_line_items add column if not exists item text;
   alter table public.invoice_line_items alter column item_id drop not null;
  end if;

end;
$$