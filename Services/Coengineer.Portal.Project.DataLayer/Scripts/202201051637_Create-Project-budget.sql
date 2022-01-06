do $$
begin
  -- PROJECT DURATION MONTHS
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'duration_months'))
    then
    create table public.duration_months
    (
      id uuid not null,
      month text not null,
      project_id uuid not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,

      constraint pk_duration_months primary key (id),
      constraint fk_projects foreign key (project_id)
        references public.projects (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_duration_months_id
      on public.duration_months using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_duration_months_project_id
      on public.duration_months using btree
      (project_id asc nulls last)
      tablespace pg_default;

  end if;

  -- PROJECT BUDGET
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budgets')) then
    create table public.budgets
    (
      id uuid not null,
      name text not null,
      budget_type integer not null,
      budget_hours integer not null,
      budget_cost integer not null,
      cost_value integer not null,
      sell_value integer not null,
      project_id uuid not null,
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
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_budgets_id
      on public.budgets using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_budgets_project_id
      on public.budgets USING btree
      (project_id asc nulls last)
      tablespace pg_default;
  end if;

  -- PROJECT BUDGET ENTRY
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budget_entries')) then
    create table public.budget_entries
    (
  	  id uuid not null,
      name text not null,
  	  cost_code text not null,
  	  hours integer not null,
  	  cost integer not null,
  	  sell integer not null,
	    task_id uuid null,
      budget_id uuid not null,
  	  created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,

  	  constraint pk_budget_entries primary key (id),
  	  constraint fk_budgets foreign key (budget_id)
        references public.budgets (id) match simple
        on update no action
        on delete cascade,
      constraint fk_tasks foreign key (task_id)
        references public.tasks (id) match simple
        on update no action
        on delete cascade
      )
      tablespace pg_default;

      create unique index idx_budget_entries_id
        on public.budget_entries using btree
        (id asc nulls last)
        tablespace pg_default;

      create index idx_budget_entries_budget_id
        on public.budget_entries using btree
        (budget_id asc nulls last)
        tablespace pg_default;
  end if;

  -- PROJECT BUDGET FORECAST
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budget_entry_forecasts')) then
    create table public.budget_entry_forecasts
    (
      id uuid not null,
      month text not null,
      forecast_value integer not null,
      actual_value integer not null,
      budget_entry_id uuid not null,
      duration_month_id uuid not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,

      constraint pk_budget_entry_forecasts primary key (id),
      constraint fk_budget_entries foreign key (budget_entry_id)
        references public.budget_entries (id) match simple
		    on update no action
        on delete cascade,
	    constraint fk_duration_months foreign key (duration_month_id)
        references public.duration_months (id) match simple
		    on update no action
        on delete no action
  	)
    tablespace pg_default;

    create unique index idx_budget_entry_forecasts_id
      on public.budget_entry_forecasts using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_budget_entry_forecasts_budget_entry_id
      on public.budget_entry_forecasts USING btree
      (budget_entry_id asc nulls last)
      tablespace pg_default;
  end if;
 end;
$$