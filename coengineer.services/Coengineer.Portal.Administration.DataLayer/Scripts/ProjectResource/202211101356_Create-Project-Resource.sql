do $$
begin
   set time zone 'UTC'; -- needed to apply when you are checking dates

  -- Project Resources
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'project_resources')) then
    create table public.project_resources
    (
      id uuid not null,
      project_id uuid not null,
      project_task_id uuid not null,
      user_id uuid not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_project_resources primary key (id),
      constraint fk_project_project_resources foreign key (project_id)
        references public.projects (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_project_resources_id
      on public.project_resources using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_project_resources_project_id
      on public.project_resources USING btree
      (project_id asc nulls last)
      tablespace pg_default;

    -- Apply existing timesheet data of users accordingly to their task assigned
    if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timesheets')) then
      insert into public.project_resources
      select
        gen_random_uuid() as "id",
        p.id as "project_id",
        coalesce(pt_parent_2nd.parent_task_id, pt_parent.parent_task_id, pt.parent_task_id, pt.id) as "project_task_id",
        t.user_id as "user_id",
        now()::timestamp as "created_on",
        null as "creator_id",
        'initial migration' as "created_by"
      from public.timesheets as t
      inner join public.timesheet_dailies as td on t.id = td.timesheet_id
      inner join public.timesheet_entries as te on td.id = te.timesheet_daily_id
      inner join public.project_tasks as pt on pt.id = te.task_id
      left join public.project_tasks as pt_parent on pt.parent_task_id = pt_parent.id
      left join public.project_tasks as pt_parent_2nd on pt_parent.parent_task_id = pt_parent_2nd.id
      inner join public.projects as p on p.id = pt.project_id
      group by t.user_id, p.id, coalesce(pt_parent_2nd.parent_task_id, pt_parent.parent_task_id, pt.parent_task_id, pt.id);
    end if;

  end if;
 end;
$$