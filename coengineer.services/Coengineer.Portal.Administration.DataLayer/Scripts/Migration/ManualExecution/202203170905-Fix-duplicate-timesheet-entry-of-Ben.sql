-- Ben Cosson have duplicated timesheet entry of Jan. 10 due to a previous bug.
-- As measure a manual deletion of the duplicated entry is to be conducted for the user.
-- select * from users where id = '1c3f41e7-850c-44a6-9721-fe8059c23459';
DO
$$
begin
  -- Delete the Timesheet Entry
  if (select exists (select from public.timesheets where id in ('9d869e68-8306-4006-8f35-820d4790eef9','822685f2-3337-4d5d-a8cb-d09ea3a19f90'))) then
    delete from timesheets 
    where user_id = '1c3f41e7-850c-44a6-9721-fe8059c23459'
    and id in ('9d869e68-8306-4006-8f35-820d4790eef9','822685f2-3337-4d5d-a8cb-d09ea3a19f90');
  end if;

  -- Delete the Approval History related
  if (select exists (select from public.approval_histories where entity_id in ('9d869e68-8306-4006-8f35-820d4790eef9','822685f2-3337-4d5d-a8cb-d09ea3a19f90'))) then
    delete from approval_histories
    where entity_id in ('9d869e68-8306-4006-8f35-820d4790eef9','822685f2-3337-4d5d-a8cb-d09ea3a19f90');
  end if;
end;
$$
