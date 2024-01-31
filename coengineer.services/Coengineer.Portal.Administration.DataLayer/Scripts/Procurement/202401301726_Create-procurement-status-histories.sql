do $$
begin

  -- create procurement_status_histories table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then
    create table if not exists public.procurement_status_histories (
      id uuid not null,
      procurement_id uuid not null,
      status integer not null,
      type integer not null,
      remarks text,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_procurement_status_histories primary key (id),
      constraint fk_procurement_status_histories_procurements_procurement_id foreign key (procurement_id)
          references public.procurements (id) match simple
          on update no action
          on delete cascade
    );
  end if;
end
$$