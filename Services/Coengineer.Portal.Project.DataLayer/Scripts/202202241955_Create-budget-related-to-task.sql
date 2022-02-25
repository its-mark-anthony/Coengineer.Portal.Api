-- Add Project Id for those tasks without it
do
$$
  declare curTaskLevel cursor for select distinct(level) from tasks;
  declare tempLevel numeric;
begin

  open curTaskLevel;

  loop
  fetch curTaskLevel into tempLevel;
  exit when not found;

    update
      tasks as childTask
    set
      project_id = parentTask.project_id
    from tasks as parentTask
    where
      childTask.parent_task_id = parentTask.id AND childTask.project_id is null AND childTask.level = tempLevel;

  end loop;
  close curTaskLevel;
end
$$;

-- Create related Budget on each task
do $$
declare
  task record;
  project record;
  generated_code text := '';
  total_count int := 0;
begin
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'budgets')) and
      (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'tasks'))) then

for task in (select id, name, code, project_id, allow_time_entry from public.tasks where id not in (select task_id from budgets) order by project_id, level, display_order) loop
  generated_code :=  '';
  project := null;
  
  select * into project from projects where id = task.project_id;
  if (coalesce(TRIM(project.code), '') = '') then
  	generated_code := trim(split_part(project.name::text, '-', 1));
  else 
    generated_code := project.code;
  end if;
  
  total_count := count(*)::text from budgets where project_id = task.project_id;
  total_count := total_count + 1;
  
  generated_code := generated_code || '-' || lpad(total_count::text, 3, '0');

  insert into budgets(id, name, code, display_order, type, value, value_unit, forecast, cost_rate, cost_rate_unit, sell_rate, sell_rate_unit, project_id, task_id,
				   parent_budget_id, created_on, allow_time_entry)
  select gen_random_uuid(), task.name, generated_code, total_count, 1, 0, 0, 0, 0, 0, 0, 0, task.project_id, task.id, null, timezone('utc', now()), task.allow_time_entry;

end loop;
end if;
end;
$$