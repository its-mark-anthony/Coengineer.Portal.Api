do $$
declare
    user_claim_record record;
    role_record record;
begin
    -- Update user roles based on claims
    for user_claim_record in (select users.id, users.user_name, user_claims.claim_value from public.asp_net_user_claims as user_claims
        inner join public.asp_net_users as users on user_claims.user_id = users.id
        where user_claims.claim_type = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role'
        order by users.id)
    loop 
        if (select exists(select from public.asp_net_roles where name = user_claim_record.claim_value)) then
            select into role_record * from public.asp_net_roles where name = user_claim_record.claim_value;
            
            if (select not exists (select * from public.asp_net_user_roles as user_roles where user_claim_record.id = user_roles.user_id and role_record.id = user_roles.role_id)) then
                insert into public.asp_net_user_roles (user_id, role_id) values (user_claim_record.id, role_record.id);
            end if;
        end if;
    end loop;

    -- remove user role claims
    delete from public.asp_net_user_claims where claim_type = 'http://schemas.microsoft.com/ws/2008/06/identity/claims/role';
end;
$$;