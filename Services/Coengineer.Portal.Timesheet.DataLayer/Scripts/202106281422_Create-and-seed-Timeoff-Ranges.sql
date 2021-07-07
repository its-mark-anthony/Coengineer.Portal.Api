DO $$
BEGIN

  -- Create {timeoff_range_id} in [timeoffs] table, apply 0s id by default, then remove default
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timeoffs')) THEN
    IF (SELECT NOT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'timeoffs' AND column_name = 'timeoff_range_id')) THEN
      ALTER TABLE public.timeoffs
      ADD COLUMN timeoff_range_id uuid DEFAULT '00000000-0000-0000-0000-000000000000';

      ALTER TABLE public.timeoffs
      ALTER COLUMN timeoff_range_id DROP DEFAULT;
    END IF;
  END IF;

  -- Create [timeoff_ranges] table
  IF (SELECT NOT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timeoff_ranges')) THEN
    CREATE TABLE public.timeoff_ranges (
      id uuid NOT NULL,
      created_on timestamp with time zone NOT NULL,
      creator_id uuid,
      created_by text COLLATE pg_catalog."default",
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text COLLATE pg_catalog."default",
      start_date timestamp with time zone NOT NULL,
      end_date timestamp with time zone NOT NULL,
      CONSTRAINT pk_timeoff_ranges PRIMARY KEY (id)
    )
    TABLESPACE pg_default;
    
    -- Populate for existing Timeoffs
    UPDATE public.timeoffs
    SET timeoff_range_id = gen_random_uuid();
    
    INSERT INTO public.timeoff_ranges (id, created_on, creator_id, created_by, updated_on, updater_id, updated_by, start_date, end_date)
    SELECT  timeoff_range_id,
            now()::timestamp,
            null,
            null,
            null,
            null,
            null,
            date_entry,
            date_entry
    FROM    timeoffs;

    -- Add table connection from Timeoff to Timeoff Ranges
    ALTER TABLE public.timeoffs
    ADD CONSTRAINT fk_timeoffs_timeoff_ranges_id FOREIGN KEY (timeoff_range_id)
      REFERENCES public.timeoff_ranges (id) MATCH SIMPLE
      ON UPDATE NO ACTION
      ON DELETE CASCADE;
  END IF;
END
$$
