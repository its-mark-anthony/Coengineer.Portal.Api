do $$
begin
  -- Update budgets
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'budgets')) then
    alter table public.budgets
      drop column if exists actual;

    alter table public.budgets
      drop column if exists time_entry_enabled;

    alter table public.budgets
      add column allow_time_entry boolean;
  end if;
end;
$$