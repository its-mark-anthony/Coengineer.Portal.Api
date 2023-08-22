do $$
declare 
  company_coengineer record;
begin

  if ((select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) and
      (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'companies'))) then

    -- get company id of Coengineer
    select into company_coengineer * from companies where name = 'Coengineer';

    -- Update projects with coengineer company id
    update projects
    set company_id = company_coengineer.id;
  end if;
end;
$$