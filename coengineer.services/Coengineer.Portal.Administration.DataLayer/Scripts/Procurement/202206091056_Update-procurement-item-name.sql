do $$
begin
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurement_items')) then
   ALTER TABLE public.procurement_items
      RENAME TO procurement_line_items;
  end if;
end
$$