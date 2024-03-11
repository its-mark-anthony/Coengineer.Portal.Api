do $$
begin
  -- Project Contacts
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'project_contacts')) then
    create table public.project_contacts
    (
      id uuid not null,
      project_id uuid not null,
      name text not null,
      title text not null,
      email text not null,
      phone_number_1 text,
      phone_number_2 text,
      category int not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_project_contacts primary key (id),
      constraint fk_project_contacts_project_id foreign key (project_id)
        references public.projects (id) match simple
        on update no action
        on delete cascade

    )
    tablespace pg_default;

    create unique index idx_project_contacts_project_id
      on public.project_contacts using btree
      (id asc nulls last, project_id asc nulls last)
      tablespace pg_default;

  end if;

  -- Update Project columns
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) then
    alter table public.projects add column if not exists abn text;
    alter table public.projects add column if not exists trading_as text;
    alter table public.projects add column if not exists principal_engineer_id uuid;
    alter table public.projects add column if not exists ts_approval_path_id uuid;
  end if;
 end;
$$