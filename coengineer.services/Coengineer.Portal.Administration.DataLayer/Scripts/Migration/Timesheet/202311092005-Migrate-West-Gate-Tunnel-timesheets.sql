do $$
declare
  opened_project_id uuid := '2719283d-c965-4563-bdaf-6c9e3e898534'; -- OPEN CE 23208 - TT 22085 SLBG West Gate Tunnel
  closed_project_id uuid := 'e775d5cf-ec2a-43a6-bfa5-a6e734e0499b'; -- CLOSED CE 23208 - TT 22085 SLBG West Gate Tunnel
  opened_project record;
  opened_task_record record;
  closed_task_record record;
  closed_budget_record record;
  max_count int;
  task_count int;
  new_task_id uuid;
  new_budget_id uuid;
begin
  if ((select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'project_tasks')) and
      (select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'project_budgets'))) then

    -- Moved timesheet data from closed project to opened project
    -- Loop each project budget of the closed project
    for closed_budget_record in (select * from project_budgets where project_id = closed_project_id order by type, display_order) loop

      -- Get closed project project task record
      select * into closed_task_record from project_tasks where budget_id = closed_budget_record.id;

      -- check if have timesheet data
      if (select exists (select from timesheet_entries where task_id = closed_task_record.id)) then

        -- get equivalent task if exists
        select * into opened_task_record from project_tasks where name = closed_task_record.name and project_id = opened_project_id;
        select * into opened_project from projects where id = opened_project_id;

        -- Check opened project if have similar task name
        if opened_task_record.id is not null then

          -- transfer timesheet data
          update timesheet_entries
          set task_id = opened_task_record.id
          where task_id = closed_task_record.id;

        else

          new_task_id := gen_random_uuid();
          new_budget_id := gen_random_uuid();

          -- obtain max count
          select max(reverse(split_part(reverse(code),'-',1))::integer) into max_count from project_budgets where project_id = opened_project_id;

          -- obtain task count with type consideration
          select count(*) into task_count from project_budgets where project_id = opened_project_id and type = closed_budget_record.type and parent_budget_id is null;

          -- create record and assign timsheet data
          insert into project_budgets(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, project_id, parent_budget_id, created_on, created_by, allow_time_entry)
          values (new_budget_id, closed_budget_record.name, concat(opened_project.code, '-', lpad((max_count + 1)::text, 3, '0')), task_count + 1, closed_budget_record.type, closed_budget_record.value,
          closed_budget_record.forecast, closed_budget_record.cost_rate, closed_budget_record.sell_rate, opened_project_id, null, timezone('utc', now()), 'Migrated - CE20025-1337', true);

          insert into project_tasks(id, name, code, description, allow_time_entry, display_order, project_id, parent_task_id, created_on, created_by, budget_id)
          values (new_task_id, closed_task_record.name, concat(opened_project.code, '-', lpad((max_count + 1)::text, 3, '0')), closed_task_record.description, true, task_count + 1, opened_project_id, null, timezone('utc', now()), 'Migrated - CE20025-1337', new_budget_id);

          -- transfer timesheet data
          update timesheet_entries
          set task_id = new_task_id
          where task_id = closed_task_record.id;

        end if;
      end if;
    end loop;
  end if;
end;
$$