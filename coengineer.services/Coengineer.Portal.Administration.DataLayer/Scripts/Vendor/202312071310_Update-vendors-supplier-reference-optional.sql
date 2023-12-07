do $$
begin

  -- Change vendors supplier_reference to optional data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'vendors')) then
    alter table public.vendors alter column supplier_reference drop not null;
  end if;

end;
$$;