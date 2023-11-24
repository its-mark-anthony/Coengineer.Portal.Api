do $$
begin

  -- Add lable field/column on Invoice line items
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoice_line_items')) then
    alter table public.invoice_line_items add column if not exists label text;
  end if;

end;
$$;