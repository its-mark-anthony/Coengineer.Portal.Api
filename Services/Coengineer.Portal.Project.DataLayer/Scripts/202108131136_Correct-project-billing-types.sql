DO
$$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'projects')) THEN
    UPDATE    public.projects
    SET       billing_type = 2
    WHERE     name LIKE 'CE 0000%';

    UPDATE    public.projects
    SET       billing_type = 1
    WHERE     name NOT LIKE 'CE 0000%';
  END IF;
END
$$
