do $$
begin
  -- set the order date and delivery_date columns to date only type for procurements
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then

    -- order_date
    alter table public.procurements alter column order_date type date using date(order_date);
    -- delivery_date
    alter table public.procurements alter column delivery_date type date using date(delivery_date);

  end if;
end
$$