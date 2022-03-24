do $$
begin
  -- Update project_budgets column
  if ((select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'project_budgets'))) then
    alter table public.project_budgets
      drop column value_unit;

    alter table public.project_budgets
      drop column cost_rate_unit;

    alter table public.project_budgets
      drop column sell_rate_unit;
  end if;

  -- Update project_tasks column
  if ((select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'project_tasks'))) then
    alter table public.project_tasks
      drop column start_date;

    alter table public.project_tasks
      drop column end_date;

    alter table public.project_tasks
      drop column estimated_hours;

    alter table public.project_tasks
      drop column actual_hours;

    alter table public.project_tasks
      drop column cost;

    alter table public.project_tasks
      drop column level;
  end if;
end
$$