do
$$
begin

 if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'entity_module_approval_paths')) then
    create table public.entity_module_approval_paths
    (
        id uuid not null,
        approval_path_id uuid not null,
        entity_id uuid not null,
        entity_type int not null,
        module_id uuid not null,
        created_on timestamp with time zone not null,
        creator_id uuid,
        created_by text,
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text,
        constraint pk_entity_module_approval_paths primary key (id),
        constraint fk_entity_module_approval_paths_approval_paths foreign key (approval_path_id)
            references public.approval_paths (id) match simple
            on update no action
            on delete cascade,
       constraint fk_entity_module_approval_paths_modules foreign key (module_id)
            references public.modules (id) match simple
            on update no action
            on delete cascade
    )
    tablespace pg_default;

    create unique index idx_entity_module_approval_paths_id
        on public.entity_module_approval_paths using btree
        (id asc nulls last)
        tablespace pg_default;

    create index idx_entity_module_approval_paths_entity_id
        on public.entity_module_approval_paths using btree
        (entity_id asc nulls last, entity_type asc nulls last)
        tablespace pg_default;

 end if;
end
$$;