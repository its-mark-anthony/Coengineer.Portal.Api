DO $$
DECLARE
  role_text text;
  role_list text[];
  role_record text;
BEGIN
  -- Insert All Associated Roles
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'asp_net_roles')) THEN

    role_text = 'SystemAdministrator,InternalAdministrator,InternalManager,InternalUser,TimeoffAdministrator,TimeoffApprover,TimeoffUser,TimesheetAdministrator,TimesheetApprover,TimesheetUser';
    role_list = string_to_array(role_text, ',', '');

    FOREACH role_record in array role_list LOOP
      INSERT INTO asp_net_roles (id, name, normalized_name, concurrency_stamp)
      VALUES (gen_random_uuid(), role_record, upper(role_record), gen_random_uuid());
    END LOOP;
  END IF;
END
$$ LANGUAGE plpgsql;
