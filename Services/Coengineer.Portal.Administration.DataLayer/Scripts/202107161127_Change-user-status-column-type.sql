DO
$$
BEGIN
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'users')) THEN
    IF (EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'users' AND column_name = 'status')) THEN
      IF (NOT EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'users' AND column_name = 'is_active')) THEN
        ALTER TABLE public.users
          ADD COLUMN is_active boolean NOT NULL DEFAULT false;
      END IF;

      UPDATE public.users
        SET is_active = CASE WHEN status = 1 THEN true ELSE false END;

      ALTER TABLE public.users
        DROP COLUMN status;
    END IF;
  END IF;
  
  IF (EXISTS (SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'approval_path_items')) THEN
    IF (EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'approval_path_items' AND column_name = 'status')) THEN
      IF (NOT EXISTS (SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'approval_path_items' AND column_name = 'is_active')) THEN
        ALTER TABLE public.approval_path_items
          ADD COLUMN is_active boolean NOT NULL DEFAULT false;
      END IF;
      
      UPDATE public.approval_path_items
        SET is_active = CASE WHEN status = 1 THEN true ELSE false END;
        
      ALTER TABLE public.approval_path_items
        DROP COLUMN status;
    END IF;
  END IF;
END
$$
