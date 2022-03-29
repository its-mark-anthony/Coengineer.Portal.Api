do $$
begin

  if ((select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'approval_histories')) and
      (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timesheets'))) then

      -- Delete Approval Histories without any Attached Timesheets (Module Code for Timesheet is 3)
      delete from approval_histories
      where approval_histories.entity_id not in (select id from timesheets) and
          approval_histories.module_code in (select code from modules where name = 'Timesheet');
  end if;

  if ((select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'approval_histories')) and
      (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timeoff_ranges'))) then

      -- Delete Approval Histories without any Attached Timeoffs (Module Code for Timesheet is 4)
      delete from approval_histories
      where approval_histories.entity_id not in (select id from timeoff_ranges) and
            approval_histories.module_code in (select code from modules where name = 'Timeoff');
  end if;
end;
$$