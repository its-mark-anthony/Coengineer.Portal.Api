do $$
begin
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'project_budgets')) then

    -- Set Cost rate for active projects
    update project_budgets
    set cost_rate = 110
    where cost_rate = 0 and project_id in (select id from projects where status = 1);

    -- Set sell rate for active projects
    update project_budgets
    set sell_rate = 170
    where sell_rate = 0 and project_id in (select id from projects where status = 1);

  end if;
end
$$