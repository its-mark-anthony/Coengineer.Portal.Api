do $$
declare
  coengineer_id uuid := 'da77a745-2dcf-418b-add5-c375717e51ce';

begin
  -- Create tenants data
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'tenants')) then

    insert into tenants (id, name, normalized_name, code, is_active)
    values(coengineer_id, 'Coengineer', 'COENGINEER', 'CE', true)
    on conflict (id) do update
    set name = excluded.name,
      normalized_name = excluded.normalized_name,
      code = excluded.code;
  end if;
end
$$