DO
$$
BEGIN
  UPDATE    public.approval_histories
  SET       user_id = (
    SELECT  id
    FROM    public.users
    WHERE   email = 'tim.hawkins@coengineer.com.au')
  WHERE     entity_id IN (
    SELECT      DISTINCT entity_id
    FROM        public.approval_histories
    WHERE       user_id = (
      SELECT  id
      FROM    public.users
      WHERE   email = 'tim.hawkins@coengineer.com.au'));
END
$$
