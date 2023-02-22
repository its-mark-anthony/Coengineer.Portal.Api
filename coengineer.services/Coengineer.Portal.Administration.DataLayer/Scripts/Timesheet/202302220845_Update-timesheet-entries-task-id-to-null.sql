do $$
begin
  -- Extension for guid empty
  create extension if not exists "uuid-ossp";

  -- add entity parent id on Approval Histories to tell which it is under entity it is.
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timesheet_entries')) then
      -- update timesheet_entries with guid empty to null
      update public.timesheet_entries 
      set task_id = null
      where task_id = uuid_nil();
  end if;

end
$$