do $$
begin
  -- Alter device_ios
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_ios')) then
  
    alter table public.device_ios
        drop constraint if exists fk_device_ios_device;
    
    alter table public.device_ios
        rename column device_id to device_type_id;
    
    alter table public.device_ios
        rename to device_type_ios;
    
    alter table public.device_type_ios
        add constraint fk_device_type_ios_device_type foreign key (device_type_id)
        references public.device_types (id) match simple
        on update no action
        on delete cascade;

  end if;
end;
$$