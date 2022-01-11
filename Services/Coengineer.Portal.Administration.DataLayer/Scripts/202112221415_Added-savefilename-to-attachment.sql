do $$
begin
  -- Add SavedFileName on attachments table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'attachments')) then
    alter table public.attachments
      add column saved_file_name text NULL;
  end if;
end
$$