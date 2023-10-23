do $$
begin

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'users')) then

    -- company id remove (this exist on auth db user table
    alter table public.users drop column if exists company_id;

  end if;
end;
$$