do $$
begin
  if ((select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'company_settings')) and
  (select exists (select from company_settings where core_setting_id in (select id from core_settings where code = 'company.procurement.default_tax_percentage')))) then

    -- Update default value settings of Tax Percentage for procurement to 10%
    update company_settings
    set value = 10
    where core_setting_id in (select id from core_settings where code = 'company.procurement.default_tax_percentage')
    and company_id in (select id from companies where name = 'Coengineer');

  end if;
end;
$$
