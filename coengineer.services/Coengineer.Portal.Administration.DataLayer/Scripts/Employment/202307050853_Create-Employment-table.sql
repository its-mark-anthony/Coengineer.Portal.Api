do $$
begin

  -- Employments table
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'employments')) then
    create table public.employments
    (
      id uuid not null,
      user_id uuid not null,
      type int not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_employments primary key (id),
      constraint fk_employments_users foreign key (user_id)
        references public.users (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_employments_id
      on public.employments using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_employments_user_id
      on public.employments USING btree
      (user_id asc nulls last)
      tablespace pg_default;

    -- Seed
    insert into public.employments
    select gen_random_uuid(), users.id, 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL from public.users;

  end if;
end
$$
