DO $$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'company_setting_categories')
      AND EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'core_settings')) THEN
    UPDATE    company_setting_categories
    SET       value = 7
    WHERE     core_setting_id IN (SELECT    id
                                  FROM      public.core_settings
                                  WHERE     code = 'company.timesheet.overdue-duration');
  END IF;
END
$$
