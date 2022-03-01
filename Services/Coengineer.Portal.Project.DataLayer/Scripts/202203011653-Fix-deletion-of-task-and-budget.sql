do $$
declare
begin
  if ((select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'budgets')) and
      (select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'tasks'))) then

    -- add column relating to budget(parent)
    if (select not exists(select from information_schema.columns where table_schema = 'public' and table_name = 'tasks' and column_name = 'budget_id')) then
      alter table public.tasks add column budget_id uuid null;
    end if;
    if (select not exists(select from information_schema.table_constraints where table_schema = 'public' and table_name = 'tasks' and constraint_name = 'fk_budgets')) then
      alter table public.tasks add constraint fk_budgets foreign key (budget_id)
              references public.budgets (id) match simple
              on update no action
              on delete cascade;
    end if;

    if ((select exists(select from information_schema.columns where table_schema = 'public' and table_name = 'tasks' and column_name = 'budget_id')) and
         (select exists(select from information_schema.columns where table_schema = 'public' and table_name = 'budgets' and column_name = 'task_id'))) then
 
    -- delet task without budgets;
    delete from tasks 
    where id in (select tasks.id from tasks 
                 left join budgets on tasks.id = budgets.task_id 
                 where budgets.id is null and parent_task_id is not null);

    delete from tasks 
   where id in (select tasks.id from tasks 
                 left join budgets on tasks.id = budgets.task_id 
                 where budgets.id is null and parent_task_id is null);

    -- update existing data.
      update tasks
        set budget_id = budget.id
      from budgets as budget
      where tasks.id = budget.task_id;

      -- make budget_id of task to be non-nullable for deletion of record
      alter table public.tasks alter column budget_id set not null;

      -- remove budget side task id relation
      alter table public.budgets drop constraint fk_tasks;
      alter table public.budgets drop column task_id;

    end if;

    -- change task-task relation to cascade on delete
    if (select exists(select from information_schema.table_constraints where table_schema = 'public' and table_name = 'tasks' and constraint_name = 'fk_tasks_tasks_parent_task_id')) then
        alter table public.tasks drop constraint fk_tasks_tasks_parent_task_id ;

        alter table public.tasks add constraint fk_tasks_tasks_parent_task_id foreign key (parent_task_id)
        references public.tasks (id) match simple
        on update no action
        on delete cascade;
    end if;

    -- add constraint to delete on cascade for budgets
    if (select not exists(select from information_schema.table_constraints where table_schema = 'public' and table_name = 'budgets' and constraint_name = 'fk_budgets_budgets')) then
        alter table public.budgets add constraint fk_budgets_budgets foreign key (parent_budget_id)
        REFERENCES public.budgets (id) match simple
        on update no action
        on delete cascade;
    end if;

  end if;
end;
$$