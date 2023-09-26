do $$
begin
  -- set the tenant_id and company_id in timesheets for multi-tenancy
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timesheets')) then

    alter table public.timesheets add column if not exists tenant_id uuid not null default 'da77a745-2dcf-418b-add5-c375717e51ce';
    alter table public.timesheets add column if not exists company_id uuid not null default 'a2c28593-a16a-49b1-8f0a-4c6965ef717b';

    alter table public.timesheets alter column tenant_id drop default;
    alter table public.timesheets alter column company_id drop default;
  end if;

  -- set the tenant_id and company_id in timeoff_ranges for multi-tenancy
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timeoff_ranges')) then

    alter table public.timeoff_ranges add column if not exists tenant_id uuid not null default 'da77a745-2dcf-418b-add5-c375717e51ce';
    alter table public.timeoff_ranges add column if not exists company_id uuid not null default 'a2c28593-a16a-49b1-8f0a-4c6965ef717b';

    alter table public.timeoff_ranges alter column tenant_id drop default;
    alter table public.timeoff_ranges alter column company_id drop default;
  end if;

  -- set the tenant_id and company_id in projects for multi-tenancy
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) then

    -- rename existing company_id to client_id
    alter table public.projects rename column company_id to client_id;

    alter table public.projects add column if not exists tenant_id uuid not null default 'da77a745-2dcf-418b-add5-c375717e51ce';
    alter table public.projects add column if not exists company_id uuid not null default 'a2c28593-a16a-49b1-8f0a-4c6965ef717b';

    alter table public.projects alter column tenant_id drop default;
    alter table public.projects alter column company_id drop default;
  end if;

   -- set the tenant_id and company_id in reports for multi-tenancy
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'reports')) then

    alter table public.reports add column if not exists tenant_id uuid not null default 'da77a745-2dcf-418b-add5-c375717e51ce';
    alter table public.reports add column if not exists company_id uuid not null default 'a2c28593-a16a-49b1-8f0a-4c6965ef717b';

    alter table public.reports alter column tenant_id drop default;
    alter table public.reports alter column company_id drop default;

  end if;
end
$$