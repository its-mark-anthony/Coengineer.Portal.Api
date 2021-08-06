DO $$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'report_filters')) THEN
    UPDATE    public.report_filters
    SET       field_name = 'userIds'
    WHERE     field_name = 'userNames';
  END IF;
  
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_template_filters')) THEN
    UPDATE    public.module_template_filters
    SET       field_name = 'userIds'
    WHERE     field_name = 'userNames';
  END IF;
END
$$
