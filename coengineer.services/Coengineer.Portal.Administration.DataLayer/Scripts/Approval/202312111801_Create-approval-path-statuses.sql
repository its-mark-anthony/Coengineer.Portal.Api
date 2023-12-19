do $$
begin
  -- Create approval_path_item statuses table
  create table if not exists public.approval_path_item_statuses (
    id uuid not null,
    approval_path_item_id uuid not null,
    sub_status text not null,
    created_on timestamp with time zone not null,
    creator_id uuid,
    created_by text,
    updated_on timestamp with time zone,
    updater_id uuid,
    updated_by text,
    constraint pk_approval_path_item_statuses primary key (id),
    constraint fk_approval_path_item_statuses_approval_path_items foreign key (approval_path_item_id)
        references public.approval_path_items (id) match simple
        on update no action
        on delete cascade
  );

    -- create approval_history_statuses table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'approval_histories')) then
    create table if not exists public.approval_history_statuses (
      id uuid not null,
      approval_history_id uuid not null,
      sub_status text,
      comment text,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      constraint pk_approval_history_statuses primary key (id),
      constraint fk_approval_history_statuses_approval_history_id foreign key (approval_history_id)
          references public.approval_histories (id) match simple
          on update no action
          on delete cascade
    );

    create index if not exists ix_approval_history_statuses_approval_history_id
      on public.approval_history_statuses using btree
      (approval_history_id asc nulls last)
      tablespace pg_default;
  end if;
end
$$