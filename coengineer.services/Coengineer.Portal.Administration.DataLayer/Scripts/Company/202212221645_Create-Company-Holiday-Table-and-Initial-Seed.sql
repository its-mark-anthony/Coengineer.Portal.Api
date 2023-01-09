do $$
begin
 if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'company_holidays')) then
    create table public.company_holidays
    (
      id uuid not null,
      company_id uuid not null,
      date timestamp with time zone not null,
      description text,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint fk_company_holidays_companies foreign key (company_id)
        references public.companies (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_company_holidays_id
      on public.company_holidays using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_company_holidays_company_id
      on public.company_holidays USING btree
      (company_id asc nulls last)
      tablespace pg_default;

  end if;

  -- Seed initial Data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'company_holidays')) then

    set time zone 'utc';

    insert into company_holidays (id, company_id, date, description, created_on, created_by)
    select gen_random_uuid(), companies.id, timestamp without time zone '2022-12-27 00:00:00', 'Christmas Holiday', now(), 'Initial Seed'
    from companies;
    
    insert into company_holidays (id, company_id, date, description, created_on, created_by)
    select gen_random_uuid(), companies.id, timestamp without time zone '2023-01-02 00:00:00', 'New Year Holiday', now(), 'Initial Seed'
    from companies;
  end if;
end
$$