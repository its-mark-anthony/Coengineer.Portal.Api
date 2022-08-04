do $$
begin
  -- Rename entity parent id to entity reference id on Approval Histories to tell which it is under entity it is.
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'approval_histories')) then
    alter table public.approval_histories
        rename column entity_parent_id to entity_reference_id;
  end if;
end
$$