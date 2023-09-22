do $$
begin
  -- Create companies table
  create table if not exists public.companies (
    id uuid default gen_random_uuid() not null unique,
    name text not null,
    code text not null,
    is_active boolean not null,
    tenant_id uuid not null,

    constraint un_companies_code unique(code),
    constraint pk_companies primary key (id),
    constraint fk_tenants foreign key (tenant_id)
      references public.tenants (id) match simple
      on update no action
      on delete cascade
  )
  tablespace pg_default;

  create unique index ix_companies_id
    on public.companies using btree
    (id asc nulls last)
    tablespace pg_default;

  create unique index ix_companies_code
    on public.companies using btree
    (code asc nulls last)
    tablespace pg_default;
end
$$