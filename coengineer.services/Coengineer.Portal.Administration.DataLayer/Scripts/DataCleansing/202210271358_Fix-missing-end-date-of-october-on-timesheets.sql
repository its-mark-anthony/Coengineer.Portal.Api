do $$
declare
  timesheet record;
  daily record;
begin
    if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheets')) and
      (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'timesheet_dailies'))) then
    for timesheet in (select * from public.timesheets where date_from::text like  '2022-10-23%' and date_to::text like '2022-10-29%') loop

      if (select not exists(select from timesheet_dailies where timesheet_id = timesheet.id and date_entry::text like '2022-10-30%')) then
        select * from timesheet_dailies
        into daily
        where timesheet_id = timesheet.id and date_entry::text like '2022-10-29%';
          
        insert into timesheet_dailies(id, timesheet_id, date_entry, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
        values (gen_random_uuid(), daily.timesheet_id, (daily.date_entry + interval '1' day), daily.created_on, daily.creator_id, daily.created_by, daily.updated_on, daily.updater_id, daily.updated_by);

      end if;

      update public.timesheets
        set date_to =date_to + interval '1' day
      where id = timesheet.id;

    end loop;
  end if;
end;
$$