do $$
declare
  coengineer_id uuid := 'a2c28593-a16a-49b1-8f0a-4c6965ef717b';
  traffictech_id uuid := '284b0dad-8206-4ebc-a252-78e409a4f895';
  traffictech_llc_id uuid := '84dc5b3a-8261-45f9-b3ee-2cd322c5d488';
begin
  -- Create companies data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'companies')) then

    insert into companies (id, tenant_id, name, code, is_active)
    values (coengineer_id, 'da77a745-2dcf-418b-add5-c375717e51ce', 'Coengineer Pty Ltd', 'CE-INTERNAL', true),
      (traffictech_id, 'da77a745-2dcf-418b-add5-c375717e51ce', 'Traffic Tech Pty Ltd', 'TT-INTERNAL', true),
      (traffictech_llc_id, 'da77a745-2dcf-418b-add5-c375717e51ce', 'Traffic Tech LLC Pty Ltd', 'TTLLC-INTERNAL', true)
    on conflict (id) do update
    set name = excluded.name,
      tenant_id = excluded.tenant_id,
      code = excluded.code;

  end if;
end
$$
