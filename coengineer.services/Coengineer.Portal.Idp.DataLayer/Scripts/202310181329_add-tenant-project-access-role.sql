do $$
declare
  role_record text = 'TenantProjectAccess';
  role_id uuid;
  role_claim text = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
begin

  role_id := gen_random_uuid();

  -- Add role TenantProjectAccess
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_roles')) then
    insert into asp_net_roles (id, name, normalized_name, concurrency_stamp)
    values (role_id, role_record, upper(role_record), gen_random_uuid());
  end if;

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_role_claims')) then
    insert into asp_net_role_claims (role_id, claim_type, claim_value)
    values (role_id, role_claim, role_record);
  end if;
end
$$