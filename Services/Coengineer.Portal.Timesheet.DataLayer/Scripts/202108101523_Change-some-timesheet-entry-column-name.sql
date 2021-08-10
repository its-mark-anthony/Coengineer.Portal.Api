DO $$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timesheet_entries')) THEN
    IF (NOT EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'timesheet_entries' AND column_name = 'billing_type')) THEN
      ALTER TABLE public.timesheet_entries
        RENAME COLUMN time_expense TO billing_type;
    END IF;
  END IF;
END
$$
