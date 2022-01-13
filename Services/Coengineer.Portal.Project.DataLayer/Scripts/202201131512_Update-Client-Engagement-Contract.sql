do $$
begin

alter table public.client_engagement_contracts 
    drop constraint fk_client_engagements_contracts;

alter table public.client_engagement_contracts 
    add constraint fk_client_engagements_contracts foreign key (client_engagement_id) 
    references public.client_engagements (id) match simple
    on update no action
    on delete cascade;

end;
$$
