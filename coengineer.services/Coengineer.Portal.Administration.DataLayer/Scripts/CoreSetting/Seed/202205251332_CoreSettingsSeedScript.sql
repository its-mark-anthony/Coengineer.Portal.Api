do $$
begin

  if (not exists(select from public.core_setting_categories)) then
    insert into public.core_setting_categories(id, entity_type, name, description)
    values (gen_random_uuid(), 6, 'Timesheet Settings', 'Settings related to timesheet entry');

    insert into public.core_setting_categories(id, entity_type, name, description)
    values (gen_random_uuid(), 5, 'Email Notification', 'Settings to turn on or off email notifications');

    insert into public.core_setting_categories(id, entity_type, name, description)
    values (gen_random_uuid(), 6, 'Procurement Settings', 'Settings related to procurement');
  end if;

  if (not exists(select from public.core_settings)) then
    insert into public.users(id, core_setting_category_id, code, name, description, type)
    values (gen_random_uuid(),
            (select id from public.core_setting_categories where core_setting_categories.name = 'Timesheet Settings'),
            'company.timesheet.overdue-duration', 'Timesheet Overdue Offset Days', 'Offset days past the timesheet week to consider a timesheet as overdued', 2);

    insert into public.users(id, core_setting_category_id, code, name, description, type)
    values (gen_random_uuid(),
            (select id from public.core_setting_categories where core_setting_categories.name = 'Timesheet Settings'),
            'company.timesheet.week-sunday-start', 'Start Week as Sunday', 'Sets Sunday as the first day of the week', 8);

    insert into public.users(id, core_setting_category_id, code, name, description, type)
    values (gen_random_uuid(),
            (select id from public.core_setting_categories where core_setting_categories.name = 'Timesheet Settings'),
            'company.timesheet.24h-format', 'Use 24 Hours Format', 'Uses 24 hours format', 8);

    insert into public.users(id, core_setting_category_id, code, name, description, type)
    values (gen_random_uuid(),
            (select id from public.core_setting_categories where core_setting_categories.name = 'Timesheet Settings'),
            'company.timesheet.incomplete-time-warning', 'Incomplete Timesheet Total Hours Warning', 'Warns user when submitting a timesheet with less that the required total hours per week', 8);

    insert into public.users(id, core_setting_category_id, code, name, description, type)
    values (gen_random_uuid(),
            (select id from public.core_setting_categories where core_setting_categories.name = 'Email Notification'),
            'user.notification-email.timesheet', 'Timesheet Notification', 'Receive notification on your registered email when timesheet is overdued', 8);

    insert into public.users(id, core_setting_category_id, code, name, description, type)
    values (gen_random_uuid(),
            (select id from public.core_setting_categories where core_setting_categories.name = 'Email Notification'),
            'user.notification-email.timeoff', 'Timeoff Notification', 'Receive notification on your registered email when timeoff is approved/rejected', 8);

    insert into public.users(id, core_setting_category_id, code, name, description, type)
    values (gen_random_uuid(),
            (select id from public.core_setting_categories where core_setting_categories.name = 'Procurement Settings'),
            'company.procurement.default_tax_percentage', 'Procurement Default Tax Percentage', 'Default Tax Percentage applied to Procurement', 10);
  end if;

end
$$
