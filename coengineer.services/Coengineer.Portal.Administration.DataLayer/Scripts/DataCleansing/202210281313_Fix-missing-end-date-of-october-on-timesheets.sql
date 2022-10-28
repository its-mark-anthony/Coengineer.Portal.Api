do $$
declare
  timesheet record;
  daily record;
begin
    SET TIME ZONE 'UTC'; -- needed to apply when you are checking dates

    if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheets')) and
      (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheet_dailies'))) then
    for timesheet in (select * from public.timesheets 
                      where extract(day from date_from) = 24 and extract(month from date_from) = 10 and extract(year from date_from) = 2022
                      and extract(day from date_to) = 30 and extract(month from date_to) = 10 and extract(year from date_to) = 2022) loop

      if (select not exists(select from timesheet_dailies where timesheet_id = timesheet.id and extract(day from date_entry) = 31 
                            and extract(month from date_entry) = 10 and extract(year from date_entry) = 2022)) then
                            
        select * from timesheet_dailies
        into daily
        where timesheet_id = timesheet.id and extract(day from date_entry) = 30 and extract(month from date_entry) = 10 and extract(year from date_entry) = 2022;
          
        insert into timesheet_dailies(id, timesheet_id, date_entry, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
        values (gen_random_uuid(), daily.timesheet_id, (daily.date_entry + interval '1' day), daily.created_on, daily.creator_id, daily.created_by, daily.updated_on, daily.updater_id, daily.updated_by);

      end if;

      update public.timesheets
        set date_to = date_to + interval '1' day
      where id = timesheet.id;

    end loop;
  end if;
end;
$$