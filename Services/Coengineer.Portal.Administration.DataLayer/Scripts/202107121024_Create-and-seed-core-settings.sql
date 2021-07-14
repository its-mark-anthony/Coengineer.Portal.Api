DO $$
BEGIN
  IF (SELECT NOT EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'core_setting_categories')) THEN
    CREATE TABLE public.core_setting_categories (
      id uuid NOT NULL,
      created_on timestamp with time zone NOT NULL,
      creator_id uuid,
      created_by text COLLATE pg_catalog."default",
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text COLLATE pg_catalog."default",
      entity_type integer NOT NULL,
      name text COLLATE pg_catalog."default",
      description text COLLATE pg_catalog."default",
      display_order integer NOT NULL,
      CONSTRAINT pk_core_setting_categories PRIMARY KEY (id)
    )
    TABLESPACE pg_default;
    
    INSERT INTO public.core_setting_categories (id, entity_type, name, description, display_order, created_on)
    VALUES (gen_random_uuid(), 6, 'Timesheet Settings', 'Settings related to timesheet entry', 1, now()::timestamp);

    INSERT INTO public.core_setting_categories (id, entity_type, name, description, display_order, created_on)
    VALUES (gen_random_uuid(), 5, 'Email Notification', 'Settings to turn on or off email notifications', 1, now()::timestamp);
  END IF;

  IF (SELECT NOT EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'core_settings')) THEN
    CREATE TABLE public.core_settings (
      id uuid NOT NULL,
      created_on timestamp with time zone NOT NULL,
      creator_id uuid,
      created_by text COLLATE pg_catalog."default",
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text COLLATE pg_catalog."default",
      core_setting_category_id uuid NOT NULL,
      display_order integer NOT NULL,
      code text COLLATE pg_catalog."default",
      name text COLLATE pg_catalog."default",
      description text COLLATE pg_catalog."default",
      type integer NOT NULL,
      CONSTRAINT pk_core_settings PRIMARY KEY (id),
      CONSTRAINT fk_cor_setngs_cor_setng_ctgries_cor_setng_ctgry_id FOREIGN KEY (core_setting_category_id)
          REFERENCES public.core_setting_categories (id) MATCH SIMPLE
          ON UPDATE NO ACTION
          ON DELETE CASCADE
    )
    TABLESPACE pg_default;
    
    CREATE INDEX ix_core_settings_core_setting_category_id
      ON public.core_settings USING btree
      (core_setting_category_id ASC NULLS LAST)
      TABLESPACE pg_default;

    INSERT INTO public.core_settings (id, core_setting_category_id, display_order, code, name, description, type, created_on)
    SELECT      gen_random_uuid() AS id,
                sc.id AS core_setting_category_id,
                d.display_order,
                d.code,
                d.name,
                d.description,
                d.type,
                now()::timestamp AS created_on
    FROM (      SELECT    1 display_order,
                          'company.timesheet.overdue-status' code,
                          'Timesheet Overdue Offset Days' AS name,
                          'Offset days past the timesheet week to consider a timesheet as overdued' description,
                          2 AS type
                UNION ALL
                SELECT    2 display_order,
                          'company.timesheet.week-sunday-start' code,
                          'Start Week as Sunday' AS name,
                          'Sets Sunday as the first day of the week' description,
                          7 AS type
                UNION ALL
                SELECT    3 display_order,
                          'company.timesheet.24h-format' code,
                          'Use 24 Hours Format' AS name,
                          'Uses 24 hours format' description,
                          7 AS type
                UNION ALL
                SELECT    4 display_order,
                          'company.timesheet.incomplete-time-warning' code,
                          'Incomplete Timesheet Total Hours Warning' AS name,
                          'Warns user when submitting a timesheet with less that the required total hours per week' description,
                          7 AS type
                UNION ALL
                SELECT    5 display_order,
                          'company.timesheet.overdue-duration' code,
                          'Timesheet Overdue Checking Duration (Days)' AS name,
                          'Change Timesheet Overdue Checking Duration in Days' description,
                          2 AS type) AS d
    CROSS JOIN  public.core_setting_categories sc
    WHERE       sc.entity_type = 6 AND sc.name = 'Timesheet Settings';
    
    INSERT INTO public.core_settings (id, core_setting_category_id, display_order, code, name, description, type, created_on)
    SELECT      gen_random_uuid() AS id,
                sc.id AS core_setting_category_id,
                d.display_order,
                d.code,
                d.name,
                d.description,
                d.type,
                now()::timestamp AS created_on
    FROM (      SELECT  1 display_order,
                        'user.notification-email.timesheet' code,
                        'Timesheet Notification' AS name,
                        'Receive notification on your registered email when timesheet is overdued' description,
                        7 AS type
                UNION ALL
                SELECT  2 display_order,
                        'user.notification-email.timeoff' code,
                        'Timeoff Notification' AS name,
                        'Receive notification on your registered email when timeoff is approved/rejected' description,
                        7 AS type) AS d
    CROSS JOIN  public.core_setting_categories sc
    WHERE       sc.entity_type = 5 AND sc.name = 'Email Notification';
  END IF;

  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'settings')) THEN
    ALTER TABLE public.settings
      DROP CONSTRAINT IF EXISTS fk_settings_setting_categories_setting_category_id;
    DROP TABLE public.settings;
  END IF;

  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'setting_categories')) THEN
    ALTER TABLE public.user_setting_categories
      DROP CONSTRAINT IF EXISTS fk_user_setting_ctgrs_setting_ctgrs_setting_ctgr_id;

    ALTER TABLE public.company_setting_categories
      DROP CONSTRAINT IF EXISTS fk_comp_setting_ctgrs_setting_ctgrs_setting_ctgr_id;
   
    DROP TABLE public.setting_categories;
  END IF;
  
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_setting_categories')) THEN
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'user_setting_categories' AND column_name = 'setting_category_id')) THEN
      ALTER TABLE public.user_setting_categories
        RENAME COLUMN setting_category_id TO core_setting_id;
    END IF;
    
    IF (SELECT NOT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name ='user_setting_categories' AND column_name = 'value')) THEN
      ALTER TABLE public.user_setting_categories
        ADD COLUMN value text;
    END IF;
    
    DROP INDEX IF EXISTS ix_user_setting_categories_setting_category_id;
  END IF;
  
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'company_setting_categories')) THEN
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'company_setting_categories' AND column_name = 'setting_category_id')) THEN
      ALTER TABLE public.company_setting_categories
        RENAME COLUMN setting_category_id TO core_setting_id;
    END IF;
    
    IF (SELECT NOT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'company_setting_categories' AND column_name ='value')) THEN
      ALTER TABLE public.company_setting_categories
        ADD COLUMN value text;
    END IF;
    
    DROP INDEX IF EXISTS ix_company_setting_categories_setting_category_id;
  END IF;
  
  IF (EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_setting_categories')
    AND NOT EXISTS(SELECT FROM public.user_setting_categories)) THEN
      INSERT INTO public.user_setting_categories(id, user_id, core_setting_id, created_on, value)
      SELECT      gen_random_uuid() AS id,
                  u.id AS user_id,
                  cs.id AS core_setting_id,
                  now()::timestamp without time zone AS created_on,
                  CASE  WHEN cs.type = 1 THEN ''      -- String
                        WHEN cs.type = 2 THEN '0'     -- Numeric
                        WHEN cs.type = 7 THEN 'False' -- Boolean
                        ELSE '' END AS value
      FROM        public.users AS u
      CROSS JOIN (  SELECT      stng.*
                    FROM        core_setting_categories AS cat
                    INNER JOIN  core_settings AS stng
                      ON stng.core_setting_category_id = cat.id
                    WHERE       cat.entity_type = 5 ) AS cs
      WHERE       u.Id NOT IN (SELECT DISTINCT u2.id FROM user_setting_categories AS u2);
  END IF;
  
  IF (EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'company_setting_categories')
    AND NOT EXISTS(SELECT FROM public.company_setting_categories)) THEN
      DELETE FROM public.companies WHERE name IS NULL;

      INSERT INTO public.company_setting_categories(id, company_id, core_setting_id, created_on, value)
      SELECT      gen_random_uuid() AS id,
                  cmp.id AS company_id,
                  cs.id AS core_setting_id,
                  now()::timestamp without time zone AS created_on,
                  CASE  WHEN cs.type = 1 THEN ''      -- String
                        WHEN cs.type = 2 THEN '0'     -- Numeric
                        WHEN cs.type = 7 THEN 'False' -- Boolean
                        ELSE '' END AS value
      FROM        public.companies AS cmp
      CROSS JOIN (  SELECT      stng.*
                    FROM        core_setting_categories AS cat
                    INNER JOIN  core_settings AS stng
                      ON stng.core_setting_category_id = cat.id
                    WHERE       cat.entity_type = 6 ) AS cs
      WHERE       cmp.Id NOT IN (SELECT DISTINCT u2.id FROM company_setting_categories AS u2);
  END IF;
END
$$
