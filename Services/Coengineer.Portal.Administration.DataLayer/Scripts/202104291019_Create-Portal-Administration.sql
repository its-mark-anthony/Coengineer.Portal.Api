DO $$
BEGIN
  IF (NOT EXISTS(SELECT FROM pg_extension WHERE extname = 'pgcrypto')) THEN
    CREATE EXTENSION pgcrypto;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'ef_migration_history')) THEN
    CREATE TABLE public.ef_migration_history
    (
        migration_id character varying(150) COLLATE pg_catalog."default" NOT NULL,
        product_version character varying(32) COLLATE pg_catalog."default" NOT NULL,
        CONSTRAINT pk_ef_migration_history PRIMARY KEY (migration_id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.ef_migration_history
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM pg_class WHERE relname = 'schemaversions_schemaversionsid_seq')) THEN
    CREATE SEQUENCE public.schemaversions_schemaversionsid_seq
        INCREMENT 1
        START 1
        MINVALUE 1
        MAXVALUE 2147483647
        CACHE 1;

    ALTER SEQUENCE public.schemaversions_schemaversionsid_seq
        OWNER TO ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'schemaversions')) THEN
    CREATE TABLE public.schemaversions
    (
        schemaversionsid integer NOT NULL DEFAULT nextval('schemaversions_schemaversionsid_seq'::regclass),
        scriptname character varying(255) COLLATE pg_catalog."default" NOT NULL,
        applied timestamp without time zone NOT NULL,
        CONSTRAINT pk_schemaversions_id PRIMARY KEY (schemaversionsid)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.schemaversions
    OWNER to ceadmin;
  ELSEIF (SELECT EXISTS(SELECT FROM information_schema.constraint_column_usage WHERE table_name = 'schemaversions' and constraint_name = 'PK_schemaversions_Id')) THEN
    ALTER TABLE public.schemaversions
    DROP CONSTRAINT "PK_schemaversions_Id";
  
    ALTER TABLE public.schemaversions
    ADD CONSTRAINT pk_schemaversions_id PRIMARY KEY (schemaversionsid);
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'approval_histories')) THEN
    CREATE TABLE public.approval_histories
    (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        approver_id uuid,
        entity_id uuid NOT NULL,
        entity_status integer NOT NULL,
        action_status integer NOT NULL,
        approved_on timestamp with time zone NOT NULL,
        comment text COLLATE pg_catalog."default",
        module_code integer NOT NULL,
        batch_number integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_approval_histories PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.approval_histories
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'approval_paths')) THEN
    CREATE TABLE public.approval_paths
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_approval_paths PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.approval_paths
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'columns')) THEN
    CREATE TABLE public.columns
    (
        id uuid NOT NULL,
        field text COLLATE pg_catalog."default",
        name text COLLATE pg_catalog."default",
        type integer NOT NULL,
        entity_type integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_columns PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.columns
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'companies')) THEN
    CREATE TABLE public.companies
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_companies PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.companies
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'departments')) THEN
    CREATE TABLE public.departments
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        type integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_departments PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.departments
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'modules')) THEN
    CREATE TABLE public.modules
    (
        id uuid NOT NULL,
        code integer NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_modules PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.modules
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'permissions')) THEN
    CREATE TABLE public.permissions
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        code integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_permissions PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.permissions
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'positions')) THEN
    CREATE TABLE public.positions
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        type integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_positions PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.positions
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'roles')) THEN
    CREATE TABLE public.roles
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        is_system_admin boolean NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_roles PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.roles
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'setting_categories')) THEN
    CREATE TABLE public.setting_categories
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        display_order integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_setting_categories PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.setting_categories
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'users')) THEN
    CREATE TABLE public.users
    (
        id uuid NOT NULL,
        employee_id text COLLATE pg_catalog."default",
        first_name text COLLATE pg_catalog."default",
        middle_name text COLLATE pg_catalog."default",
        last_name text COLLATE pg_catalog."default",
        email text COLLATE pg_catalog."default",
        mobile_phone text COLLATE pg_catalog."default",
        time_zone text COLLATE pg_catalog."default",
        status integer NOT NULL,
        last_login_on timestamp with time zone,
        company_id uuid,
        department_id uuid,
        position_id uuid,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_users PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.users
        OWNER to ceadmin;

    CREATE INDEX ix_users_company_id
        ON public.users USING btree
        (company_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_users_department_id
        ON public.users USING btree
        (department_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_users_position_id
        ON public.users USING btree
        (position_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'approvers')) THEN
    CREATE TABLE public.approvers
    (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_approvers PRIMARY KEY (id),
        CONSTRAINT fk_approvers_users_user_id FOREIGN KEY (user_id)
            REFERENCES public.users (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.approvers
        OWNER to ceadmin;

    CREATE UNIQUE INDEX ix_approvers_user_id
        ON public.approvers USING btree
        (user_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'company_departments')) THEN
    CREATE TABLE public.company_departments
    (
        company_id uuid NOT NULL,
        department_id uuid NOT NULL,
        id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_company_departments PRIMARY KEY (company_id, department_id),
        CONSTRAINT fk_company_departments_companies_company_id FOREIGN KEY (company_id)
            REFERENCES public.companies (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_company_departments_departments_department_id FOREIGN KEY (department_id)
            REFERENCES public.departments (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION
    )

    TABLESPACE pg_default;

    ALTER TABLE public.company_departments
        OWNER to ceadmin;

    CREATE INDEX ix_company_departments_department_id
        ON public.company_departments USING btree
        (department_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'company_positions')) THEN
    CREATE TABLE public.company_positions
    (
        company_id uuid NOT NULL,
        position_id uuid NOT NULL,
        id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_company_positions PRIMARY KEY (company_id, position_id),
        CONSTRAINT fk_company_positions_companies_company_id FOREIGN KEY (company_id)
            REFERENCES public.companies (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE RESTRICT,
        CONSTRAINT fk_company_positions_positions_position_id FOREIGN KEY (position_id)
            REFERENCES public.positions (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE RESTRICT
    )

    TABLESPACE pg_default;

    ALTER TABLE public.company_positions
        OWNER to ceadmin;

    CREATE INDEX ix_company_positions_position_id
        ON public.company_positions USING btree
        (position_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'company_setting_categories')) THEN
    CREATE TABLE public.company_setting_categories
    (
        id uuid NOT NULL,
        company_id uuid NOT NULL,
        setting_category_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_company_setting_categories PRIMARY KEY (id),
        CONSTRAINT fk_company_setting_categories_companies_company_id FOREIGN KEY (company_id)
            REFERENCES public.companies (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE,
        CONSTRAINT fk_comp_setting_ctgrs_setting_ctgrs_setting_ctgr_id FOREIGN KEY (setting_category_id)
            REFERENCES public.setting_categories (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.company_setting_categories
        OWNER to ceadmin;

    CREATE INDEX ix_company_setting_categories_company_id
        ON public.company_setting_categories USING btree
        (company_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE UNIQUE INDEX ix_company_setting_categories_setting_category_id
        ON public.company_setting_categories USING btree
        (setting_category_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'jobs')) THEN
    CREATE TABLE public.jobs
    (
        id uuid NOT NULL,
        resource_id uuid NULL,
        resource_object text COLLATE pg_catalog."default",
        title text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        information text COLLATE pg_catalog."default",
        type integer NOT NULL,
        status integer NOT NULL,
        reference_object text COLLATE pg_catalog."default",
        start_date timestamp with time zone NOT NULL,
        end_date timestamp with time zone NOT NULL,
        company_id uuid,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_jobs PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.jobs
        OWNER to ceadmin;

    CREATE INDEX ix_jobs_company_id
        ON public.jobs USING btree
        (company_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_templates')) THEN
    CREATE TABLE public.module_templates
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        module_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_module_templates PRIMARY KEY (id),
        CONSTRAINT fk_module_templates_modules_module_id FOREIGN KEY (module_id)
            REFERENCES public.modules (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.module_templates
        OWNER to ceadmin;

    CREATE INDEX ix_module_templates_module_id
        ON public.module_templates USING btree
        (module_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'project_managers')) THEN
    CREATE TABLE public.project_managers
    (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_project_managers PRIMARY KEY (id),
        CONSTRAINT fk_project_managers_users_user_id FOREIGN KEY (user_id)
            REFERENCES public.users (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.project_managers
        OWNER to ceadmin;

    CREATE UNIQUE INDEX ix_project_managers_user_id
        ON public.project_managers USING btree
        (user_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'reports')) THEN
    CREATE TABLE public.reports
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        user_id uuid NOT NULL,
        module_id uuid NOT NULL,
        module_template_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_reports PRIMARY KEY (id),
        CONSTRAINT fk_reports_module_templates_module_template_id FOREIGN KEY (module_template_id)
            REFERENCES public.module_templates (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_reports_modules_module_id FOREIGN KEY (module_id)
            REFERENCES public.modules (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE,
        CONSTRAINT fk_reports_users_user_id FOREIGN KEY (user_id)
            REFERENCES public.users (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.reports
        OWNER to ceadmin;

    CREATE INDEX ix_reports_module_id
        ON public.reports USING btree
        (module_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_reports_module_template_id
        ON public.reports USING btree
        (module_template_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_reports_user_id
        ON public.reports USING btree
        (user_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'role_permissions')) THEN
    CREATE TABLE public.role_permissions
    (
        role_id uuid NOT NULL,
        permission_id uuid NOT NULL,
        id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_role_permissions PRIMARY KEY (role_id, permission_id),
        CONSTRAINT fk_role_permissions_permissions_permission_id FOREIGN KEY (permission_id)
            REFERENCES public.permissions (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE RESTRICT,
        CONSTRAINT fk_role_permissions_roles_role_id FOREIGN KEY (role_id)
            REFERENCES public.roles (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE RESTRICT
    )

    TABLESPACE pg_default;

    ALTER TABLE public.role_permissions
        OWNER to ceadmin;

    CREATE INDEX ix_role_permissions_permission_id
        ON public.role_permissions USING btree
        (permission_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'settings')) THEN
    CREATE TABLE public.settings
    (
        id uuid NOT NULL,
        setting_category_id uuid NOT NULL,
        display_order integer NOT NULL,
        code text COLLATE pg_catalog."default",
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        type integer NOT NULL,
        value text COLLATE pg_catalog."default",
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_settings PRIMARY KEY (id),
        CONSTRAINT fk_settings_setting_categories_setting_category_id FOREIGN KEY (setting_category_id)
            REFERENCES public.setting_categories (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.settings
        OWNER to ceadmin;

    CREATE INDEX ix_settings_setting_category_id
        ON public.settings USING btree
        (setting_category_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_module_approval_paths')) THEN
    CREATE TABLE public.user_module_approval_paths
    (
        id uuid NOT NULL,
        approval_path_id uuid NOT NULL,
        user_id uuid NOT NULL,
        module_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_user_module_approval_paths PRIMARY KEY (id),
        CONSTRAINT fk_user_module_approval_paths_approval_paths_approval_path_id FOREIGN KEY (approval_path_id)
            REFERENCES public.approval_paths (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE,
        CONSTRAINT fk_user_module_approval_paths_modules_module_id FOREIGN KEY (module_id)
            REFERENCES public.modules (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE,
        CONSTRAINT fk_user_module_approval_paths_users_user_id FOREIGN KEY (user_id)
            REFERENCES public.users (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.user_module_approval_paths
        OWNER to ceadmin;

    CREATE INDEX ix_user_module_approval_paths_approval_path_id
        ON public.user_module_approval_paths USING btree
        (approval_path_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_user_module_approval_paths_module_id
        ON public.user_module_approval_paths USING btree
        (module_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_user_module_approval_paths_user_id
        ON public.user_module_approval_paths USING btree
        (user_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_project_managers')) THEN
    CREATE TABLE public.user_project_managers
    (
        id uuid NOT NULL,
        project_manager_id uuid NOT NULL,
        project_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_user_project_managers PRIMARY KEY (id),
        CONSTRAINT fk_user_project_managers_project_managers_project_manager_id FOREIGN KEY (project_manager_id)
            REFERENCES public.project_managers (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.user_project_managers
        OWNER to ceadmin;

    CREATE INDEX ix_user_project_managers_project_manager_id
        ON public.user_project_managers USING btree
        (project_manager_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_projects')) THEN
    CREATE TABLE public.user_projects
    (
        user_id uuid NOT NULL,
        project_id uuid NOT NULL,
        id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_user_projects PRIMARY KEY (user_id, project_id),
        CONSTRAINT fk_user_projects_users_user_id FOREIGN KEY (user_id)
            REFERENCES public.users (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION
    )

    TABLESPACE pg_default;

    ALTER TABLE public.user_projects
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_roles')) THEN
    CREATE TABLE public.user_roles
    (
        user_id uuid NOT NULL,
        role_id uuid NOT NULL,
        id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_user_roles PRIMARY KEY (user_id, role_id),
        CONSTRAINT fk_user_roles_roles_role_id FOREIGN KEY (role_id)
            REFERENCES public.roles (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_user_roles_users_user_id FOREIGN KEY (user_id)
            REFERENCES public.users (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION
    )

    TABLESPACE pg_default;

    ALTER TABLE public.user_roles
        OWNER to ceadmin;

    CREATE INDEX ix_user_roles_role_id
        ON public.user_roles USING btree
        (role_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'user_setting_categories')) THEN
    CREATE TABLE public.user_setting_categories
    (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        setting_category_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_user_setting_categories PRIMARY KEY (id),
        CONSTRAINT fk_user_setting_ctgrs_setting_ctgrs_setting_ctgr_id FOREIGN KEY (setting_category_id)
            REFERENCES public.setting_categories (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE,
        CONSTRAINT fk_user_setting_categories_users_user_id FOREIGN KEY (user_id)
            REFERENCES public.users (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.user_setting_categories
        OWNER to ceadmin;

    CREATE UNIQUE INDEX ix_user_setting_categories_setting_category_id
        ON public.user_setting_categories USING btree
        (setting_category_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_user_setting_categories_user_id
        ON public.user_setting_categories USING btree
        (user_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'approval_path_items')) THEN
    CREATE TABLE public.approval_path_items
    (
        id uuid NOT NULL,
        approval_path_id uuid NOT NULL,
        approver_id uuid NOT NULL,
        approval_order_number integer NOT NULL,
        status integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_approval_path_items PRIMARY KEY (id),
        CONSTRAINT fk_approval_path_items_approval_paths_approval_path_id FOREIGN KEY (approval_path_id)
            REFERENCES public.approval_paths (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE,
        CONSTRAINT fk_approval_path_items_approvers_approver_id FOREIGN KEY (approver_id)
            REFERENCES public.approvers (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.approval_path_items
        OWNER to ceadmin;

    CREATE INDEX ix_approval_path_items_approval_path_id
        ON public.approval_path_items USING btree
        (approval_path_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_approval_path_items_approver_id
        ON public.approval_path_items USING btree
        (approver_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_template_column_groups')) THEN
    CREATE TABLE public.module_template_column_groups
    (
        id uuid NOT NULL,
        module_template_id uuid NOT NULL,
        display_order integer NOT NULL,
        name text COLLATE pg_catalog."default",
        type integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_module_template_column_groups PRIMARY KEY (id),
        CONSTRAINT fk_module_tmplt_column_grps_module_tmplts_module_tmplt_id FOREIGN KEY (module_template_id)
            REFERENCES public.module_templates (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.module_template_column_groups
        OWNER to ceadmin;

    CREATE INDEX ix_module_template_column_groups_module_template_id
        ON public.module_template_column_groups USING btree
        (module_template_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_template_columns')) THEN
    CREATE TABLE public.module_template_columns
    (
        id uuid NOT NULL,
        display_order integer NOT NULL,
        field_name text COLLATE pg_catalog."default",
        module_template_group_id uuid NOT NULL,
        column_id uuid NOT NULL,
        operator integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_module_template_columns PRIMARY KEY (id),
        CONSTRAINT fk_module_template_columns_columns_column_id FOREIGN KEY (column_id)
            REFERENCES public.columns (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_module_tmplt_cols_module_tmplt_col_grps_module_tmplt_grp_id FOREIGN KEY (module_template_group_id)
            REFERENCES public.module_template_column_groups (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.module_template_columns
        OWNER to ceadmin;

    CREATE INDEX ix_module_template_columns_column_id
        ON public.module_template_columns USING btree
        (column_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_module_template_columns_module_template_group_id
        ON public.module_template_columns USING btree
        (module_template_group_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_template_filter_groups')) THEN
    CREATE TABLE public.module_template_filter_groups
    (
        id uuid NOT NULL,
        module_template_id uuid NOT NULL,
        display_order integer NOT NULL,
        name text COLLATE pg_catalog."default",
        type integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_module_template_filter_groups PRIMARY KEY (id),
        CONSTRAINT fk_module_tmplt_filter_grps_module_tmplts_module_tmplt_id FOREIGN KEY (module_template_id)
            REFERENCES public.module_templates (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.module_template_filter_groups
        OWNER to ceadmin;

    CREATE INDEX ix_module_template_filter_groups_module_template_id
        ON public.module_template_filter_groups USING btree
        (module_template_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_template_filters')) THEN
    CREATE TABLE public.module_template_filters
    (
        id uuid NOT NULL,
        display_order integer NOT NULL,
        field_name text COLLATE pg_catalog."default",
        module_template_filter_group_id uuid NOT NULL,
        column_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_module_template_filters PRIMARY KEY (id),
        CONSTRAINT fk_module_template_filters_columns_column_id FOREIGN KEY (column_id)
            REFERENCES public.columns (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_modl_tmplt_fltrs_mdl_tmplt_fltr_grps_modl_tmplt_fltr_grp_id FOREIGN KEY (module_template_filter_group_id)
            REFERENCES public.module_template_filter_groups (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.module_template_filters
        OWNER to ceadmin;

    CREATE INDEX ix_module_template_filters_column_id
        ON public.module_template_filters USING btree
        (column_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_module_template_filters_module_template_filter_group_id
        ON public.module_template_filters USING btree
        (module_template_filter_group_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'report_columns')) THEN
    CREATE TABLE public.report_columns
    (
        id uuid NOT NULL,
        display_order integer NOT NULL,
        field_name text COLLATE pg_catalog."default",
        report_id uuid NOT NULL,
        column_id uuid NOT NULL,
        operator integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_report_columns PRIMARY KEY (id),
        CONSTRAINT fk_report_columns_columns_column_id FOREIGN KEY (column_id)
            REFERENCES public.columns (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_report_columns_reports_report_id FOREIGN KEY (report_id)
            REFERENCES public.reports (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.report_columns
        OWNER to ceadmin;

    CREATE INDEX ix_report_columns_column_id
        ON public.report_columns USING btree
        (column_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_report_columns_report_id
        ON public.report_columns USING btree
        (report_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'report_filter_column_groups')) THEN
    CREATE TABLE public.report_filter_column_groups
    (
        id uuid NOT NULL,
        report_id uuid NOT NULL,
        display_order integer NOT NULL,
        name text COLLATE pg_catalog."default",
        type integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_report_filter_column_groups PRIMARY KEY (id),
        CONSTRAINT fk_report_filter_column_groups_reports_report_id FOREIGN KEY (report_id)
            REFERENCES public.reports (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.report_filter_column_groups
        OWNER to ceadmin;

    CREATE INDEX ix_report_filter_column_groups_report_id
        ON public.report_filter_column_groups USING btree
        (report_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'report_filters')) THEN
    CREATE TABLE public.report_filters
    (
        id uuid NOT NULL,
        display_order integer NOT NULL,
        field_name text COLLATE pg_catalog."default",
        report_filter_group_id uuid NOT NULL,
        column_id uuid NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_report_filters PRIMARY KEY (id),
        CONSTRAINT fk_report_filters_columns_column_id FOREIGN KEY (column_id)
            REFERENCES public.columns (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_report_fltrs_report_fltr_col_grps_report_fltr_grp_id FOREIGN KEY (report_filter_group_id)
            REFERENCES public.report_filter_column_groups (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.report_filters
        OWNER to ceadmin;

    CREATE INDEX ix_report_filters_column_id
        ON public.report_filters USING btree
        (column_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_report_filters_report_filter_group_id
        ON public.report_filters USING btree
        (report_filter_group_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'report_row_groups')) THEN
    CREATE TABLE public.report_row_groups
    (
        id uuid NOT NULL,
        report_id uuid NOT NULL,
        report_column_id uuid NOT NULL,
        display_order integer NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_report_row_groups PRIMARY KEY (id),
        CONSTRAINT fk_report_row_groups_report_columns_report_column_id FOREIGN KEY (report_column_id)
            REFERENCES public.report_columns (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION,
        CONSTRAINT fk_report_row_groups_reports_report_id FOREIGN KEY (report_id)
            REFERENCES public.reports (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.report_row_groups
        OWNER to ceadmin;

    CREATE UNIQUE INDEX ix_report_row_groups_report_column_id
        ON public.report_row_groups USING btree
        (report_column_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_report_row_groups_report_id
        ON public.report_row_groups USING btree
        (report_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;
END
$$
