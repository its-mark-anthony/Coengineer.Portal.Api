do $$
declare
  source_project_id uuid := 'be2a77b6-db30-41ee-bae9-4ee0dab4701a'; -- TT 22044 - TCG Pennsylvania Turnpike Smart Lane Gates
  destination_project_id uuid := '5b8fd175-2368-4e39-a149-8d8c4c97901e'; -- TT 22037 - R&D - Smart Lane Gates
  source_task_record record;
  destination_task_record record;
begin
  if ((select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'project_tasks')) and
      (select exists (select from information_schema.tables where table_schema = 'public' and table_name = 'project_budgets'))) then

   -- TT 22044 - TCG Pennsylvania Turnpike Smart Lane Gates project to
   -- TT 22037 - R&D - Smart Lane Gates

   select * into source_task_record from project_tasks where name = '00 General Activities' and project_id = source_project_id;
   select * into destination_task_record from project_tasks where name = '00 Delivery - General Activities' and project_id = destination_project_id;
   if destination_task_record.id is not null then
     update timesheet_entries
     set task_id = destination_task_record.id
     where task_id = source_task_record.id;
   end if;

   select * into source_task_record from project_tasks where name = '02-01 Delivery - Design' and project_id = source_project_id;
   select * into destination_task_record from project_tasks where name = '01 Delivery - Design' and project_id = destination_project_id;
   if destination_task_record.id is not null then
     update timesheet_entries
     set task_id = destination_task_record.id
     where task_id = source_task_record.id;
   end if;
   
   select * into source_task_record from project_tasks where name = '02-02 Delivery - Development' and project_id = source_project_id;
   select * into destination_task_record from project_tasks where name = '02 Delivery - Development' and project_id = destination_project_id;
   if destination_task_record.id is not null then
     update timesheet_entries
     set task_id = destination_task_record.id
     where task_id = source_task_record.id;
   end if;
   
  end if;
end;
$$