do $$
begin
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) then
    if (exists (select from information_schema.columns where table_schema = 'public' AND table_name = 'projects' AND column_name = 'deleted')) then
      -- Rename column deleted to is_deleted
      alter table public.projects
          rename column deleted to is_deleted;
    end if;
  end if;
end;
$$