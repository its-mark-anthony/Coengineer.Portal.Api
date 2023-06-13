do $$
begin
  -- Create tenants table
  if (select not exists(select from information_schema.tables where table_schema = 'public' and table_name = 'tenants')) then
    create table public.tenants
    (
        id uuid not null,
        name text not null,
        normalized_name text not null,
        code text not null,

        constraint uq_code unique(code),
        constraint pk_tenants primary key (id)
    )
    tablespace pg_default;

    create unique index idx_tenants_normalized_name
      on public.tenants using btree
      (normalized_name asc nulls last)
      tablespace pg_default;
  end if;

  -- Add tenant to asp_net_users table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'asp_net_users')) then
    alter table public.asp_net_users
      add column tenant_id uuid null;

    alter table public.asp_net_users
      add constraint fk_tenants foreign key (tenant_id)
      references public.tenants (id) match simple
      on update no action
      on delete no action;
  end if;
end
$$