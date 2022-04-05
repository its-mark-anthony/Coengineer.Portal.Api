do $$
begin
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then
    if (select exists(select from information_schema.columns where table_schema = 'public' and table_name = 'procurements' and column_name='vendor_id')) then
        alter table public.procurements 
            drop column vendor_id;
    end if;

    if (select exists(select from information_schema.columns where table_schema = 'public' and table_name = 'procurements' and column_name='delivery_id')) then
        alter table public.procurements
            drop column delivery_id;
    end if;
    
  end if;
end
$$
