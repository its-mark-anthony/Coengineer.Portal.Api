do $$
begin
 
  -- Add Contract Value field/column on project_client_engagement_contracts
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'project_client_engagement_contracts')) then

    alter table public.project_client_engagement_contracts 
    add column if not exists contract_value numeric not null default 0;

  end if;

end;
$$;