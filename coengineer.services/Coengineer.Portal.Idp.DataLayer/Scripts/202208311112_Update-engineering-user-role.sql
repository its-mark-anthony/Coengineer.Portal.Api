do $$
declare
  target_emails text[] := array['ateeq.anwar@coengineer.com.au', 'george.mansour@coengineer.com.au', 'nina.nogot@coengineer.com.au', 'jam.payumo@coengineer.com.au'];
  target_role text := 'EngineeringManager';
  target_claim text := 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
begin
  -- Insert user role claims data for engineering db
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_user_claims')) then

    insert into asp_net_user_claims(user_id, claim_type, claim_value)
    select id, target_claim, target_role
    from asp_net_users
    where email = any(target_emails);
  end if;
end
$$