do $$
begin
  set time zone 'utc'; -- needed to apply when you are checking dates

  -- Update timesheet entries to latest project for this year 2024, applied to developers only
  -- old task_id = '1de4725c-9bf7-4d04-a9f4-163d75f7de57' Section 4 - Research & Development (old)
  -- new task_id = '8f6273b3-fbb2-4061-9a6f-126f45846a65'  02-02 Delivery - Development (new)

  update public.timesheet_entries orig
    set task_id = '8f6273b3-fbb2-4061-9a6f-126f45846a65'
  from public.timesheets as t
  left join public.timesheet_dailies as td on t.id = td.timesheet_id
  left join public.timesheet_entries as te on td.id = te.timesheet_daily_id
  left join public.users as u on u.id = t.user_id
  where t.user_id in (select id from public.users where email in ('arrian.pascual@coengineer.com.au','nina.nogot@coengineer.com.au','jam.payumo@coengineer.com.au'))
  and extract(day from t.date_from) >= 1 and extract(month from t.date_from) >= 1 and extract(year from t.date_from) >= 2024
  and orig.id = te.id and orig.task_id = '1de4725c-9bf7-4d04-a9f4-163d75f7de57';

end;
$$