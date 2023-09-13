do $$
begin

  -- Add vendor_id field/column on Invoices
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoices')) then
    alter table public.invoices add column if not exists vendor_id uuid;
  end if;

end;
$$;