do $$
begin
  if (not exists(select from pg_extension where extname = 'pgcrypto')) then
    create extension pgcrypto;
  end if;
 end;
$$