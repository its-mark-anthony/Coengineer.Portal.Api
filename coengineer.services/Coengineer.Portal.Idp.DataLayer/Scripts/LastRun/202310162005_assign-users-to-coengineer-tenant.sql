do $$
begin
  -- assign user to tenant and company by default
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_users')) then
    -- update users to coengineer tenant
    update public.asp_net_users
    set tenant_id = 'da77a745-2dcf-418b-add5-c375717e51ce';

    -- delete other tenant ids
    delete from public.tenants
    where id in ('fc4e90ec-7039-4db9-99bd-1a1fff061dfc', 'ecbad717-f346-4cdf-85f3-60f5474dbdbd');

  end if;
end
$$