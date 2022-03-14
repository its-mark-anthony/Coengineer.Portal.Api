do $$
begin

 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'client_engagement_contracts')) then
    alter table public.client_engagement_contracts 
        drop constraint fk_client_engagements_contracts;
    
    alter table public.client_engagement_contracts 
        add constraint fk_client_engagements_contracts foreign key (client_engagement_id) 
        references public.client_engagements (id) match simple
        on update no action
        on delete cascade;
  end if;
end;
$$
