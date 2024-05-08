do $$
begin
  -- add forecast column on invoice table
  alter table if exists public.invoices add column if not exists forecast numeric;
end
$$