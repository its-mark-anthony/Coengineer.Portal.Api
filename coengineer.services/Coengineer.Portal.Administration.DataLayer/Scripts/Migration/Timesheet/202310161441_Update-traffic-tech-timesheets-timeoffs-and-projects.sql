do $$
declare
  user_record record;
begin
  -- Update Traffic Tech Project tenant and company
  update public.projects
  set tenant_id = 'da77a745-2dcf-418b-add5-c375717e51ce',
      company_id = '284b0dad-8206-4ebc-a252-78e409a4f895'
  where name like 'TT%';

  -- Update user's timesheets and timeoffs
  for user_record in (select * from public.users where email like '%traffictech%') loop

    -- Update timesheets
    update public.timesheets
    set tenant_id = 'da77a745-2dcf-418b-add5-c375717e51ce',
        company_id = '284b0dad-8206-4ebc-a252-78e409a4f895'
    where user_id = user_record.id;

    -- Update timeoff_ranges
    update public.timeoff_ranges
    set tenant_id = 'da77a745-2dcf-418b-add5-c375717e51ce',
        company_id = '284b0dad-8206-4ebc-a252-78e409a4f895'
    where user_id = user_record.id;

  end loop;
end
$$