DO $$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'report_filters')) THEN
    UPDATE  public.report_filters
    SET     field_name = 'projectIds'
    WHERE   field_name = 'projectNames';
    
    UPDATE  public.report_filters
    SET     field_name = 'taskIds'
    WHERE   field_name = 'taskNames';
  END IF;
  
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_template_filters')) THEN
    UPDATE  public.module_template_filters
    SET     field_name = 'projectIds'
    WHERE   field_name = 'projectNames';
    
    UPDATE  public.module_template_filters
    SET     field_name = 'taskIds'
    WHERE   field_name = 'taskNames';
  END IF;
END
$$
