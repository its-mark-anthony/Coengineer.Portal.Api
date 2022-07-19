do $$
begin

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timesheet_entries')) then

     -- Remove seconds found on time_in of entries
     if (select exists(select from timesheet_entries where substring(time_in, 7,2) != '00')) then

       update timesheet_entries
       set time_in = substring(time_in,1,6) || '00'
       where substring(time_in, 7,2) != '00';

     end if;

     -- Remove seconds found on time_out of entries
     if (select exists(select from timesheet_entries where substring(time_out, 7,2) != '00')) then

       update timesheet_entries
       set time_in = substring(time_out,1,6) || '00'
       where substring(time_out, 7,2) != '00';

     end if;
  end if;
end;
$$