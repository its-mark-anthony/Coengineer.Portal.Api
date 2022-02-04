do $$
begin

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurement_items')) then

    -- Change account allocation to integer (change existing values to 0)
    if (select exists (select from information_schema.columns where table_schema = 'public' and table_name = 'procurement_items' and column_name = 'account_allocation')) then
      update public.procurement_items set account_allocation = 0;
      alter table public.procurement_items alter column account_allocation type integer using (account_allocation::integer);
      alter table public.procurement_items alter column account_allocation set not null;
    end if;

  end if;
 end;
$$