do $$
begin
  -- add reference column to timeoff_ranges and timeoffs
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timeoff_ranges')) then
    alter table public.timeoff_ranges
      add column reference text COLLATE pg_catalog."default";
  end if;

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timeoffs')) then
    alter table public.timeoffs
      add column reference text COLLATE pg_catalog."default";
  end if;
end
$$