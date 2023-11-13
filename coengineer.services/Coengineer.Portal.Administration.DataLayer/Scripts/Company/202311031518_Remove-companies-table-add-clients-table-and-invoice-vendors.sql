do $$
declare
  new_client_id uuid := gen_random_uuid();
begin
  -- Remove companies and create clients table
  if (select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'companies')) then

    -- Remove related companies table relation on other table
    alter table company_departments drop constraint fk_company_departments_companies_company_id;
    alter table company_holidays drop constraint fk_company_holidays_companies;
    alter table company_positions drop constraint fk_company_positions_companies_company_id;
    alter table company_settings drop constraint fk_company_settings_companies_company_id;
    alter table setting_companies drop constraint fk_setting_companies_companies_company_id;

    -- Remove companies table
    drop table companies;

    -- Update company settings records to relate to authentication company id
    update company_settings
    set company_id = 'a2c28593-a16a-49b1-8f0a-4c6965ef717b' -- auth coengineer
    where company_id = '02c340bb-2498-4714-a065-9a0a381aaeb0'; -- portal companies coengineer

    update company_settings
    set company_id = '284b0dad-8206-4ebc-a252-78e409a4f895' -- auth traffic tech
    where company_id = 'e6913fd1-2e6b-42d8-a601-3561fac9b3d5'; -- portal companies lend lease

    -- Update company positions to relate on company_id of authentication
    update company_positions
    set company_id = 'a2c28593-a16a-49b1-8f0a-4c6965ef717b' -- auth coengineer
    where company_id = '02c340bb-2498-4714-a065-9a0a381aaeb0'; -- portal companies coengineer

    -- Update company holidays to relate on company_id of authentication
    update company_holidays
    set company_id = 'a2c28593-a16a-49b1-8f0a-4c6965ef717b' -- auth coengineer
    where company_id = '02c340bb-2498-4714-a065-9a0a381aaeb0'; -- portal companies coengineer

    update company_holidays
    set company_id = '284b0dad-8206-4ebc-a252-78e409a4f895' -- auth traffic tech
    where company_id = 'e6913fd1-2e6b-42d8-a601-3561fac9b3d5'; -- portal companies lend lease

    -- Create clients table
    create table if not exists public.clients
    (
      id uuid not null,
      name text not null,
      description text,
      address_street text,
      address_city text,
      address_state text,
      address_postal_code text,
      address_country text,
      tenant_id uuid not null,
      company_id uuid not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_clients primary key (id)
    );
    
    -- Add initial data Coengineer data
    insert into public.clients (id, name, description, address_street, address_city, address_state, address_postal_code, address_country, tenant_id, company_id, created_on, created_by)
    values (new_client_id, 'Coengineer', '', 'Level 15/60 Station St E', 'Parramatta', 'NSW', '2150', 'Australia', 'da77a745-2dcf-418b-add5-c375717e51ce', 'a2c28593-a16a-49b1-8f0a-4c6965ef717b', timezone('utc', now()), 'Initial Seed');
    
    -- Update the data of projects assigned to client Coengineer, apply new id from new table
    update projects
    set client_id = new_client_id -- portal client table / coengineer record
    where client_id = '02c340bb-2498-4714-a065-9a0a381aaeb0'; -- portal companies coengineer

    -- Include Vendors of Procurement to clients
    insert into public.clients (id, name, description, address_street, address_city, address_state, address_postal_code, address_country, tenant_id, company_id, created_on, created_by)
    select gen_random_uuid(), name, '', address_street, address_city, address_state, address_postal_code, address_country, 'da77a745-2dcf-418b-add5-c375717e51ce', '284b0dad-8206-4ebc-a252-78e409a4f895', timezone('utc', now()), 'Migrated from Vendors related to Invoice'
    from vendors where id in (select distinct(vendor_id) from invoices);
  end if;

    -- Invoices
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoice_vendors')) then

    -- Create invoice vendors
    create table public.invoice_vendors
    (
  	  id uuid not null,
      name text not null,
  	  supplier_reference text not null,
      address_street text,
      address_city text,
      address_state text,
      address_postal_code text,
      address_country text,
      client_id uuid,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_invoice_vendors primary key (id)
      );

      -- Migrate vendors used on invoices to invoice_vendors
      insert into public.invoice_vendors (id, name, supplier_reference, address_street, address_city, address_state, address_postal_code, address_country, created_on, created_by)
      select id, name, supplier_reference, address_street, address_city, address_state, address_postal_code, address_country, timezone('utc', now()), 'Migrated from Vendors related to Invoice'
      from vendors where id in (select distinct(vendor_id) from invoices);

      -- Relate the client and invoice_vendors migrated
      update invoice_vendors orig
      set client_id = c.id
      from invoice_vendors ivc inner join clients c
      on c.name = ivc.name and
       c.address_street = ivc.address_street and
       c.address_state = ivc.address_state and
       c.address_postal_code = ivc.address_postal_code and
       c.address_country = ivc.address_country and
       c.address_city = ivc.address_city
      where orig.id = ivc.id;
  end if;
end
$$