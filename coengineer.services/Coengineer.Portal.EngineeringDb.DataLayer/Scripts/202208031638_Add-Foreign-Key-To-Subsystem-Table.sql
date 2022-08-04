do $$
begin
  -- Add system_id column to subsystem table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'subsystem_codes')) then

    alter table public.subsystem_codes
        add column system_id uuid not null;

    alter table public.subsystem_codes
        add constraint fk_subsystem_system foreign key (system_id) 
        references public.system_codes (id) match simple
        on update no action
        on delete cascade;
  end if;
end;
$$