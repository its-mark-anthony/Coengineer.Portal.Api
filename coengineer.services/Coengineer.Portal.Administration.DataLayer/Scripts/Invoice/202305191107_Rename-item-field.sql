do $$
begin

  -- Rename Item Field
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoice_line_items')) then
    alter table public.invoice_line_items
        rename column item to other_item;
  end if;
end;
$$