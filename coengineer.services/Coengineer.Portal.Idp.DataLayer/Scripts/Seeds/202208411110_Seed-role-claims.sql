do $$
begin
  -- Seed asp_net_role_claims data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_role_claims')) then
    insert into asp_net_role_claims (role_id, claim_type, claim_value)
      select id, 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role', name from asp_net_roles;
  end if;
end
$$