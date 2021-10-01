do $$
declare
  module record;
begin
  -- Delete module_templates
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'module_templates')) then
    drop table public.module_template_filters;
    drop table public.module_template_columns;
    drop table public.module_template_filter_groups;
    drop table public.module_template_column_groups;
    drop table public.module_templates;
  end if;
end
$$
