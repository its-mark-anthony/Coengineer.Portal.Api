DO $$
BEGIN
  IF (NOT EXISTS(SELECT FROM pg_extension WHERE extname = 'pgcrypto')) THEN
    CREATE EXTENSION pgcrypto;
  END IF;

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'job_tasks')) THEN
    CREATE TABLE public.job_tasks
    (
        id uuid NOT NULL,
        job_id uuid NULL,
        resource_id uuid NULL,
        resource_object text COLLATE pg_catalog."default",
        ect_in_seconds integer NOT NULL,
        description text COLLATE pg_catalog."default",
        information text COLLATE pg_catalog."default",
        status integer NOT NULL,
        start_date timestamp with time zone NOT NULL,
        end_date timestamp with time zone NOT NULL,
        created_on timestamp with time zone NOT NULL,
        creator_id uuid,
        created_by text COLLATE pg_catalog."default",
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text COLLATE pg_catalog."default",
        CONSTRAINT pk_job_tasks PRIMARY KEY (id),
        CONSTRAINT fk_job_tasks_job_id FOREIGN KEY (job_id)
            REFERENCES public.jobs (id) MATCH SIMPLE
            ON UPDATE NO ACTION
            ON DELETE CASCADE
    )

    TABLESPACE pg_default;

    ALTER TABLE public.jobs
        OWNER to ceadmin;

    CREATE INDEX ix_job_tasks_job_id
        ON public.job_tasks USING btree
        (job_id ASC NULLS LAST)
        TABLESPACE pg_default;
  END IF;

END
$$
