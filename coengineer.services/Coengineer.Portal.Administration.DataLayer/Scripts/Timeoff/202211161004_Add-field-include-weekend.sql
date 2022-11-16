do $$
begin
  -- add include weekend column to timeoff_ranges
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'timeoff_ranges')) then
    if (select not exists(select from information_schema.columns where table_schema = 'public' and table_name = 'timeoff_ranges' and column_name='include_weekend')) then
      alter table public.timeoff_ranges 
        add column include_weekend boolean not null default false;
    end if;
  end if;
end
$$