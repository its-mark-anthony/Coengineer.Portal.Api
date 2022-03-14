-- Must be executed manually on the database to not expose the connection string access.
-- Must have the DBLINK function extension.  | create extension if not exists dblink;  |
create extension if not exists dblink;
-- Don't forget to adjust the user and admin accordingly
DO
$$
declare
  connection_string text;
begin
  connection_string := 'dbname=portal-timesheet host=<redacted> user=<redacted> password=<redacted>';

  -- Copy Timesheets
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheets')) and
      (select not exists (select from public.timesheets))) then
    insert into public.timesheets
    select * from dblink(connection_string::text, 'select * from public.timesheets')
    as t1(id uuid, user_id uuid, date_from timestamp with time zone, date_to timestamp with time zone, created_on timestamp with time zone, creator_id uuid, created_by text,
          updated_on timestamp with time zone, updater_id uuid, updated_by text);
  end if;

  -- Copy Timesheet Dailies
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheet_dailies')) and
      (select not exists (select from public.timesheet_dailies))) then
    insert into public.timesheet_dailies
    select * from dblink(connection_string::text, 'select * from public.timesheet_dailies')
    as t1(id uuid, timesheet_id uuid, date_entry timestamp with time zone, created_on timestamp with time zone, creator_id uuid, created_by text, updated_on timestamp with time zone,
          updater_id uuid, updated_by text);
  end if;

  -- Copy Timesheet Entries
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheet_entries')) and
      (select not exists (select from public.timesheet_entries))) then
    insert into public.timesheet_entries
    select * from dblink(connection_string::text, 'select * from public.timesheet_entries')
    as t1(id uuid, timesheet_daily_id uuid, time_in text, time_out text, task_id uuid, comment text, created_on timestamp with time zone, creator_id uuid, created_by text,
          updated_on timestamp with time zone, updater_id uuid, updated_by text, billing_type integer);
  end if;

  -- Copy Timeoff Ranges
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timeoff_ranges')) and
      (select not exists (select from public.timeoff_ranges))) then
    insert into public.timeoff_ranges
    select * from dblink(connection_string::text, 'select * from public.timeoff_ranges')
    as t1(id uuid, created_on timestamp with time zone, creator_id uuid, created_by text, updated_on timestamp with time zone, updater_id uuid, updated_by text, start_date timestamp with time zone,
          end_date timestamp with time zone, user_id uuid);
  end if;

  -- Copy Timeoffs
    if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timeoffs')) and
      (select not exists (select from public.timeoffs))) then
    insert into public.timeoffs
    select * from dblink(connection_string::text, 'select * from public.timeoffs')
    as t1(id uuid, type integer, range integer, date_entry timestamp with time zone, comment text, created_on timestamp with time zone, creator_id uuid, created_by text,
          updated_on timestamp with time zone, updater_id uuid, updated_by text,timeoff_range_id uuid);
   end if;
end;
$$
