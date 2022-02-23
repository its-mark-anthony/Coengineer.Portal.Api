do $$
declare 
  company_coengineer record;
begin

  if ((select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'users')) and
      (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'companies'))) then

    -- get company id of Coengineer
    select into company_coengineer * from companies where name = 'Coengineer';

    -- Update users with empty company id or doesn't fall into any correct company_id
    update users
    set company_id = company_coengineer.id
    where users.company_id not in (select id from companies);
  end if;
end;
$$