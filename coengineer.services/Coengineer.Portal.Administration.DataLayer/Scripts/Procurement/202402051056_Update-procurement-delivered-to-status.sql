do $$
declare
  target_procurement record;
begin
  set time zone 'UTC'; -- needed to apply when you are checking dates

  if (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'procurements')) then

    -- Obtain approved procurements and with line items partially or completely delivered
    for target_procurement in (select * from procurements as p
      where exists (
        select 1 from (
          select ah.id, ah.entity_status from approval_histories as ah
          where (p.id = ah.entity_id) and (ah.batch_number = (
            select max(ah0.batch_number) from approval_histories as ah0 where p.id = ah0.entity_id))
            order by ah.created_on desc
          ) as t
        where t.entity_status = 3
      ) and not exists (
        select id from procurement_line_items as pli where p.id = pli.procurement_id and (pli.status = 0 or pli.status = 1))
      order by p.order_date) loop

      -- create procurement status as delivered
      insert into public.procurement_status_histories (id, procurement_id, status, type, remarks, created_on, creator_id, created_by)
      values (gen_random_uuid(), target_procurement.id, 8, 1, 'Migrated from approval status.', now()::timestamp, 'e4eeca86-29bd-4994-b5e9-62db0b4b121c', 'Seed Data');

    end loop;
  end if;
end;
$$