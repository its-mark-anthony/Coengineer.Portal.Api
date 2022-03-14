do $$
begin
  -- Add module(10 - based on entity type) for procurement 
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'modules')) then
    insert into modules (id, code, name, description, created_on)
      values (gen_random_uuid(), 10, N'Procurement', N'This is the module for procurement related functions and services', now()::timestamp);
  end if;
end;
$$
