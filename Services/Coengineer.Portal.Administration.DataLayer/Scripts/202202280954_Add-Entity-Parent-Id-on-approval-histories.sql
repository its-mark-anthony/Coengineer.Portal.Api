do $$
begin
  -- add entity parent id on Approval Histories to tell which it is under entity it is.
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'approval_histories')) then
    alter table public.approval_histories
      add column entity_parent_id uuid NULL;
  end if;
end
$$