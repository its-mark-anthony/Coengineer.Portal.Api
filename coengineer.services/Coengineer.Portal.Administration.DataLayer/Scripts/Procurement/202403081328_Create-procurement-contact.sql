do $$
begin
  -- Procurement Contacts for Deliveries
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurement_contacts')) then
    create table public.procurement_contacts
    (
      id uuid not null,
      delivery_id uuid,
      name text not null,
      phone_number text,
      instruction text,
      address_street text,
      address_city text,
      address_state text,
      address_postal_code text,
      address_country text,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_procurement_contacts primary key (id)
    );

    create unique index idx_procurement_contacts_id
      on public.procurement_contacts using btree
      (id asc nulls last);

     -- Migrate deliveries used on procurements to procurement_contacts
    insert into public.procurement_contacts (id, delivery_id, name, phone_number, instruction, address_street, address_city, address_state, address_postal_code, address_country, created_on, created_by)
    select id, id, contact_user_name, contact_phone, instructions, address_street, address_city, address_state, address_postal_code, address_country, timezone('utc', now()), 'Migrated from Deliveries related to Procurement'
    from deliveries where id in (select distinct(delivery_id) from procurements);

    -- Rename Delivery Id of Procurements to Contact Id
    alter table public.procurements rename column delivery_id to contact_id;
  end if;
end;
$$