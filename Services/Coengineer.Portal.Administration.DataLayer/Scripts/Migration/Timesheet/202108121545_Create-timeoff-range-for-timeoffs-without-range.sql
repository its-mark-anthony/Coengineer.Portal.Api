DO $$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timeoff_ranges')
      AND EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'timeoffs')) THEN
    IF (EXISTS (SELECT FROM public.timeoffs WHERE timeoff_range_id IS NULL)) THEN
      ALTER TABLE public.timeoff_ranges
        ADD COLUMN timeoff_id uuid NULL;

      INSERT INTO public.timeoff_ranges (id, created_on, start_date, end_date, user_id, timeoff_id)
      SELECT      gen_random_uuid(),
                  now()::timestamp,
                  date_entry,
                  date_entry,
                  creator_id,
                  timeoffs.id
      FROM        public.timeoffs timeoffs
      WHERE       timeoff_range_id IS NULL;

      UPDATE      public.timeoffs AS toffs
      SET         timeoff_range_id = toff_rs.id
      FROM        public.timeoff_ranges AS toff_rs
      WHERE       toffs.timeoff_range_id IS NULL
                  AND toffs.id = toff_rs.timeoff_id;

      ALTER TABLE public.timeoff_ranges
        DROP COLUMN timeoff_id;
    END IF;
  END IF;
END
$$
