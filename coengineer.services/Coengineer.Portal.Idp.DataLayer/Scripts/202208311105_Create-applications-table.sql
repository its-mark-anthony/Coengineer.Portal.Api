do $$
begin
  -- Create applications table
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'applications')) then
    create table public.applications
    (
        id uuid not null,
        name text not null,
        normalized_name text not null,
        code text not null,

        constraint unique_code unique(code),
        constraint pk_applications primary key (id)
    )
    tablespace pg_default;

    create unique index idx_applications_normalized_name
      on public.applications using btree
      (normalized_name asc nulls last)
      tablespace pg_default;
  end if;

  -- Create application_environments table
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'application_environments')) then
    create table public.application_environments
    (
        id uuid not null,
        application_id uuid not null,
        environment text not null,
        absolute_url text not null,

        constraint pk_application_environments primary key (id),
        constraint fk_applications foreign key (application_id)
            references public.applications (id) match simple
            on update no action
            on delete cascade
    )
    tablespace pg_default;

    create unique index idx_application_environments_id
      on public.application_environments using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;
end
$$