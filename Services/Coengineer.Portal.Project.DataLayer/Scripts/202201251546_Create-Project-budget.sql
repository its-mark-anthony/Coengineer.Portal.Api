do $$
begin
  -- Delete old budgets, budget_entries, budget_entry_forecasts
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budget_entries')) then
    drop table public.budget_entry_forecasts;
    drop table public.budget_entries;
    drop table public.budgets;
    drop table public.duration_months;
  end if;

  -- Create budgets
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budgets')) then
    create table public.budgets
    (
      id uuid not null,
      name text not null,
      code text not null,
      time_entry_enabled integer not null,
      display_order integer not null,
      type integer not null,
      value numeric not null default 0,
      value_unit integer not null,
      actual numeric not null default 0,
      forecast numeric not null default 0,
      cost_rate numeric not null default 0,
      cost_rate_unit integer not null,
      sell_rate numeric not null default 0,
      sell_rate_unit integer not null,
      project_id uuid not null,
      task_id uuid null,
      parent_budget_id uuid null,

      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,

      constraint pk_budgets primary key (id),
      constraint fk_projects foreign key (project_id)
        references public.projects (id) match simple
        on update no action
        on delete no action,
      constraint fk_tasks foreign key (task_id)
        references public.tasks (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_budgets_id
      on public.budgets using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_budgets_project_id
      on public.budgets using btree
      (project_id asc nulls last)
      tablespace pg_default;
  end if;
 end;
$$