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

      -- Update the week 6/27 to 7/01 into 6/26 to 6/30
      update public.timesheets 
      set date_from = date_from - interval '1' day, date_to = date_to - interval '1' day
      where id = '4671741d-9586-4359-9d88-a0cd55cbf9e8';

      update public.timesheet_dailies
      set date_entry = date_entry - interval '1' day
      where id in ('112ad0fb-f271-41c6-ac44-cfea99fb8cd9', '6666d175-f172-4355-bc92-7bb446dcdf7e',
        '8bd6cf62-2121-4fcb-befe-5cb758d07038', 'e95987a4-ea1e-4aa2-8957-b2e709d45fad');

      update public.timesheet_dailies
      set date_entry = date_entry - interval '3' day
      where id in ('09573ace-1e7e-461b-81ac-23857c865dd3');

      -- Set the wrong timesheet (6/20-6/26 into cancelled)
      insert into approval_histories (id, user_id, approver_id, entity_id, entity_status, action_status, comment, target_entity_type, batch_number, created_on, creator_id, created_by, entity_reference_id)
      select gen_random_uuid(), user_id, approver_id, entity_id, 5, 5, 'Wrong data - cancelled', target_entity_type, batch_number, now()::timestamp, creator_id, created_by, entity_reference_id from approval_histories where entity_id = '6f3bbbf0-93f6-462f-afde-c0d31954b581' order by created_on desc limit 1;

  end if;
end;
$$