 do $$
begin
  -- Contacts
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'contacts')) then
    create table public.contacts
    (
      id uuid not null,
      name text not null,
      contact_number text,
      company_id uuid not null,
      type integer not null,
      created_on timestamp with time zone not null,
      creator_id uuid,
      created_by text,
      updated_on timestamp with time zone,
      updater_id uuid,
      updated_by text,
      constraint pk_contact primary key (id)
    )
    tablespace pg_default;

    create unique index idx_contacts_id
      on public.contacts using btree
      (id asc nulls last)
      tablespace pg_default;
  end if;
end;
$$