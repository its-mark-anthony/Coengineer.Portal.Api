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

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timeoffs')) THEN
    CREATE TABLE public.timeoffs
    (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        type integer NOT NULL,
        range integer NOT NULL,
        date_entry timestamp with time zone NOT NULL,
        comment text COLLATE pg_catalog."default",
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_timeoffs PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.timeoffs
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timesheets')) THEN
    CREATE TABLE public.timesheets
    (
        id uuid NOT NULL,
        user_id uuid NOT NULL,
        date_from timestamp with time zone NOT NULL,
        date_to timestamp with time zone NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_timesheets PRIMARY KEY (id)
    )

    TABLESPACE pg_default;

    ALTER TABLE public.timesheets
        OWNER to ceadmin;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timesheet_dailies')) THEN
    CREATE TABLE public.timesheet_dailies
    (
        id uuid NOT NULL,
        timesheet_id uuid NOT NULL,
        date_entry timestamp with time zone NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_timesheet_dailies PRIMARY KEY (id),
        CONSTRAINT fk_timesheet_dailies_timesheets_timesheet_id FOREIGN KEY (timesheet_id)
            REFERENCES public.timesheets (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.timesheet_dailies
        OWNER to ceadmin;

    CREATE INDEX ix_timesheet_dailies_timesheet_id
        ON public.timesheet_dailies USING btree
        (timesheet_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timesheet_entries')) THEN
    CREATE TABLE public.timesheet_entries
    (
        id uuid NOT NULL,
        timesheet_daily_id uuid NOT NULL,
        time_in text COLLATE pg_catalog."default" NOT NULL,
        time_out text COLLATE pg_catalog."default" NOT NULL,
        task_id uuid NOT NULL,
        comment text COLLATE pg_catalog."default",
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_timesheet_entries PRIMARY KEY (id),
        CONSTRAINT fk_timesheet_entries_timesheet_dailies_timesheet_daily_id FOREIGN KEY (timesheet_daily_id)
            REFERENCES public.timesheet_dailies (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.timesheet_entries
        OWNER to ceadmin;

    CREATE INDEX ix_timesheet_entries_timesheet_daily_id
        ON public.timesheet_entries USING btree
        (timesheet_daily_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;
END
$$
