do $$
declare
  role_text text;
  role_list text[];
  role_record text;
begin
  -- Seed asp_net_roles data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_roles')) then

    role_text = 'EngineeringManager,EngineeringUser';
    role_list = string_to_array(role_text, ',', '');

    foreach role_record in array role_list loop
      insert into asp_net_roles (id, name, normalized_name, concurrency_stamp)
      values(gen_random_uuid(), role_record, upper(role_record), gen_random_uuid());
    end loop;
  end if;
end
$$