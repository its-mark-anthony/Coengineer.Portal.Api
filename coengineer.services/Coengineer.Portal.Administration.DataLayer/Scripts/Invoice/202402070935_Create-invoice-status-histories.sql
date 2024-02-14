do $$
begin

  -- create invoice_status_histories table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoices')) then
    create table if not exists public.invoice_status_histories (
      id uuid not null,
      invoice_id uuid not null,
      status integer not null,
      type integer not null,
      remarks text,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_invoice_status_histories primary key (id),
      constraint fk_invoice_status_histories_invoices_invoice_id foreign key (invoice_id)
          references public.invoices (id) match simple
          on update no action
          on delete cascade
    );

    alter table public.invoices drop column if exists status;
  end if;

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoice_vendors')) then
    alter table public.invoice_vendors alter column supplier_reference drop not null;
  end if;

end
$$