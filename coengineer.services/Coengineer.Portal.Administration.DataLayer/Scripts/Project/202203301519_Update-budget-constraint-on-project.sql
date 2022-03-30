do $$
begin
 if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'project_budgets')) then
    alter table public.project_budgets 
        drop constraint fk_projects;
    
    alter table public.project_budgets 
        add constraint fk_projects foreign key (project_id) 
        references public.projects (id) match simple
        on update no action
        on delete cascade;
  end if;
end
$$