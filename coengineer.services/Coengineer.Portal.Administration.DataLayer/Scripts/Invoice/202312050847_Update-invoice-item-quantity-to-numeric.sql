do $$
begin

  -- Alter type of quantity to numeric on Invoice line items
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoice_line_items')) then
    alter table if exists invoice_line_items alter column quantity type numeric;
  end if;


end
$$