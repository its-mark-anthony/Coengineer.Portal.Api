DO
$$
DECLARE
  module_column_group_id uuid;
  display_order_val integer := 0;
  display_order_adjuster integer := 0;

  module_group record;
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'columns')) THEN
    IF (NOT EXISTS (SELECT FROM public.columns WHERE field = 'billableHours')) THEN
      INSERT INTO public.columns (id, field, name, type, entity_type, created_on)
      VALUES (gen_random_uuid(), 'billableHours', 'Billable Hours', 2, 6, now()::timestamp);
    END IF;
    
    IF (NOT EXISTS (SELECT FROM public.columns WHERE field = 'nonBillableHours')) THEN
      INSERT INTO public.columns (id, field, name, type, entity_type, created_on)
      VALUES (gen_random_uuid(), 'nonBillableHours', 'Non-Billable Hours', 2, 6, now()::timestamp);
    END IF;
    
    IF (NOT EXISTS (SELECT FROM public.columns WHERE field = 'timeoffHours')) THEN
      INSERT INTO public.columns (id, field, name, type, entity_type, created_on)
      VALUES (gen_random_uuid(), 'timeoffHours', 'Leave Hours', 2, 6, now()::timestamp);
    END IF;

    IF (EXISTS (SELECT * FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'module_template_column_groups')) THEN
      FOR module_group IN SELECT id FROM public.module_template_column_groups
      LOOP
        display_order_adjuster = (  SELECT    mtc.display_order
                                    FROM      module_template_columns mtc
                                    WHERE     module_template_group_id = module_group.id
                                    ORDER BY  mtc.display_order
                                    LIMIT     1) - 1;

        UPDATE    module_template_columns
        SET       display_order = display_order - display_order_adjuster
        WHERE     module_template_group_id = module_group.id;
      END LOOP;

      module_column_group_id = (SELECT id FROM public.module_template_column_groups WHERE name = 'Timesheet Details');
      display_order_val = ( SELECT    mtc.display_order
                            FROM      public.module_template_columns mtc
                            WHERE     module_template_group_id = module_column_group_id
                            ORDER BY  mtc.display_order DESC
                            LIMIT     1 );
      IF (module_column_group_id IS NOT NULL AND NOT EXISTS (SELECT FROM public.module_template_columns WHERE field_name = 'billableHours')) THEN
        display_order_val = display_order_val + 1;
        INSERT INTO public.module_template_columns (id, display_order, field_name, module_template_group_id, column_id, operator, created_on)
        VALUES (  gen_random_uuid(),
                  display_order_val,
                  'billableHours',
                  module_column_group_id,
                  ( SELECT    id
                    FROM      public.columns
                    WHERE     field = 'billableHours'
                    LIMIT     1 ),
                  2,
                  now()::timestamp);
      END IF;
      
      IF (module_column_group_id IS NOT NULL AND NOT EXISTS (SELECT FROM public.module_template_columns WHERE field_name = 'nonBillableHours')) THEN
        display_order_val = display_order_val + 1;
        INSERT INTO public.module_template_columns (id, display_order, field_name, module_template_group_id, column_id, operator, created_on)
        VALUES (  gen_random_uuid(),
                  display_order_val,
                  'nonBillableHours',
                  module_column_group_id,
                  ( SELECT    id
                    FROM      public.columns
                    WHERE     field = 'nonBillableHours'
                    LIMIT     1 ),
                  2,
                  now()::timestamp);
      END IF;
      
      IF (module_column_group_id IS NOT NULL AND NOT EXISTS (SELECT FROM public.module_template_columns WHERE field_name = 'timeoffHours')) THEN
        display_order_val = display_order_val + 1;
        INSERT INTO public.module_template_columns (id, display_order, field_name, module_template_group_id, column_id, operator, created_on)
        VALUES (  gen_random_uuid(),
                  display_order_val,
                  'timeoffHours',
                  module_column_group_id,
                  ( SELECT    id
                    FROM      public.columns
                    WHERE     field = 'timeoffHours'
                    LIMIT     1 ),
                  2,
                  now()::timestamp);
      END IF;
    END IF;
  END IF;
END
$$