do $$
declare
  coengineer_id uuid := 'da77a745-2dcf-418b-add5-c375717e51ce';
  traffictech_id uuid := 'ecbad717-f346-4cdf-85f3-60f5474dbdbd';
  traffictech_llc_id uuid := 'fc4e90ec-7039-4db9-99bd-1a1fff061dfc';
begin
  -- Create tenants data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'tenants')) then

    insert into tenants (id, name, normalized_name, code, is_active)
    values(coengineer_id, 'Coengineer', 'COENGINEER', 'CE', true),
      (traffictech_id, 'Traffic Tech', 'TRAFFICTECH', 'TT', true),
      (traffictech_llc_id, 'Traffic Tech LLC', 'TRAFFICTECHLLC', 'TTLLC', true)
    on conflict (id) do update
    set name = excluded.name,
      normalized_name = excluded.normalized_name,
      code = excluded.code;
  end if;
end
$$