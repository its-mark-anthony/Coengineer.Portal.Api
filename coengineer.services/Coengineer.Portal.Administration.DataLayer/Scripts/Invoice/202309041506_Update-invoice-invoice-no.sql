do
$$
declare
    invoice record;
begin
    for invoice in select pj.name, pj.code, inv.invoice_no, inv.id
                from public.invoices as inv
                left join public.projects as pj on inv.entity_id = pj.id
                where pj.code is not null AND NOT starts_with(inv.invoice_no, 'CE') AND NOT starts_with(inv.invoice_no, 'TT')
    loop 
        UPDATE public.invoices set invoice_no = CONCAT(invoice.code,'-',invoice.invoice_no) where public.invoices.id = invoice.id;
    end loop;
end;
$$;