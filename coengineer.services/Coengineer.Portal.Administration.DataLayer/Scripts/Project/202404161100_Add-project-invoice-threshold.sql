do $$
begin
  -- Add Invoice threshold column to projects table
  alter table if exists public.projects add column if not exists invoice_threshold decimal not null default 10000.00;
  alter table if exists public.projects alter column invoice_threshold drop default;
 end;
$$