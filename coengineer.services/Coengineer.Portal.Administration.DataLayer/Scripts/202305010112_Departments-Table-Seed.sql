do $$
begin
  if (not exists(select from public.departments)) then
    insert into public.departments(id, name, description, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
    values (gen_random_uuid(), N'Human Resource', N'Human Resource', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);

    insert into public.departments(id, name, description, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
    values (gen_random_uuid(), N'Admin', N'Admin', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);

    insert into public.departments(id, name, description, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
    values (gen_random_uuid(), N'Software Development', N'Software Development', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);

    insert into public.departments(id, name, description, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
    values (gen_random_uuid(), N'Engineering', N'Engineering', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  end if;

end
$$
