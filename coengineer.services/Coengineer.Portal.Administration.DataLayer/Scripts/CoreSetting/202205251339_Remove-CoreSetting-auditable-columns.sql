do $$
begin

   -- Remove Autditable items of Core Settings and Display Order
  if (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'core_settings')) then

   alter table public.core_settings
     drop column if exists created_on;

   alter table public.core_settings
     drop column if exists creator_id;

   alter table public.core_settings
     drop column if exists created_by;

   alter table public.core_settings
     drop column if exists updated_on;

   alter table public.core_settings
     drop column if exists updater_id;

   alter table public.core_settings
     drop column if exists updated_by;

   alter table public.core_settings
     drop column if exists display_order;

  end if;

   -- Remove Autditable items of Core Setting Categories and Display Order
  if (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'core_setting_categories')) then

   alter table public.core_setting_categories
     drop column if exists created_on;

   alter table public.core_setting_categories
     drop column if exists creator_id;

   alter table public.core_setting_categories
     drop column if exists created_by;

   alter table public.core_setting_categories
     drop column if exists updated_on;

   alter table public.core_setting_categories
     drop column if exists updater_id;

   alter table public.core_setting_categories
     drop column if exists updated_by;

   alter table public.core_setting_categories
     drop column if exists display_order;

  end if;

end;
$$