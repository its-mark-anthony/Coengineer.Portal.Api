do $$
declare
  report_filter_group record;
begin
  -- Update report_filters table
    if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_filters')) then
    -- Add report_id column in report_filters
    alter table public.report_filters
      add column report_id uuid null;

    alter table public.report_filters
      add constraint fk_reports
        foreign key (report_id)
          references public.reports(id) match simple
            on update no action
            on delete cascade;
  end if;

  -- Remove report_filter_groups table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_filter_groups')) then
    -- Populate report_filters based on filter_group_id
    for report_filter_group in (select * from public.report_filter_groups) loop
      update public.report_filters set report_id = report_filter_group.report_id
        where report_filters.report_filter_group_id = report_filter_group.id;
    end loop;

    alter table public.report_filters
      drop constraint fk_report_filter_groups;

    alter table public.report_filters
      drop column report_filter_group_id;

    drop table public.report_filter_groups;
  end if;
end
$$
