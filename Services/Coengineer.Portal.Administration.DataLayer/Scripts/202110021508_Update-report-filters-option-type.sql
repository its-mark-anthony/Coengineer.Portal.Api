do $$
declare
begin
  -- Update report_filters table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_filters')) then
    update report_filters set data_type = 6 where field_name in ('UserIds', 'ProjectIds', 'Types', 'TaskIds');
  end if;
end
$$
