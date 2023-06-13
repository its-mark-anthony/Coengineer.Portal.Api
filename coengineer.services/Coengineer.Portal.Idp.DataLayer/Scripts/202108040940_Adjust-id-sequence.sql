DO $$
BEGIN
  -- Update the value for next sequence of asp_net_user_claims
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'asp_net_user_claims')) THEN
    PERFORM setval(pg_get_serial_sequence('asp_net_user_claims', 'id'), coalesce(max(id), 0)+1 , false) FROM asp_net_user_claims;
  END IF;

  -- Update the value for next sequence of asp_net_role_claims
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'asp_net_role_claims')) THEN
    PERFORM setval(pg_get_serial_sequence('asp_net_role_claims', 'id'), coalesce(max(id), 0)+1 , false) FROM asp_net_role_claims;
  END IF;
END
$$ LANGUAGE plpgsql;
