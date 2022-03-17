do $$
declare
  task record;
  budget_id_parent uuid;
begin
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'budgets')) and
      (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'tasks'))) then

    for task in (select id, name, code, project_id, parent_task_id, allow_time_entry from public.tasks where parent_task_id is not null order by project_id, level, display_order) loop
      budget_id_parent := null;
    
      if (task.parent_task_id is not null) then
        budget_id_parent:= id from public.budgets where task_id = task.parent_task_id;
      end if;
    
      update budgets
        set parent_budget_id = budget_id_parent
      where task_id = task.id;
    
    end loop;
  end if;
end;
$$