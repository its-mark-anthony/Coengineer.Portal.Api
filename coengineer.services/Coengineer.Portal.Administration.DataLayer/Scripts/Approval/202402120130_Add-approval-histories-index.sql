do $$
begin
    -- create index for approval histories table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'approval_histories')) then

    create index if not exists ix_approval_histories_entity_id
    on public.approval_histories using btree
    (entity_id asc nulls last)
    tablespace pg_default;

  end if;
end
$$