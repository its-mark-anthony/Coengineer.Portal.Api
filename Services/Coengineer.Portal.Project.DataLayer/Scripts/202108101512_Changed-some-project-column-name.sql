DO $$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'projects')) THEN
    IF (NOT EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'projects' AND column_name = 'contract_modal')) THEN
      ALTER TABLE public.projects
        RENAME COLUMN billing_type TO contract_modal;
    END IF;

    IF (NOT EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'projects' AND column_name = 'billing_type')) THEN
      ALTER TABLE public.projects
        RENAME COLUMN time_expense TO billing_type;
    END IF;
  END IF;
END
$$
