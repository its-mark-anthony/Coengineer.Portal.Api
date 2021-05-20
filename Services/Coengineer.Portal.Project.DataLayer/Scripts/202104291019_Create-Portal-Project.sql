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

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'projects')) THEN
    CREATE TABLE public.projects
    (
        id uuid NOT NULL,
        company_id uuid,
        name text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        code text COLLATE pg_catalog."default",
        start_date timestamp with time zone,
        end_date timestamp with time zone,
        status integer NOT NULL,
        billing_type integer NOT NULL,
        billing_rate integer,
        time_expense integer,
        total_contract_value numeric,
        project_manager_id uuid,
        cost numeric,
        billing numeric,
        display_order integer,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_projects PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.projects
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'tasks')) THEN
    CREATE TABLE public.tasks
    (
        id uuid NOT NULL,
        name text COLLATE pg_catalog."default",
        code text COLLATE pg_catalog."default",
        description text COLLATE pg_catalog."default",
        allow_time_entry boolean NOT NULL,
        start_date timestamp with time zone,
        end_date timestamp with time zone,
        estimated_hours numeric,
        actual_hours numeric,
        cost numeric,
        display_order integer,
        level integer,
        project_id uuid,
        parent_task_id uuid,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_tasks PRIMARY KEY (id),
        CONSTRAINT fk_tasks_projects_project_id FOREIGN KEY (project_id)
            REFERENCES public.projects (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE,
        CONSTRAINT fk_tasks_tasks_parent_task_id FOREIGN KEY (parent_task_id)
            REFERENCES public.tasks (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE NO ACTION
    )

    TABLESPACE pg_default;

    ALTER TABLE public.tasks
        OWNER to ceadmin;

    CREATE INDEX ix_tasks_parent_task_id
        ON public.tasks USING btree
        (parent_task_id ASC NULLS LAST)
        TABLESPACE pg_default;

    CREATE INDEX ix_tasks_project_id
        ON public.tasks USING btree
        (project_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;
END
$$
