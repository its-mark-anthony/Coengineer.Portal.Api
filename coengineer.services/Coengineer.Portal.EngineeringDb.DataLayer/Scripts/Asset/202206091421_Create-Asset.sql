do $$
begin
  -- Device Attributes
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_attributes')) then
    create table public.device_attributes
    (
      id uuid not null,
      calibrated_range_min text,
      calibrated_range_max text,
      cr_units text,
      process_range_min text,
      process_range_max text,
      pr_units text,
      field_panel_number text,
      dp_dp_coupler text,
      dp_da_coupler text,
      afd_hub_number text,
      dp_node_address text,
      pa_node_address text,
      gsd_type text,
      plc_number text,
      control_panel_number text,
      rio_rack_number text,
      plc_slot_number text,
      channel_number text,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_device_attributes primary key (id)
    )
    tablespace pg_default;

    create unique index idx_pk_device_attributes
      on public.device_attributes using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;

  -- Device Types
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_types')) then
    create table public.device_types
    (
      id uuid not null,
      type text not null,
      description text,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_device_types primary key (id)
    )
    tablespace pg_default;

    create unique index idx_pk_device_types_id
      on public.device_types using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;

  -- Manufacturers
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'manufacturers')) then
    create table public.manufacturers
    (
      id uuid not null,
      name text not null,
      description text,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_manufacturers primary key (id)
    )
    tablespace pg_default;

    create unique index idx_manufacturers_id
      on public.manufacturers using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;

  -- Models
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_models')) then
    create table public.device_models
    (
      id uuid not null,
      model text not null,
      description text,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_device_models primary key (id)
      )
      tablespace pg_default;

      create unique index idx_device_modelss_id
        on public.device_models using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Reference Document Types
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'reference_document_types')) then
    create table public.reference_document_types
    (
      id uuid not null,
      type text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_reference_document_types primary key (id)
      )
      tablespace pg_default;

      create unique index idx_reference_document_types_id
        on public.reference_document_types using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Fail States
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'fail_states')) then
    create table public.fail_states
    (
      id uuid not null,
      state text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_fail_states primary key (id)
      )
      tablespace pg_default;

      create unique index idx_fail_states_id
        on public.fail_states using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Service Banks
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'service_banks')) then
    create table public.service_banks
    (
      id uuid not null,
      bank text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_service_banks primary key (id)
      )
      tablespace pg_default;

      create unique index idx_service_banks_id
        on public.service_banks using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Service Trains
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'service_trains')) then
    create table public.service_trains
    (
      id uuid not null,
      train text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_service_trains primary key (id)
      )
      tablespace pg_default;

      create unique index idx_service_trains_id
        on public.service_trains using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Nature of Signals
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'nature_of_signals')) then
    create table public.nature_of_signals
    (
      id uuid not null,
      signal text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_nature_of_signals primary key (id)
      )
      tablespace pg_default;

      create unique index idx_nature_of_signals_id
        on public.nature_of_signals using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Skid Numbers
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'skid_numbers')) then
    create table public.skid_numbers
    (
      id uuid not null,
      skid text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_skid_numbers primary key (id)
      )
      tablespace pg_default;

      create unique index idx_skid_numbers_id
        on public.skid_numbers using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Junction Box Numbers
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'junction_box_numbers')) then
    create table public.junction_box_numbers
    (
      id uuid not null,
      junction text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_junction_box_numbers primary key (id)
      )
      tablespace pg_default;

      create unique index idx_junction_box_numbers_id
        on public.junction_box_numbers using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Service Zone
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'service_zones')) then
    create table public.service_zones
    (
      id uuid not null,
      zone text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_service_zones primary key (id)
      )
      tablespace pg_default;

      create unique index idx_service_zones_id
        on public.service_zones using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Stand Numbers
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'stand_numbers')) then
    create table public.stand_numbers
    (
      id uuid not null,
      stand text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_stand_numbers primary key (id)
      )
      tablespace pg_default;

      create unique index idx_stand_numbers_id
        on public.stand_numbers using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- System Codes
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'system_codes')) then
    create table public.system_codes
    (
      id uuid not null,
      code text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_system_codes primary key (id)
      )
      tablespace pg_default;

      create unique index idx_system_codes_id
        on public.system_codes using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;

  -- Subsystem Codes
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'subsystem_codes')) then
    create table public.subsystem_codes
    (
      id uuid not null,
      code text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_subsystem_codes primary key (id)
      )
      tablespace pg_default;

      create unique index idx_subsystem_codes_id
        on public.subsystem_codes using btree
        (id asc nulls last)
        tablespace pg_default;
  end if;
  
  -- Devices
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
    create table public.devices
    (
      id uuid not null,
      device_attribute_id uuid,
      device_type_id uuid not null,
      is_instrument boolean not null,
      asset_name text not null,
      manufacturer_id uuid,
      device_model_id uuid,
      connection_parent text,
      instrument_parent text,
      package text,
      package_name text,
      design_owner text,
      is_controlled boolean,
      asset_subtype text,
      asset_discipline text,
      asset_location text,
      location_description text,
      location_two text,
      control_cabinet text,
      direction text,
      elevation text,
      offset_detail text,
      power_source text,
      power_source_location text,
      power_source_two text,
      power_source_two_location text,
      load_kw numeric,
      voltage numeric,
      power_factor text,
      load_efficiency text,
      derating_factor text,
      full_load_amps numeric,
      dimension text,
      sequence_number text,
      sequence_description text,
      line_vessel_number text,
      plant text,
      area text,
      vendor_supplied boolean,
      skid_number_id uuid,
      stand_number_id uuid,
      rl_position_chainage text,
      junction_box_number_id uuid,
      nature_of_signal_id uuid,
      fail_state_id uuid,
      revision numeric,
      revision_changes text,
      zone_id uuid,
      bank_id uuid,
      service text,
      variable text,
      service_description text,
      train_id uuid,
      system_code_id uuid,
      subsystem_code_id uuid,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_devices primary key (id),
      constraint fk_device_attributes foreign key (device_attribute_id)
        references public.device_attributes (id) match simple
        on update no action
        on delete cascade,
      constraint fk_device_types foreign key (device_type_id)
        references public.device_types (id) match simple
        on update no action
        on delete cascade,
      constraint fk_manufacturers foreign key (manufacturer_id)
        references public.manufacturers (id) match simple
        on update no action
        on delete cascade,
      constraint fk_device_models foreign key (device_model_id)
        references public.device_models (id) match simple
        on update no action
        on delete cascade,
      constraint fk_skid_numbers foreign key (skid_number_id)
        references public.skid_numbers (id) match simple
        on update no action
        on delete cascade,
      constraint fk_stand_numbers foreign key (stand_number_id)
        references public.stand_numbers (id) match simple
        on update no action
        on delete cascade,
      constraint fk_junction_box_numbers foreign key (junction_box_number_id)
        references public.junction_box_numbers (id) match simple
        on update no action
        on delete cascade,
      constraint fk_nature_of_signals foreign key (nature_of_signal_id)
        references public.nature_of_signals (id) match simple
        on update no action
        on delete cascade,
      constraint fk_fail_states foreign key (fail_state_id)
        references public.fail_states (id) match simple
        on update no action
        on delete cascade,
      constraint fk_service_zones foreign key (zone_id)
        references public.service_zones (id) match simple
        on update no action
        on delete cascade,
      constraint fk_service_banks foreign key (bank_id)
        references public.service_banks (id) match simple
        on update no action
        on delete cascade,
      constraint fk_service_trains foreign key (train_id)
        references public.service_trains (id) match simple
        on update no action
        on delete cascade,
      constraint fk_system_codes foreign key (system_code_id)
        references public.system_codes (id) match simple
        on update no action
        on delete cascade,
      constraint fk_subsystem_codes foreign key (subsystem_code_id)
        references public.subsystem_codes (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_devices_id
      on public.devices using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_devices_device_attributes_id
      on public.devices USING btree
      (device_attribute_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_device_type_id
      on public.devices USING btree
      (device_type_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_manufacturer_id
      on public.devices USING btree
      (manufacturer_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_model_id
      on public.devices USING btree
      (device_model_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_skid_number_id
      on public.devices USING btree
      (skid_number_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_stand_number_id
      on public.devices USING btree
      (stand_number_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_junction_box_number_id
      on public.devices USING btree
      (junction_box_number_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_nature_of_signal_id
      on public.devices USING btree
      (nature_of_signal_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_fail_state_id
      on public.devices USING btree
      (fail_state_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_zone_id
      on public.devices USING btree
      (zone_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_bank_id
      on public.devices USING btree
      (bank_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_train_id
      on public.devices USING btree
      (train_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_system_code_id
      on public.devices USING btree
      (system_code_id asc nulls last)
      tablespace pg_default;

    create index idx_devices_subsystem_code_id
      on public.devices USING btree
      (subsystem_code_id asc nulls last)
      tablespace pg_default;
  end if;

  -- Reference Documents
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'reference_documents')) then
    create table public.reference_documents
    (
      id uuid not null,
      reference_document_type_id uuid not null,
      document_number text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_reference_documents primary key (id),
      constraint fk_reference_documents foreign key (reference_document_type_id)
        references public.reference_document_types (id) match simple
        on update no action
        on delete cascade
      )
      tablespace pg_default;

      create unique index idx_reference_documents_id
        on public.reference_documents using btree
        (id asc nulls last)
        tablespace pg_default;

      create index idx_reference_documents_reference_document_types_id
        on public.reference_documents USING btree
        (reference_document_type_id asc nulls last)
        tablespace pg_default;
  end if;

  -- Device Reference Documents
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_reference_documents')) then
    create table public.device_reference_documents
    (
      id uuid not null,
      reference_document_id uuid not null,
      device_id uuid not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_device_reference_documents primary key (id),
      constraint fk_device_reference_documents_reference_document foreign key (reference_document_id)
        references public.reference_documents (id) match simple
        on update no action
        on delete cascade,
      constraint fk_device_reference_documents_device foreign key (device_id)
        references public.devices (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_device_reference_documents_id
      on public.device_reference_documents using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_device_reference_documents_reference_document_id
      on public.device_reference_documents using btree
      (reference_document_id asc nulls last)
      tablespace pg_default;

    create index idx_device_reference_documents_device_id
      on public.device_reference_documents using btree
      (device_id asc nulls last)
      tablespace pg_default;
  end if;
 end;
$$