do $$
begin

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'procurements')) then
    -- Remove value
    if (select exists (select from information_schema.columns where table_schema = 'public' and table_name = 'procurements' and column_name = 'value')) then
      alter table public.procurements drop column value;
    end if;

    -- Update apply gst to is apply gst
    if (select exists (select from information_schema.columns where table_schema = 'public' and table_name = 'procurements' and column_name = 'apply_gst')) then
      alter table public.procurements rename column apply_gst to is_apply_gst;
    end if;
  end if;

 end;
$$