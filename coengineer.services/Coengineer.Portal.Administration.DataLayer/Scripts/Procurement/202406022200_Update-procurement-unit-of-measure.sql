do $$
begin
  -- Add unit of measurement to procurements table
  alter table if exists public.procurements add column if not exists unit_of_measurement int null;
end
$$