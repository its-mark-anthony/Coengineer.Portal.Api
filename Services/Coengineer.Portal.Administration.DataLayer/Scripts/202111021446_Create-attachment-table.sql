do
$$
begin

 if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'attachments')) then
    create table public.attachments
    (
        id uuid not null,
        file_name text not null,
        mime_type text not null,
        file_url text not null,
        entity_id uuid not null,
        entity_type integer not null, 
		created_on timestamp with time zone not null,
        creator_id uuid,
        created_by text,
        updated_on timestamp with time zone,
        updater_id uuid,
        updated_by text
    )
    tablespace pg_default;

    create unique index idx_attachments_id
        on public.attachments using btree
        (id asc nulls last)
        tablespace pg_default;

    create index idx_attachments_entity_id
        on public.attachments using btree
        (entity_id asc nulls last, entity_type asc nulls last)
        tablespace pg_default;

 end if;
end
$$;