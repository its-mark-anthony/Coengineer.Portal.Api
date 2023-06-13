do $$
declare
  portal_id uuid := 'b8649039-f851-4715-8fcf-48669c12e8fa';
  engineering_id uuid := '9a059691-dc2a-4029-b145-6fdd35fe4d6f';
begin
  -- Create applications data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'applications')) then
    insert into applications (id, name, normalized_name, code)
    values(portal_id, 'Portal Application', 'PORTALAPP', 'PORTAL');

    insert into applications (id, name, normalized_name, code)
    values(engineering_id, 'Engineering Application', 'ENGRAPP', 'ENGR');
  end if;

  -- Create application_environments data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'application_environments')) then
    insert into application_environments (id, application_id, environment, absolute_url)
    values(gen_random_uuid(), portal_id, 'Development', 'https://dev-portal.coengineer.com.au'),
      (gen_random_uuid(), portal_id, 'Staging', 'https://staging-portal.coengineer.com.au'),
      (gen_random_uuid(), portal_id, 'Production', 'https://portal.coengineer.com.au');

    insert into application_environments (id, application_id, environment, absolute_url)
    values(gen_random_uuid(), engineering_id, 'Development', 'https://dev-engineering.coengineer.com.au'),
      (gen_random_uuid(), engineering_id, 'Staging', 'https://staging-engineering.coengineer.com.au'),
      (gen_random_uuid(), engineering_id, 'Production', 'https://engineering.coengineer.com.au');
  end if;
end
$$