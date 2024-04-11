do $$
begin
  -- add is_deleted column on invoice table
  alter table if exists public.invoices add column if not exists is_deleted boolean not null default false;
end
$$