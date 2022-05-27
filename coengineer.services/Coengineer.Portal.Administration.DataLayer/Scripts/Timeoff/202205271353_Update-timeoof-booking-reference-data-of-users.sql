do $$
declare
  user_record record;
  timeoff_count integer;
  timeoffrange_record record;
begin
  -- remove reference column to timeoff_ranges timeoffs
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timeoffs')) then
    alter table public.timeoffs
      drop column if exists reference;
  end if;

  for user_record in (select id from users where is_active = true) loop
    timeoff_count := 0;

    for timeoffrange_record in (select * from timeoff_ranges where user_id = user_record.id order by created_on, start_date) loop
	  timeoff_count := timeoff_count + 1;
	  
      update public.timeoff_ranges
        set reference = 'TOFFBKNG-' || timeoff_count
      where id = timeoffrange_record.id;
    end loop;
  end loop;
end;
$$;