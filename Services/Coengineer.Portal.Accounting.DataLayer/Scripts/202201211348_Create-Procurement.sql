do $$
begin
  -- procurement
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then
    create table public.procurements
    (
      id uuid not null,
      order_no text not null,
      value decimal not null,
      apply_gst boolean not null,
      order_date timestamp with time zone not null,
      delivery_date timestamp with time zone not null,
      description text,
      entity_id uuid not null,
      entity_type integer not null,
      vendor_id uuid,
      delivery_id uuid,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_procurements primary key (id)
    )
    tablespace pg_default;

    create unique index idx_procurements_id
      on public.procurements using btree
      (id asc nulls last)
      tablespace pg_default;

  end if;

  -- Procurement Details
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurement_details')) then
    create table public.procurement_details
    (
      id uuid not null,
      procurement_id uuid not null,
      budget_id uuid not null,
      description text,
      account_allocation text,
      quantity integer not null,
      unit_price numeric not null,
      status integer not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_procurement_details primary key (id),
      constraint fk_procurements foreign key (procurement_id)
        references public.procurements (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_procurement_details_id
      on public.procurement_details using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_procurement_details_procurements_id
      on public.procurement_details USING btree
      (procurement_id asc nulls last)
      tablespace pg_default;
  end if;

  --Delivery Details
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'deliveries')) then
    create table public.deliveries
    (
      id uuid not null,
      contact_user_name text not null,
      contact_user_id uuid,
      contact_phone text,
      instructions text,
      address_street text,
      address_city text,
      address_state text,
      address_postal_code text,
      address_country text,
      entity_id uuid not null,
      entity_type integer not null,
      constraint pk_deliveries primary key (id)
    )
    tablespace pg_default;

    create unique index idx_deliveries_id
      on public.deliveries using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_deliveries_entity_id
      on public.deliveries using btree
      (entity_id asc nulls last)
      tablespace pg_default;
  end if;

  -- Vendor Details
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'vendors')) then
    create table public.vendors
    (
  	  id uuid not null,
      name text not null,
  	  supplier_reference text not null,
      address_street text,
      address_city text,
      address_state text,
      address_postal_code text,
      address_country text,
      entity_id uuid not null,
      entity_type integer not null,
      constraint pk_vendors primary key (id)
      )
      tablespace pg_default;

      create unique index idx_vendors_id
        on public.vendors using btree
        (id asc nulls last)
        tablespace pg_default;

      create index idx_vendors_entity_id
        on public.vendors using btree
        (entity_id asc nulls last)
        tablespace pg_default;
  end if;
 end;
$$