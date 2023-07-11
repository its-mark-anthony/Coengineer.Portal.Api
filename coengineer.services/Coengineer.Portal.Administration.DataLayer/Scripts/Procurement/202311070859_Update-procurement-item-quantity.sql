do $$
begin

alter table if exists procurement_line_items
  alter column quantity type numeric;

end
$$