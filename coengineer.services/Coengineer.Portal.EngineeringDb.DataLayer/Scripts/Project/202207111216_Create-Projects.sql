do $$
begin
  -- Project
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) then
    create table public.projects
    (
      id uuid not null,
      name text not null,
      description text,
      deleted boolean not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_projects primary key (id)
    )
    tablespace pg_default;

    create unique index idx_pk_projects
      on public.projects using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;

  -- Update Device
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then

    alter table public.devices
        add column if not exists project_id uuid not null;

    alter table public.devices 
        add constraint fk_devices_projects foreign key (project_id) 
        references public.projects (id) match simple
        on update no action
        on delete cascade;
  end if;
end;
$$