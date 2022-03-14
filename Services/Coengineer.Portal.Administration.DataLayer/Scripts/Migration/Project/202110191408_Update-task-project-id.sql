do
$$
declare curTaskLevel cursor for select distinct(level) from tasks;
declare tempLevel numeric;
begin

open curTaskLevel;

loop

fetch curTaskLevel into tempLevel;
exit when not found;

update 
	tasks as childTask
set 
	project_id = parentTask.project_id
from tasks as parentTask
where
	childTask.parent_task_id = parentTask.id AND childTask.project_id is null AND childTask.level = tempLevel;

end loop;

close curTaskLevel;

end
$$;