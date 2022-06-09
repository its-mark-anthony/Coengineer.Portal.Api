do $$
begin
  -- Invoices
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoices')) then
    create table public.invoices
    (
      id uuid not null,
      title text not null,
      invoice_no text not null,
      invoice_to_id uuid,
      order_reference text not null,
      invoice_date timestamp with time zone null,
      payment_date timestamp with time zone null,
      status integer not null,
      entity_id uuid not null,
      entity_type integer not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_invoice primary key (id)
    )
    tablespace pg_default;

    create unique index idx_invoices_id
      on public.invoices using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;

    -- Invoice Items
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoice_line_items')) then
    create table public.invoice_line_items
    (
      id uuid not null,
      invoice_id uuid not null,
      item_id uuid not null,
      item_type integer not null,
      item text,
      description text,
      quantity integer not null,
      unit_price numeric not null,
      account_allocation integer not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_invoice_line_items primary key (id),
      constraint fk_invoices_invoice_line_items foreign key (invoice_id)
        references public.invoices (id) match simple
        on update no action
        on delete cascade
    )
    tablespace pg_default;

    create unique index idx_invoice_line_items_id
      on public.invoice_line_items using btree
      (id asc nulls last)
      tablespace pg_default;

    create index idx_invoice_line_items_invoice_id
      on public.invoice_line_items USING btree
      (invoice_id asc nulls last)
      tablespace pg_default;
  end if;
end;
$$