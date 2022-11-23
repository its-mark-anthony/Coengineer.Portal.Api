do $$
begin
  -- Cable
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'cables')) then
    create table public.cables
    (
      id uuid not null,
      project_id uuid not null,
      cable_no integer not null,
      cable_id text not null,
      asset_type text not null,
      asset_type_description text not null,
      project text not null,
      process_area text,
      "system" text,
      subsystem text,
      "location" text,
      area text,
      facility text,
      comments text,
      package_no text,
      package_name text,
      "from" text,
      "to" text,
      planned_length numeric,
      length_eu text,
      cable_code integer,
      cable_class text,
      power_source text,
      routing text,
      cable_description text,
      drum_number text,
      cable_origin_device_description text,
      cable_type text,
      origin_area text,
      origin_location integer,
      origin_location_description text,
      location_description text,
      origin_location_two text,
      area_two text,
      origin_asset_type text,
      cable_voltage text,
      electrical_substation text,
      origin_control_line text,
      origin_chainage text,
      specific_connect_point_from text,
      destination_area text,
      destination_location integer,
      destination_location_description text,
      destination_location_two text,
      destination_control_line text,
      destination_chainage numeric,
      destination_asset_type text,
      cable_destination_device_description text,
      specific_connect_point_to text,
      helper_column_if_needed text,
      cable_ladder_id_routing text,
      cable_procurement_package text,
      cable_installation_scope text,
      cable_origin_termination_scope text,
      cable_destination_termination_scope text,
      cable_testing_scope text,
      termination_classification text,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_cables primary key (id),
      constraint fk_cables_projects foreign key (project_id)
        references public.projects (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_pk_cables
      on public.cables using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;
end;
$$