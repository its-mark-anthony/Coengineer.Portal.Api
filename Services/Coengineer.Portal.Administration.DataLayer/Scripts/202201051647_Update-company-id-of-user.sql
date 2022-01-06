do $$
declare 
  company_coengineer record;
begin

  select into company_coengineer * from companies where name = 'Coengineer';

  -- Update users with empty company id to under coengineer
  update users
  set company_id = company_coengineer.id
  where users.company_id is null or users.company_id = '00000000-0000-0000-0000-000000000000';

end;
$$