do $$
begin

    -- Add additional columns to vendors table
  alter table if exists public.vendors
      add column if not exists company_id uuid not null default 'a2c28593-a16a-49b1-8f0a-4c6965ef717b',
      add column if not exists tenant_id uuid not null default 'da77a745-2dcf-418b-add5-c375717e51ce',
      add column if not exists trading_as text,
      add column if not exists abn text,
      add column if not exists type int,
      add column if not exists payment_term int,
      add column if not exists currency_id uuid,
      add column if not exists phone text,
      add column if not exists email text,
      add column if not exists comment text,
      add column if not exists is_active boolean default true,
      add column if not exists created_on timestamp with time zone not null default now(),
      add column if not exists creator_id uuid,
      add column if not exists created_by text,
      add column if not exists updated_on timestamp with time zone,
      add column if not exists updater_id uuid,
      add column if not exists updated_by text;

  -- Drop default value for is_active column
  alter table if exists public.vendors
    alter column is_active drop default,
    alter column company_id drop default,
    alter column tenant_id drop default,
    alter column created_on drop default;

  -- Create vendor_contacts table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'vendors')) then
    create table if not exists public.vendor_contacts
    (
      id uuid not null,
      vendor_id uuid not null,
      name text not null,
      email text not null,
      phone text not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_vendor_contacts primary key (id),
      constraint fk_vendor_contacts_vendor_id foreign key (vendor_id)
        references public.vendors (id) match simple
        on update no action
        on delete cascade
    );

    create index if not exists idx_vendor_contacts_vendor_id
      on public.vendor_contacts USING btree
      (vendor_id asc nulls last)
      tablespace pg_default;
  end if;

  -- Create vendor_attachments table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'vendors')) then
    create table if not exists public.vendor_attachments
    (
      id uuid not null,
      vendor_id uuid not null,
      file_name text not null,
      file_url text not null,
      saved_file_name text not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_vendor_attachments primary key (id),
      constraint fk_vendor_attachments_vendor_id foreign key (vendor_id)
            references public.vendors (id) match simple
            on update no action
            on delete cascade
    );

    create index if not exists idx_vendor_attachments_vendor_id
      on public.vendor_attachments USING btree
      (vendor_id asc nulls last)
      tablespace pg_default;
  end if;

end
$$