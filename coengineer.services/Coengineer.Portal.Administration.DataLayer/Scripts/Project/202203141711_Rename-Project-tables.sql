do $$
begin
  -- Rename Tasks and Budgets table and its related items
  if ((select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'budgets')) and
      (select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'tasks'))) then

    -- Table rename
    alter table public.tasks rename to project_tasks;

    alter table public.budgets rename to project_budgets;

    -- Constraint rename
    alter table public.project_tasks rename constraint pk_tasks to pk_project_tasks;
    alter table public.project_tasks rename constraint fk_budgets to fk_project_tasks_project_budgets;
    alter table public.project_tasks rename constraint fk_tasks_projects_project_id to fk_project_tasks_projects;
    alter table public.project_tasks rename constraint fk_tasks_tasks_parent_task_id to fk_project_tasks_project_tasks;

    alter table public.project_budgets rename constraint pk_budgets to pk_project_budgets;
    alter table public.project_budgets rename constraint fk_budgets_budgets to fk_project_tasks_project_budgets;
  end if;

   -- Rename Client Engagements table
  if (select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'client_engagements')) then

    -- Table rename
    alter table public.client_engagements rename to project_client_engagements;

    alter table public.client_engagement_contracts rename to project_client_engagement_contracts;

    alter table public.client_engagement_purchase_orders rename to project_client_engagement_purchase_orders;

    -- Constraint rename
    alter table public.project_client_engagements rename constraint pk_client_engagements to pk_projet_client_engagements;
    alter table public.project_client_engagements rename constraint fk_client_engagements to fk_project_client_engagements;

    alter table public.project_client_engagement_contracts rename constraint pk_client_engagements_contracts to pk_project_client_engagements_contracts;
    alter table public.project_client_engagement_contracts rename constraint fk_client_engagements_contracts to fk_project_client_engagements_contracts;

    alter table public.project_client_engagement_purchase_orders rename constraint pk_client_engagement_purchase_orders to pk_project_client_engagement_purchase_orders;
    alter table public.project_client_engagement_purchase_orders rename constraint fk_client_engagement_purchase_orders to fk_project_client_engagement_purchase_orders;
  end if;
end
$$