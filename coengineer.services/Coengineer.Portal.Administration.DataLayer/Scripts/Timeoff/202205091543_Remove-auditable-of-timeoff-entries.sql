do $$
begin
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timeoffs')) then
    alter table public.timeoffs
      drop column if exists created_on,
      drop column if exists creator_id,
      drop column if exists created_by,
      drop column if exists updated_on,
      drop column if exists updater_id,
      drop column if exists updated_by;
  end if;
end;
$$