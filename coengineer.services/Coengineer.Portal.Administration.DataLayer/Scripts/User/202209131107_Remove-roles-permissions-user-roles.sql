do $$
begin
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'role_permissions')) then
    drop table public.role_permissions;
  end if;
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'user_roles')) then
    drop table public.user_roles;
  end if;
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'roles')) then
    drop table public.roles;
  end if;
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'permissions')) then
    drop table public.permissions;
  end if;
end
$$