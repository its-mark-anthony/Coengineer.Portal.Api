do $$
begin
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'company_settings')) then
    alter table public.company_settings 
        add constraint fk_company_settings_core_setting_id foreign key (core_setting_id) 
        references public.core_settings (id) match simple
        on update no action
        on delete cascade;
  end if;
end
$$