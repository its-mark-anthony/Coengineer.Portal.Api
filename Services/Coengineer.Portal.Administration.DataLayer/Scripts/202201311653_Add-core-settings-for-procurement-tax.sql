do $$
begin
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'core_setting_categories')) and
      (select not exists (select from public.core_setting_categories where entity_type = 6 and name = 'Procurement Settings'))) then

    insert into public.core_setting_categories (id, entity_type, name, description, display_order, created_on)
    values (gen_random_uuid(), 6, 'Procurement Settings', 'Settings related to procurement', 2, now()::timestamp);

  end if;

  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'core_setting_categories')) and
      (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'core_settings')) and
      (select not exists (select from core_settings where code = 'company.procurement.default_tax_percentage'))) then

    insert into public.core_settings (id, core_setting_category_id, display_order, code, name, description, type, created_on)
    select      gen_random_uuid() as id,
                sc.id as core_setting_category_id,
                d.display_order,
                d.code,
                d.name,
                d.description,
                d.type,
                now()::timestamp as created_on
    from (      select    1 display_order,
                          'company.procurement.default_tax_percentage' code,
                          'Procurement Default Tax Percentage' as name,
                          'Default Tax Percentage applied to Procurement' description,
                          10 as type) as d
    cross join  public.core_setting_categories sc
    where       sc.entity_type = 6 and sc.name = 'Procurement Settings';

  end if;

  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'company_settings')) and
  (select not exists (select from company_settings where core_setting_id in
                     (select id from core_settings where code = 'company.procurement.default_tax_percentage')))) then

    insert into company_settings (id, company_id, core_setting_id, created_on, value)
    select gen_random_uuid() as id, company.id as company_id, core.id as core_setting_id, now()::timestamp as created_on, 0 as value
    from (select * from companies where name = 'Coengineer') as company
    cross join core_settings core where core.code = 'company.procurement.default_tax_percentage';

  end if;
end;
$$