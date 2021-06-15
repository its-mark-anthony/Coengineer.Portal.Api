DO $$
BEGIN
  IF (NOT EXISTS(SELECT FROM pg_extension WHERE extname = 'pgcrypto')) THEN
    CREATE EXTENSION pgcrypto;
  END IF;

  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'jobs')) THEN
  -- TODO(apascual):
  -- 1. Add EventId Column and implement that one during validation of the job, remove the map cache inside of the handler
  -- 2. Remove ResourceId and ResourceObject on the columns
  -- 3. Add this as embedded script so it will be executed at runtime
  END IF;

END
$$
