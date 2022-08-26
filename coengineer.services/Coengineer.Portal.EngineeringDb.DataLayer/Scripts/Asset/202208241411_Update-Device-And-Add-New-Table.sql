do $$
begin
  -- Drop hardwired_io_number and  soft_io_number
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
  
    if (select exists(select from information_schema.columns 
        where table_name = 'devices' and column_name = 'hardwired_io_number')) then
        alter table public.devices
            drop column hardwired_io_number;
    end if;
    
    if (select exists(select from information_schema.columns 
        where table_name = 'devices' and column_name = 'soft_io_number')) then
        alter table public.devices
            drop column soft_io_number;
    end if;

  end if;

  -- Add device_ios Table
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_ios')) then
    create table public.device_ios
    (
      id uuid not null,
      device_id uuid not null,
      io_type text not null,
      io_classification text not null,
      io_description text not null,
      creator_id uuid,
      created_on timestamp with time zone not null,
      created_by text,
      updater_id uuid,
      updated_on timestamp with time zone,
      updated_by text,
      constraint pk_device_ios primary key (id),
      constraint fk_device_ios_device foreign key (device_id)
        references public.devices (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_pk_device_ios
      on public.device_ios using btree
      (id asc nulls last)
      tablespace pg_default;

  end if;
end;
$$