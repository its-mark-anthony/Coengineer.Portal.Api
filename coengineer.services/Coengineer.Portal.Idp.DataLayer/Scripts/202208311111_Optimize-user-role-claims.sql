do $$
declare
  target_claim text := 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
begin
  -- Update user role claims data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_user_claims')) then

    -- Insert new record based on provided role
    insert into asp_net_user_claims(user_id, claim_type, claim_value)
    select user_id, claim_type, unnest(regexp_split_to_array(claim_value, '\s*,\s*'))
    from asp_net_user_claims
    where claim_type = target_claim and claim_value like '%,%';

    -- Delete the comma separated roles
    delete from asp_net_user_claims
    where claim_type = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
    and claim_value like '%,%';
  end if;
end
$$