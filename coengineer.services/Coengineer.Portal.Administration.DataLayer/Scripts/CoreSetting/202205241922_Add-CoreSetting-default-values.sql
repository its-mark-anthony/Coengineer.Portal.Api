do $$
begin
  if (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'core_settings')) then

   alter table public.core_settings
     add column if not exists default_value text COLLATE pg_catalog."default";

    -- Default value for company timesheet overdue duration (7)
    update public.core_settings
    set default_value = '7'
    where code ='company.timesheet.overdue-duration';

    -- Default value for company timesheet week sunday start (false)
    -- Fix type, 7 is DataType.Guid. Should be 8 (DataType.Boolean)
    update public.core_settings
    set default_value = 'FALSE',
        type = 8
    where code ='company.timesheet.week-sunday-start';

    -- Default value for company timesheet 24h-format (false)
    -- Fix type, 7 is DataType.Guid. Should be 8 (DataType.Boolean)
    update public.core_settings
    set default_value = 'FALSE',
        type = 8
    where code ='company.timesheet.24h-format';

    -- Default value for company timesheet incomplete time warning (false)
    -- Fix type, 7 is DataType.Guid. Should be 8 (DataType.Boolean)
    update public.core_settings
    set default_value = 'FALSE',
        type = 8
    where code ='company.timesheet.incomplete-time-warning';

    -- Default value for company procurement default tax percentage (10)
    update public.core_settings
    set default_value = '10'
    where code ='company.procurement.default_tax_percentage';

    -- Default value for user notification email timesheet (false)
    -- Fix type, 7 is DataType.Guid. Should be 8 (DataType.Boolean)
    update public.core_settings
    set default_value = 'FALSE',
        type = 8
    where code ='user.notification-email.timesheet';

    -- Default value for user notification email timeoff (false)
    -- Fix type, 7 is DataType.Guid. Should be 8 (DataType.Boolean)
    update public.core_settings 
    set default_value = 'FALSE',
        type = 8
    where code ='user.notification-email.timeoff';

  end if;
end;
$$