do $$
declare
  module record;
begin
  -- Configure reports table and data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'reports')) then
    -- Add new columns
    alter table public.reports
      add column entity_type integer not null default 0;

    -- Update the reports based on module provided
    for module in (select * from public.modules) loop
      update public.reports set entity_type = module.code where module_id = module.id;
    end loop;

    -- Remove unecessary columns
    alter table public.reports
      drop constraint fk_reports_module_templates_module_template_id;

    alter table public.reports
      drop column module_template_id;

    alter table public.reports
      drop constraint fk_reports_modules_module_id;

    alter table public.reports
      drop column module_id;

    alter table public.reports
      drop constraint fk_reports_users_user_id;

    alter table public.reports
      drop column user_id;
  end if;

  -- Configure report_filter_groups
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_filter_column_groups')) then
    alter table public.report_filter_column_groups
      rename column type to group_type;

    alter table public.report_filter_column_groups
      rename constraint fk_report_filter_column_groups_reports_report_id to fk_reports;

    alter table public.report_filter_column_groups
      rename constraint pk_report_filter_column_groups to pk_report_filter_groups;

    alter table public.report_filter_column_groups
      rename to report_filter_groups;
  end if;

  -- Configure report_filters
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_filters')) then
    alter table public.report_filters
      add column display_name text;

    alter table public.report_filters
      add column data_type integer not null default 0;

    alter table public.report_filters
      rename constraint fk_report_fltrs_report_fltr_col_grps_report_fltr_grp_id to fk_report_filter_groups;

    alter table public.report_filters
      drop constraint fk_report_filters_columns_column_id;

    alter table public.report_filters
      drop column column_id;

  end if;

  -- Configure report_columns
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_columns')) then
    alter table public.report_columns
      add column display_name text;

    alter table public.report_columns
      add column data_type integer not null default 0;

    alter table public.report_columns
      rename column operator to data_operator;

    alter table public.report_columns
      drop constraint fk_report_columns_columns_column_id;

    alter table public.report_columns
      drop column column_id;

    alter table public.report_columns
      rename constraint fk_report_columns_reports_report_id to fk_reports;
  end if;

  -- Configure report_row_groups
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_row_groups')) then
    alter table public.report_row_groups
      rename constraint fk_report_row_groups_report_columns_report_column_id to fk_report_columns;

    alter table public.report_row_groups
      rename constraint fk_report_row_groups_reports_report_id to fk_reports;
  end if;
end
$$
