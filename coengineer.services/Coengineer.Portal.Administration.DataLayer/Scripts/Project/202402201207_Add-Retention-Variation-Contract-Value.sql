do $$
begin
  -- Add Retention, Variation and Contract Value field/column on projects
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'projects')) then

    alter table public.projects
      add column if not exists retention numeric null,
      add column if not exists variation numeric null,
      add column if not exists contract_value numeric null;

  end if;

    -- Add Retention field/column on invoices
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoices')) then

    alter table public.invoices
      add column if not exists retention numeric null;

  end if;
end;
$$;