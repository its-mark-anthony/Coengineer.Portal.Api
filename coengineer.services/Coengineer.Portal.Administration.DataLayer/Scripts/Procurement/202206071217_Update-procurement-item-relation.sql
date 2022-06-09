do $$
begin
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurement_items')) then
    alter table public.procurement_items
        rename column budget_id to item_id;

    alter table public.procurement_items
        add column item_type integer;

    -- Set existing data to Project Budget Type
    update public.procurement_items
    set item_type = 1;

  end if;
end;
$$