do $$
begin

  -- add requestor_emails to procurements
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then
    if (select not exists(select from information_schema.columns where table_schema = 'public' and table_name = 'timeoff_ranges' and column_name='requestor_emails')) then

      alter table public.procurements add column requestor_emails text;

    end if;
  end if;
end
$$