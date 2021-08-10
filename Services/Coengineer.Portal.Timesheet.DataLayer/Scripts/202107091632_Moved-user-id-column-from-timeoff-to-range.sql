DO $$
BEGIN

  IF (SELECT NOT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'timeoff_ranges' AND column_name = 'user_id')) THEN
    ALTER TABLE public.timeoff_ranges
    ADD COLUMN user_id uuid NOT NULL DEFAULT '00000000-0000-0000-0000-000000000000';

    ALTER TABLE public.timeoff_ranges
    ALTER COLUMN user_id DROP DEFAULT;
    
    UPDATE  public.timeoff_ranges AS tr
    SET     user_id = t.user_id
    FROM    public.timeoffs AS t
    WHERE   t.timeoff_range_id = tr.id;

    ALTER TABLE public.timeoffs
    DROP COLUMN user_id;
  END IF;

END
$$