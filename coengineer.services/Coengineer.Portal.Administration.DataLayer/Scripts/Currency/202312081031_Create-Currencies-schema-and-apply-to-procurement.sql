do $$
begin
  -- Currencies table
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'currencies')) then
    create table if not exists public.currencies
    (
      id uuid not null,
      code text not null,
      num_code text not null,
      symbol text not null,
      constraint pk_currencies primary key (id)
    )
    tablespace pg_default;

    create unique index idx_currencies_id
      on public.currencies using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;

  -- apply currency on procurement
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then
    -- Create currency_id to procurements and assign inital record of currency (AUD);
    alter table public.procurements add column if not exists currency_id uuid default '653ccb2b-f06a-444f-84ef-75392af9d45c';
  end if;

end;
$$