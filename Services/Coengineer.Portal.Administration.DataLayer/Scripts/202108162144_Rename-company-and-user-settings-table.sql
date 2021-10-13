DO $$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'company_setting_categories')) THEN
    IF (EXISTS (SELECT FROM information_schema.table_constraints WHERE table_name = 'company_setting_categories' AND constraint_schema = 'public' AND constraint_name = 'fk_company_setting_categories_companies_company_id')) THEN
      ALTER TABLE public.company_setting_categories
        RENAME CONSTRAINT fk_company_setting_categories_companies_company_id TO fk_company_settings_companies_company_id;
    END IF;

    IF (EXISTS (SELECT FROM information_schema.table_constraints WHERE table_name = 'company_setting_categories' AND constraint_schema = 'public' AND constraint_name = 'pk_company_setting_categories')) THEN
      ALTER INDEX pk_company_setting_categories
        RENAME TO pk_company_settings;
    END IF;
    
    ALTER TABLE public.company_setting_categories
      RENAME TO company_settings;
  END IF;
  
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_setting_categories')) THEN
    IF (EXISTS (SELECT FROM information_schema.table_constraints WHERE table_name = 'user_setting_categories' AND constraint_schema = 'public' AND constraint_name = 'fk_user_setting_categories_users_user_id')) THEN
      ALTER TABLE public.user_setting_categories
        RENAME CONSTRAINT fk_user_setting_categories_users_user_id TO fk_user_settings_users_user_id;
    END IF;
    
    IF (EXISTS (SELECT FROM information_schema.table_constraints WHERE table_name = 'user_setting_categories' AND constraint_schema = 'public' AND constraint_name = 'pk_user_setting_categories')) THEN
      ALTER TABLE public.user_setting_categories
        RENAME CONSTRAINT pk_user_setting_categories TO pk_user_settings;
    END IF;
    
    ALTER TABLE public.user_setting_categories
      RENAME TO user_settings;
  END IF;
END
$$
