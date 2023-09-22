do $$
declare
  auth_id uuid := 'c2495780-230c-422c-8d87-16c102b7e636';
  portal_id uuid := 'b8649039-f851-4715-8fcf-48669c12e8fa';
  engineering_id uuid := '9a059691-dc2a-4029-b145-6fdd35fe4d6f';
begin
  -- Create applications data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'applications')) then

    insert into applications (id, name, normalized_name, code)
    values (auth_id, 'Auth Application', 'AUTHAPP', 1),
      (portal_id, 'Portal Application', 'PORTALAPP', 2),
      (engineering_id, 'Engineering Application', 'ENGGAPP', 4)
    on conflict (id) do update
    set name = excluded.name,
      normalized_name = excluded.normalized_name,
      code = excluded.code;

  end if;

  -- Create application_environments data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'application_environments')) then

    insert into application_environments (id, application_id, environment, absolute_url)
    values('37bf2c62-e4d4-4369-82c1-a154c12acc60', auth_id, 'Development', 'https://dev-auth.coengineer.com.au'),
      ('b4b8e785-c63e-4a22-8b85-ba9b58ff0e19', auth_id, 'Staging', 'https://staging-auth.coengineer.com.au'),
      ('4eb302b1-d985-4837-ad9d-2d9071d9a1b2', auth_id, 'Production', 'https://auth.coengineer.com.au'),
      ('0f0343ea-8482-46f9-a121-9bde8401fce1', portal_id, 'Development', 'https://dev-portal.coengineer.com.au'),
      ('64742c9c-6cf1-43b2-9016-b4488d5407ff', portal_id, 'Staging', 'https://staging-portal.coengineer.com.au'),
      ('2573b5df-3d5a-4276-85d6-7cdd21a433dd', portal_id, 'Production', 'https://portal.coengineer.com.au'),
      ('be02d6f3-d318-41c7-838e-c00c5b39a1fe', engineering_id, 'Development', 'https://dev-payroll.coengineer.com.au'),
      ('643264e3-303d-48ed-bad1-65489dc63332', engineering_id, 'Staging', 'https://staging-payroll.coengineer.com.au'),
      ('34a5a29c-e0f1-497a-9f65-36f858a57f44', engineering_id, 'Production', 'https://payroll.coengineer.com.au')
    on conflict (id) do update
    set application_id = excluded.application_id,
      environment = excluded.environment,
      absolute_url = excluded.absolute_url;

  end if;
end
$$