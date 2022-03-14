do $$
begin
  -- Update report_filters
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_filters')) then
    update report_filters set display_name = 'Entry Date'
      where display_name = 'Date Entry';
  end if;

  -- Update report_columns
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_columns')) then
    update report_columns set display_name = 'Entry Date'
      where display_name = 'Date Entry';
  end if;
end;
$$
