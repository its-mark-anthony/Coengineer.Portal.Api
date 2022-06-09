do $$
begin

 -- Add Procurements 1 to 1 relataion for delivery and vendor
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then
   alter table public.procurements add column if not exists delivery_id uuid;
   alter table public.procurements add column if not exists vendor_id uuid;

  -- Update the delivery_id of existing data
  update public.procurements
  set delivery_id = deliveries.id
  from public.deliveries
  where deliveries.entity_id = procurements.id;

  -- Update the vendor_id of existing data
  update public.procurements
  set vendor_id = vendors.id
  from public.vendors
  where vendors.entity_id = procurements.id;

  alter table public.procurements alter column delivery_id set not null;
  alter table public.procurements alter column vendor_id set not null;

 end if;

 -- Remove Entity Id and Entity Type of Deliveries
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'deliveries')) then
   alter table public.deliveries drop column if exists entity_id;
   alter table public.deliveries drop column if exists entity_type;
  end if;

 -- Remove Entity Id and Entity Type of Vendors
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'vendors')) then
   alter table public.vendors drop column if exists entity_id;
   alter table public.vendors drop column if exists entity_type;
 end if;

end;
$$