do $$
begin
  -- Add module(11 - based on entity type) for invoice
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'modules')) then
    insert into modules (id, code, name, description, created_on)
      values (gen_random_uuid(), 11, N'Invoice', N'This is the module for invoice related functions and services', now()::timestamp);
  end if;
end;
$$
