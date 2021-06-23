DO $$
BEGIN
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'jobs')) THEN
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'jobs' AND column_name = 'end_date')) THEN
      ALTER TABLE public.jobs
      ALTER COLUMN end_date DROP NOT NULL;
    END IF;
  END IF;
END
$$ LANGUAGE PLPGSQL;
