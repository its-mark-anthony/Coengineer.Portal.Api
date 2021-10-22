do $$
begin
 if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'client_engagements')) then
    create table public.client_engagements
    (
        id uuid not null,
        type integer not null,
		project_id uuid not null,
		created_on timestamp with time zone not null,
        creator_id uuid,
        created_by text,
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text,
        constraint pk_client_engagements primary key (id),
		constraint fk_client_engagements foreign key (project_id)
            references public.projects (id) match simple
            on update no action
            on delete cascade
    )
    tablespace pg_default;
	
	create unique index idx_client_engagements_id
        on public.client_engagements using btree
        (id asc nulls last)
        tablespace pg_default;
		
	create index idx_client_engagements_project_id
        ON public.client_engagements USING btree
        (project_id asc nulls last)
        tablespace pg_default;
		
  end if;
  
  if (select not exists(select from information_schema.tables where table_schema = 'public' and
        table_name = 'client_engagement_contracts')) then
    create table public.client_engagement_contracts
    (
        id uuid not null,
        client_engagement_id uuid not null,
        reference_no text  not null,
        description text,
        contract_date timestamp with time zone not null,
        completion_date timestamp with time zone,
        status integer not null,
        retention_type integer not null,
        liquidated_damages boolean not null default false,
        constraint pk_client_engagements_contracts primary key (id),
		constraint fk_client_engagements_contracts foreign key (client_engagement_id)
			references public.client_engagements (id) match simple
			on update no action
			on delete no action
    )
    tablespace pg_default;
	
	create unique index idx_client_engagement_contract_id
        ON public.client_engagement_contracts using btree
        (id asc nulls last)
        tablespace pg_default;
		
	create index idx_client_engagement_contracts_client_engagement_id
        ON public.client_engagement_contracts using btree
        (client_engagement_id asc nulls last)
        tablespace pg_default;
		
  end if;
  
  if (select not exists(select from information_schema.tables where table_schema = 'public' and
        table_name = 'client_engagement_purchase_orders')) then
    create table public.client_engagement_purchase_orders
    (
        id uuid not null,
        client_engagement_id uuid not null,
        purchase_order_no text  not null,
        description text,
        order_date timestamp with time zone not null,
        due_date timestamp with time zone,
		order_value numeric,
        status integer not null,
        constraint pk_client_engagement_purchase_orders primary key (id),
		constraint fk_client_engagement_purchase_orders foreign key (client_engagement_id)
			references public.client_engagements (id) match simple
			on update no action
			on delete cascade
    )
    tablespace pg_default;
	
	create unique index idx_client_engagement_purchase_orders_id
        ON public.client_engagement_purchase_orders using btree
        (id asc nulls last)
        tablespace pg_default;

    create index idx_client_engagement_purchase_orders_client_engagement_id
        ON public.client_engagement_purchase_orders using btree
        (client_engagement_id asc nulls last)
        tablespace pg_default;
	
  end if;
end
$$
