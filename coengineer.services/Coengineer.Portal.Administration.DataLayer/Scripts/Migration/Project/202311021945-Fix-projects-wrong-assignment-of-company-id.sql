do $$
begin
  if (select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) then

    -- Update all wrong projects with wrong company_id to Coengineer
    update projects
    set company_id = 'a2c28593-a16a-49b1-8f0a-4c6965ef717b'
    where company_id in (
    '02c340bb-2498-4714-a065-9a0a381aaeb0', -- Coengineer id from portal companies table
    'e6913fd1-2e6b-42d8-a601-3561fac9b3d5'); -- Lend Lease id from portal companies table

  end if;

end;
$$