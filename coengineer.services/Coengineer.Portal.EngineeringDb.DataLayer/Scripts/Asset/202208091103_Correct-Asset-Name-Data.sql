do $$
begin
  -- Add Tag Table
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'tags')) then
    create table public.tags
    (
      id uuid not null,
      asset_name text not null,
      asset_description text,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_tags primary key (id)
    )
    tablespace pg_default;

    create unique index idx_pk_tags
      on public.tags using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;

  -- Update Device
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
  
    if (select exists(select from information_schema.columns 
        where table_name = 'devices' and column_name = 'dp_node_address')) then
        alter table public.devices
            drop column asset_name;
    end if;
	
    alter table public.devices
        add column if not exists tag_id uuid not null;

    if (select not exists(select from information_schema.table_constraints 
        where table_schema = 'public' and table_name = 'devices' and constraint_name = 'fk_devices_tags')) then
        alter table public.devices 
            add constraint fk_devices_tags foreign key (tag_id) 
            references public.tags (id) match simple
            on update no action
            on delete cascade;
    end if;
  end if;
end;
$$