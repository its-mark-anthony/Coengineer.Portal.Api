do $$
begin
  -- set the invoice date and payment columns to date only type for invoices
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'invoices')) then

    -- invoice_date
    alter table public.invoices alter column invoice_date type date using date(invoice_date);
    -- payment_date
    alter table public.invoices alter column payment_date type date using date(payment_date);

  end if;
end
$$