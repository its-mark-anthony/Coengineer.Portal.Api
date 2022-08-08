do $$
begin
  -- Add system_id column to subsystem table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'subsystem_codes')) then

    alter table public.subsystem_codes
        add column if not exists system_id uuid not null;

    if (select not exists(select from information_schema.table_constraints 
        where table_schema = 'public' and table_name = 'subsystem_codes' and constraint_name = 'fk_subsystem_system')) then
        alter table public.subsystem_codes
            add constraint fk_subsystem_system foreign key (system_id) 
            references public.system_codes (id) match simple
            on update no action
            on delete cascade;
    end if;
  end if;
end;
$$