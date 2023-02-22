do $$
begin
  -- set the task id to nullable in timesheet entry
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timesheet_entries')) then
    alter table public.timesheet_entries
      alter column task_id drop not null;
  end if;
end
$$