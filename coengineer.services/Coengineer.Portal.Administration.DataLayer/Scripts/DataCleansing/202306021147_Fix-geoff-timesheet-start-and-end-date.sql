do $$
declare
  target_user record;
  target_timesheet record;
  target_daily record;
begin
    SET TIME ZONE 'UTC'; -- needed to apply when you are checking dates

    if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheets')) and
      (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheet_dailies'))) then

      -- Obtain geoff timesheets
      select * from public.users into target_user where email = 'geoff.korfin@traffictechits.com';

      for target_timesheet in (select * from public.timesheets where user_id = target_user.id) loop

        -- set back to one day
        update public.timesheets
        set date_from = date_from + interval '1' day,
            date_to = date_to + interval '1' day
        where id = target_timesheet.id;

        -- Obtain sunday timesheet_daily
        select * from public.timesheet_dailies into target_daily where timesheet_id = target_timesheet.id order by date_entry limit 1;

        -- moved the Sunday to next Sunday
        update public.timesheet_dailies
        set date_entry = date_entry + interval '7' day
        where id = target_daily.id;

      end loop;
  end if;
end;
$$