do $$
begin
  -- Add software_module_name column to device
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'devices')) then
  
    alter table public.devices
        add column if not exists software_module_name text null;

  end if;
end;
$$