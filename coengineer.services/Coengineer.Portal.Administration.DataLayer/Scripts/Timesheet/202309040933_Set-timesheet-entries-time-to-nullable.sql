do $$
begin
  -- set the time_in and time_out to nullable in timesheet entry
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timesheet_entries')) then
    alter table public.timesheet_entries
      alter column time_in drop not null;
    alter table public.timesheet_entries
      alter column time_out drop not null;
  end if;
end
$$