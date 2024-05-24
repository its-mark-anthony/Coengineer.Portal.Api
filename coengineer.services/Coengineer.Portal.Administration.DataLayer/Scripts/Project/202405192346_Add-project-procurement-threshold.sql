do $$
begin
  -- Add Procurement threshold column to projects table
  alter table if exists public.projects add column if not exists procurement_threshold decimal not null default 10000.00;
  alter table if exists public.projects alter column procurement_threshold drop default;
 end;
$$