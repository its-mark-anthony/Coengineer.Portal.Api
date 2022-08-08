do $$
begin
  -- Drop columns from attributes
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_attributes')) then
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'field_panel_number')) then
        alter table public.device_attributes
            drop column field_panel_number;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'dp_dp_coupler')) then
        alter table public.device_attributes
            drop column dp_dp_coupler;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'dp_da_coupler')) then
        alter table public.device_attributes
            drop column dp_da_coupler;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'afd_hub_number')) then
        alter table public.device_attributes
            drop column afd_hub_number;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'dp_node_address')) then
        alter table public.device_attributes
            drop column dp_node_address;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'pa_node_address')) then
        alter table public.device_attributes
            drop column pa_node_address;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'gsd_type')) then
        alter table public.device_attributes
            drop column gsd_type;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'plc_number')) then
        alter table public.device_attributes
            drop column plc_number;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'control_panel_number')) then
        alter table public.device_attributes
            drop column control_panel_number;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'rio_rack_number')) then
        alter table public.device_attributes
            drop column rio_rack_number;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'plc_slot_number')) then
        alter table public.device_attributes
            drop column plc_slot_number;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'device_attributes' and column_name = 'channel_number')) then
        alter table public.device_attributes
            drop column channel_number;
    end if;

  end if;
  
  -- Add columns to device
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
  
    alter table public.devices
        add column if not exists field_panel_number text null;

    alter table public.devices
      add column if not exists dp_dp_coupler text null;

    alter table public.devices
      add column if not exists dp_da_coupler text null;

    alter table public.devices
      add column if not exists afd_hub_number text null;

    alter table public.devices
      add column if not exists dp_node_address text null;

    alter table public.devices
      add column if not exists pa_node_address text null;

    alter table public.devices
      add column if not exists gsd_type text null;

    alter table public.devices
      add column if not exists plc_number text null;

    alter table public.devices
      add column if not exists control_panel_number text null;

    alter table public.devices
      add column if not exists rio_rack_number text null;

    alter table public.devices
      add column if not exists plc_slot_number text null;

    alter table public.devices
      add column if not exists channel_number text null;

    alter table public.devices
      add column if not exists terminal_number text null;

    alter table public.devices
      add column if not exists hardwired_io_number numeric null;

    alter table public.devices
      add column if not exists soft_io_number numeric null;

  end if;
end;
$$