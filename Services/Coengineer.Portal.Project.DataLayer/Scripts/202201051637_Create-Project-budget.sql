do $$
begin
  -- PROJECT DURATION MONTHS
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'project_duration_month'))
    then
    create table public.project_duration_month
    (
      id uuid not null,
      project_id uuid not null,
      month text not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_project_duration primary key (id),
      constraint fk_project_duration foreign key (project_id)
        references public.projects (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;
	  
    create unique index idx_project_duration_id
      on public.project_duration_month using btree
      (id asc nulls last)
      tablespace pg_default;
    
    create index idx_project_duration_project_id
      on public.project_duration_month USING btree
      (project_id asc nulls last)
      tablespace pg_default;

  end if;
  
  -- PROJECT BUDGET
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'project_budgets'))
    then
    create table public.project_budgets
    (
      id uuid not null,
      budget_type integer not null,
      project_id uuid not null,
      name text not null,
      budget_hours integer not null,
	  budget_cost integer not null,
      cost_value integer not null,
      sell_value integer not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_project_budgets primary key (id),
      constraint fk_project_budgets foreign key (project_id)
        references public.projects (id) match simple
    	on update no action
        on delete cascade
    )
    tablespace pg_default;
      
    create unique index idx_project_budget_id
      on public.project_budgets using btree
      (id asc nulls last)
      tablespace pg_default;
    
    create index idx_project_budget_project_id
      on public.project_budgets USING btree
      (project_id asc nulls last)
      tablespace pg_default;
    end if;
	
  -- PROJECT BUDGET ENTRY
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budget_entries'))
    then
	create table public.budget_entries
    (
  	  id uuid not null,
  	  project_budget_id uuid not null,
	  task_id uuid null,
      name text not null,
  	  cost_code text not null,
  	  hours integer not null,
  	  cost integer not null,
  	  sell integer not null,
  	  created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
  	  constraint pk_budget_entry primary key (id),
  	  constraint fk_budget_entry_project foreign key (project_budget_id)
        references public.project_budgets (id) match simple
        on update no action
        on delete cascade,
      constraint fk_budget_entry_task foreign key (task_id)
        references public.tasks (id) match simple
        on update no action
        on delete cascade
      )
      tablespace pg_default;
    
      create unique index idx_budget_entry_id
        on public.budget_entries using btree
        (id asc nulls last)
        tablespace pg_default;
      
      create index idx_project_budget_entry_id
        on public.budget_entries using btree
        (project_budget_id asc nulls last)
        tablespace pg_default;
  end if;
  
  -- PROJECT BUDGET FORECAST
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budget_entry_forecast'))
    then
	create table public.budget_entry_forecast
    (
      id uuid not null,
      budget_entry_id uuid not null,
      project_duration_month_id uuid not null,
      month text not null,
      forecast_value integer not null,
      actual_value integer not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_budget_forecast_period primary key (id),
      constraint fk_budget_forecast_period foreign key (budget_entry_id)
        references public.budget_entries (id) match simple
		on update no action
        on delete cascade,
	  constraint fk_budget_forecast_duration foreign key (project_duration_month_id)
        references public.project_duration_month (id) match simple
		on update no action
        on delete cascade
  	)
    tablespace pg_default;
      
    create unique index idx_budget_entry_forecast_id
      on public.budget_entry_forecast using btree
      (id asc nulls last)
      tablespace pg_default;
    
    create index idx_budget_entry_forecast_budget_id
      on public.budget_entry_forecast USING btree
      (budget_entry_id asc nulls last)
      tablespace pg_default;
  end if;
 end;
$$