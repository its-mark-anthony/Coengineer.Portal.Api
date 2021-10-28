do
$$
begin

alter table if exists client_engagement_contracts
  alter column liquidated_damages drop default,
  alter column liquidated_damages type integer using liquidated_damages::integer,
  alter column liquidated_damages set default 0;

end
$$;