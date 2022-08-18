do $$
begin
  -- Add columns to device
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
      
    alter table public.devices
      drop constraint if exists fk_device_attributes;

    alter table public.devices
        drop column if exists device_attribute_id;

    alter table public.devices
        add column if not exists calibrated_range_min text null;

    alter table public.devices
      add column if not exists calibrated_range_max text null;

    alter table public.devices
      add column if not exists cr_units text null;

    alter table public.devices
      add column if not exists process_range_min text null;

    alter table public.devices
      add column if not exists process_range_max text null;

    alter table public.devices
      add column if not exists pr_units text null;

  end if;

  -- Drop device_attributes table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_attributes')) then
    drop table public.device_attributes;
  end if;
  
end;
$$