do $$
begin

  -- Move the entity_id of attachments for procurement from vendor_id to procurement id
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then

    update attachments orig
    set entity_id = p.id
    from attachments a
    inner join vendors v on a.entity_id = v.id
    inner join procurements p on p.vendor_id = v.id
    where orig.id = a.id and orig.entity_type = 10;

  end if;

    -- Invoices
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurement_vendors')) then

    -- Create procurement vendors
    create table public.procurement_vendors
    (
      id uuid not null,
      vendor_id uuid,
      name text not null,
      supplier_reference text not null,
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
      constraint pk_procurement_vendors primary key (id)
    );

    -- Migrate vendors used on procurements to procurement_vendors
    insert into public.procurement_vendors (id, vendor_id, name, supplier_reference, address_street, address_city, address_state, address_postal_code, address_country, created_on, created_by)
    select id, id, name, supplier_reference, address_street, address_city, address_state, address_postal_code, address_country, timezone('utc', now()), 'Migrated from Vendors related to Procurement'
    from vendors where id in (select distinct(vendor_id) from procurements);

  end if;

end;
$$;