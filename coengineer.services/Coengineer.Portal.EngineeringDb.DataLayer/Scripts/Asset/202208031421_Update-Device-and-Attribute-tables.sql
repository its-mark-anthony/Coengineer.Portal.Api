do $$
begin
  -- Drop columns from attributes
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_attributes')) then
  
    alter table public.device_attributes
      drop column field_panel_number;

    alter table public.device_attributes
      drop column dp_dp_coupler;

    alter table public.device_attributes
      drop column dp_da_coupler;

    alter table public.device_attributes
      drop column afd_hub_number;

    alter table public.device_attributes
      drop column dp_node_address;

    alter table public.device_attributes
      drop column pa_node_address;

    alter table public.device_attributes
      drop column gsd_type;

    alter table public.device_attributes
      drop column plc_number;

    alter table public.device_attributes
      drop column control_panel_number;

    alter table public.device_attributes
      drop column rio_rack_number;

    alter table public.device_attributes
      drop column plc_slot_number;

    alter table public.device_attributes
      drop column channel_number;

  end if;
  
  -- Add columns to device
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
  
    alter table public.devices
      add column field_panel_number text null;

    alter table public.devices
      add column dp_dp_coupler text null;

    alter table public.devices
      add column dp_da_coupler text null;

    alter table public.devices
      add column afd_hub_number text null;

    alter table public.devices
      add column dp_node_address text null;

    alter table public.devices
      add column pa_node_address text null;

    alter table public.devices
      add column gsd_type text null;

    alter table public.devices
      add column plc_number text null;

    alter table public.devices
      add column control_panel_number text null;

    alter table public.devices
      add column rio_rack_number text null;

    alter table public.devices
      add column plc_slot_number text null;

    alter table public.devices
      add column channel_number text null;

    alter table public.devices
      add column terminal_number text null;

    alter table public.devices
      add column hardwired_io_number numeric null;

    alter table public.devices
      add column soft_io_number numeric null;

  end if;
end;
$$