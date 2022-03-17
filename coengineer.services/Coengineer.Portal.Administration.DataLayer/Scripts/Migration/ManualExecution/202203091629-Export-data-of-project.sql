-- Must be executed manually on the database to not expose the connection string access.
-- Must have the DBLINK function extension.  | create extension if not exists dblink;  |
create extension if not exists dblink;
-- Don't forget to adjust the user and admin accordingly
DO
$$
declare
  connection_string text;
begin
  connection_string := 'dbname=portal-project host=<redacted> user=<redacted> password=<redacted>';

  -- Copy Projects
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'projects')) and
      (select not exists (select from public.projects))) then
    insert into public.projects
    select * from dblink(connection_string::text, 'select * from public.projects')
    as t1(id uuid, company_id uuid, name text, description text, code text, start_date timestamp with time zone, end_date timestamp with time zone, status integer,
          contract_modal integer, billing_rate integer, billing_type integer, total_contract_value numeric, project_manager_id uuid, cost numeric, billing numeric,
          display_order integer, created_on timestamp with time zone, creator_id uuid, created_by text, updated_on timestamp with time zone,
          updater_id uuid,updated_by text);
  end if;

  -- Copy Budgets
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'project_budgets')) and
      (select not exists (select from public.project_budgets))) then
  insert into public.project_budgets
    select * from dblink(connection_string::text, 'select * from public.budgets')
    as t1(id uuid, name text, code text, display_order integer, type integer, value numeric, value_unit integer, forecast numeric, cost_rate numeric,
          cost_rate_unit integer, sell_rate numeric, sell_rate_unit integer, project_id uuid, parent_budget_id uuid, created_on timestamp with time zone,
          creator_id uuid, created_by text, updated_on timestamp with time zone, updater_id uuid, updated_by text, allow_time_entry boolean);
  end if;

  -- Copy Tasks
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'project_tasks')) and
      (select not exists (select from public.project_tasks))) then
  insert into public.project_tasks
    select * from dblink(connection_string::text, 'select * from public.tasks')
    as t1(id uuid, name text, code text, description text, allow_time_entry boolean, start_date timestamp with time zone, end_date timestamp with time zone,
          estimated_hours numeric, actual_hours numeric, cost numeric, display_order integer, level integer, project_id uuid, parent_task_id uuid,
          created_on timestamp with time zone, creator_id uuid, created_by text, updated_on timestamp with time zone, updater_id uuid, updated_by text, budget_id uuid);
  end if;

  -- Copy Client Engagements
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'project_client_engagements')) and
      (select not exists (select from public.project_client_engagements))) then
  insert into public.project_client_engagements
    select * from dblink(connection_string::text, 'select * from public.client_engagements')
    as t1(id uuid, type integer, project_id uuid, created_on timestamp with time zone, creator_id uuid, created_by text, updated_on timestamp with time zone,
          updater_id uuid, updated_by text);
  end if;

  -- Copy Client Engagements Contracts
    if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'project_client_engagement_contracts')) and
      (select not exists (select from public.project_client_engagement_contracts))) then
  insert into public.project_client_engagement_contracts
    select * from dblink(connection_string::text, 'select * from public.client_engagement_contracts')
    as t1(id uuid, client_engagement_id uuid, reference_no text, description text, contract_date timestamp with time zone, completion_date timestamp with time zone,
          status integer, retention_type integer, liquidated_damages integer);
   end if;

  -- Copy Client Engagements Purchase Orders
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'project_client_engagement_purchase_orders')) and
      (select not exists (select from public.project_client_engagement_purchase_orders))) then
  insert into public.project_client_engagement_purchase_orders
    select * from dblink(connection_string::text, 'select * from public.client_engagement_purchase_orders')
    as t1(id uuid, client_engagement_id uuid, purchase_order_no text, description text, order_date timestamp with time zone, due_date timestamp with time zone,
          order_value numeric, status integer);
  end if;
end;
$$
