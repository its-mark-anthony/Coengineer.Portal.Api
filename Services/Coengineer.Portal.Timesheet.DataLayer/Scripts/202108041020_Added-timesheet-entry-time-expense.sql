DO
$$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timesheet_entries')) THEN
    IF (NOT EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'timesheet_entries' AND column_name = 'time_expense')) THEN
      ALTER TABLE public.timesheet_entries
        ADD COLUMN time_expense integer NOT NULL DEFAULT 1;

      ALTER TABLE public.timesheet_entries
        ALTER COLUMN time_expense DROP DEFAULT;
    END IF;
  END IF;
END
$$