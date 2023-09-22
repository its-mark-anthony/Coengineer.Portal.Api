do $$
begin
  -- update the applications code data type
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'applications')) then
    alter table public.applications
      drop column code;

    alter table public.applications
      add column code int;
  end if;

  -- update the tenants is_active data type
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'tenants')) then
    alter table public.tenants
      add column is_active boolean null;
  end if;
end
$$