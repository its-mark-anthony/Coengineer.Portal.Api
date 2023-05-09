do $$
declare 
  delivery_id uuid := gen_random_uuid();
begin
  -- Project Budget Templates
  create table if not exists public.project_budget_templates
  (
    id uuid not null,
    name text not null,
    code text not null,
    display_order integer not null,
    type integer not null,
    value numeric not null default 0,
    forecast numeric not null default 0,
    cost_rate numeric not null default 0,
    sell_rate numeric not null default 0,
    allow_time_entry boolean,
    parent_id uuid,
    category_type int not null,
    created_on timestamp with time zone not null,
    creator_id uuid,
    created_by text,
    updated_on timestamp with time zone,
    updater_id uuid,
    updated_by text,
    constraint pk_project_budget_templates primary key (id)
  )
  tablespace pg_default;

  create unique index if not exists idx_project_budget_templates_id
    on public.project_budget_templates using btree
    (id asc nulls last)
    tablespace pg_default;

  -- Seed Data
  if (not exists(select from public.project_budget_templates)) then
    -- labor --

    -- 01 Project Management
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'01 Project Management', '001', 1, 1, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');

    -- 02 Delivery
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (delivery_id, n'02 Delivery', '002', 2, 1, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');
    -- 02 Delivery - 02-01 Delivery - Design
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'02-01 Delivery - Design', '003', 1, 1, 0, 0, 0, 0, true, delivery_id, 2, now()::timestamp, 'Seed Data');
    -- 02 Delivery - 02-02 Delivery - Development
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'02-02 Delivery - Development', '004', 2, 1, 0, 0, 0, 0, true, delivery_id, 2, now()::timestamp, 'Seed Data');
    -- 02 Delivery - 02-03 Delivery - Factory Acceptance Testing (FAT)
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n' 02-03 Delivery - Factory Acceptance Testing (FAT)', '005', 3, 1, 0, 0, 0, 0, true, delivery_id, 2, now()::timestamp, 'Seed Data');
    -- 02 Delivery - 02-04 Delivery - Installation/Commissioning
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'02-04 Delivery - Installation/Commissioning', '006', 4, 1, 0, 0, 0, 0, true, delivery_id, 2, now()::timestamp, 'Seed Data');
    -- 02 Delivery - 02-05 Delivery - Site Acceptance Testing (SAT)
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'02-05 Delivery - Site Acceptance Testing (SAT)', '007', 5, 1, 0, 0, 0, 0, true, delivery_id, 2, now()::timestamp, 'Seed Data');
    -- 02 Delivery - 02-06 Delivery - Completions
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'02-06 Delivery - Completions', '008', 6, 1, 0, 0, 0, 0, true, delivery_id, 2, now()::timestamp, 'Seed Data');

    -- material --

    -- 01 Control Hardware
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'01 Control Hardware', '001', 1, 2, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');

    -- 02 Electrical & Other Hardware
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'02 Electrical & Other Hardware', '002', 2, 2, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');

    -- 03 Sub Contractor
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'03 Sub Contractor', '003', 3, 2, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');

    -- 04 Freight
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'04 Freight', '004', 4, 2, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');

    -- 05 Manufacturing & Fabrication
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'05 Manufacturing & Fabrication', '005', 5, 2, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');

    -- 06 Control Software & Licensing
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'06 Control Software & Licensing', '006', 6, 2, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');

    -- 07 Travel & Accommodation
    insert into public.project_budget_templates(id, name, code, display_order, type, value, forecast, cost_rate, sell_rate, allow_time_entry, parent_id, category_type, created_on, created_by)
      values (gen_random_uuid(), n'07 Travel & Accommodation', '007', 7, 2, 0, 0, 0, 0, true, null, 2, now()::timestamp, 'Seed Data');
  end if;

end
$$