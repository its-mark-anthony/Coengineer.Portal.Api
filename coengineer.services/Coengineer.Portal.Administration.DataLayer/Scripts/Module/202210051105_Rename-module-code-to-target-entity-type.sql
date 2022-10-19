do $$
begin

  -- Rename module code to entity target type
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'approval_histories')) then
    if (select exists(select from information_schema.columns where table_schema = 'public' and table_name = 'approval_histories' and column_name = 'module_code')) then
      alter table public.approval_histories rename column module_code to target_entity_type;
    end if;
  end if;

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'user_module_approval_paths')) then
    if (select exists(select from information_schema.columns where table_schema = 'public' and table_name = 'user_module_approval_paths' and column_name = 'module_code')) then
      alter table public.user_module_approval_paths rename column module_code to target_entity_type;
    end if;
  end if;

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'entity_module_approval_paths')) then
    if (select exists(select from information_schema.columns where table_schema = 'public' and table_name = 'entity_module_approval_paths' and column_name = 'module_code')) then
      alter table public.entity_module_approval_paths rename column module_code to target_entity_type;
    end if;
  end if;
end;
$$