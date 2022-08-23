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

    if (not exists(select from public.tags)) then
      insert into public.tags(id, asset_name, asset_description, created_on)
      values (gen_random_uuid(), N'Test Asset Name 1', N'Test Asset Name 1', timezone('utc', now()));
    end if;

  end if;

  -- Update Device
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
  
    if (select exists(select from information_schema.columns 
        where table_name = 'devices' and column_name = 'asset_name')) then
        alter table public.devices
            drop column asset_name;
    end if;

    alter table public.devices
        add column if not exists tag_id uuid null;
        
    if (select not exists(select from information_schema.table_constraints 
        where table_schema = 'public' and table_name = 'devices' and constraint_name = 'fk_devices_tags')) then
        alter table public.devices 
            add constraint fk_devices_tags foreign key (tag_id) 
            references public.tags (id) match simple
            on update no action
            on delete cascade;
    end if;

    update public.devices 
    set tag_id = tags.id
    from public.tags
    where tags.asset_name like N'Test Asset Name 1';

    alter table public.devices
        alter column tag_id set not null;

  end if;
end;
$$