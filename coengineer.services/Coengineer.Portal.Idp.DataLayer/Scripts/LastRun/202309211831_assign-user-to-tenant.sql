do $$
begin
  -- assign user to tenant and company by default
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_users')) then
    -- add company id to users table
    alter table public.asp_net_users
      add column company_id uuid null;


    -- update all users as coengineer
    update public.asp_net_users
    set tenant_id = 'da77a745-2dcf-418b-add5-c375717e51ce',
      company_id = 'a2c28593-a16a-49b1-8f0a-4c6965ef717b'
    where id is not null;

    -- update traffic tech users
    update public.asp_net_users
    set tenant_id = 'ecbad717-f346-4cdf-85f3-60f5474dbdbd',
      company_id = '284b0dad-8206-4ebc-a252-78e409a4f895'
    where email like '%traffictech%';
  end if;
end
$$