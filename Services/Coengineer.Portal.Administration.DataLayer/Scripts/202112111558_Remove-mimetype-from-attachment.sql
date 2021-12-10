do $$
begin
  -- Remove mimetype from attachments
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'attachments')) then
    alter table public.attachments
      drop column mime_type;
  end if;
end
$$