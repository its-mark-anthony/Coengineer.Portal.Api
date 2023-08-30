do
$$
declare
    projProcurment record;
begin
    for projProcurment in select pj.name, pj.code, po.order_no, po.id
             from public.procurements as po
             left join public.projects as pj on po.entity_id = pj.id
             where pj.code is not null AND starts_with(po.order_no, 'PO-')
    loop 
        UPDATE public.procurements set order_no = CONCAT(projProcurment.code,'-',projProcurment.order_no) 
        where public.procurements.id = projProcurment.id;
    end loop;
end;
$$;