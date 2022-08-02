do $$
begin

  -- Entity Module Approval Paths
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'entity_module_approval_paths')) then
    -- Add new column module_code
    alter table public.entity_module_approval_paths
      add column if not exists module_code integer;

    -- Assign value based on module code
    update public.entity_module_approval_paths
    set module_code = modules.code
    from public.modules
    where modules.id = entity_module_approval_paths.module_id;

    -- Set column module_entity_type as not null
    alter table public.entity_module_approval_paths
      alter column module_code set not null;

    -- Remove module_id column
    alter table public.entity_module_approval_paths
      drop constraint if exists fk_entity_module_approval_paths_modules;
    alter table public.entity_module_approval_paths
      drop column if exists module_id;
  end if;

  -- User Module Approval Paths
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'user_module_approval_paths')) then
    -- Add new column module_entity_type
    alter table public.user_module_approval_paths
      add column if not exists module_code integer;

    -- Assign value based on module code
    update public.user_module_approval_paths
    set module_code = modules.code
    from public.modules
    where modules.id = user_module_approval_paths.module_id;

    -- Set column module_entity_type as not null
    alter table public.user_module_approval_paths
      alter column module_code set not null;

    -- Remove module_id column
    alter table public.user_module_approval_paths
      drop constraint if exists fk_user_module_approval_paths_modules_module_id;
    alter table public.user_module_approval_paths
      drop column if exists module_id;
  end if;

   -- Delete module_templates
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'modules')) then
    drop table public.modules;
  end if;

end;
$$