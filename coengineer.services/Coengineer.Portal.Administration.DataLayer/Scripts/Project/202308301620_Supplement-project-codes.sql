do $$
begin

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) then

    -- get company id of Coengineer
    update public.projects
    set code = trim(split_part(name,'-', 1))
    where code is null;

  end if;
end;
$$