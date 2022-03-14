DO
$$
BEGIN
  DELETE
  FROM      public.companies
  WHERE     name IS NULL
            AND description IS NULL;

  DELETE
  FROM      public.positions
  WHERE     name IS NULL;
END
$$
