do $$
begin

  -- Merge user module approval path to entity module approval path and remove table "user_module_approval_paths"
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'user_module_approval_paths')) then

    -- Move data from "user_module_approval_paths" to "entity_module_approval_paths". EntityType of "User" is 5
    insert into public.entity_module_approval_paths
    (id, approval_path_id, entity_id, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by, target_entity_type)
    select id, approval_path_id, user_id, 5, created_on, creator_id, created_by, updated_on, updater_id, updated_by, target_entity_type
    from public.user_module_approval_paths;

    -- Remove table "user_module_approval_paths"
    drop table public.user_module_approval_paths;

    -- Update old data for the latest logic of entity reference Id
    -- update approval histories timesheet and timeoff without entity_reference_id
    update public.approval_histories
    set
        entity_reference_id = user_id
    where entity_reference_id is null;

  end if;
end;
$$