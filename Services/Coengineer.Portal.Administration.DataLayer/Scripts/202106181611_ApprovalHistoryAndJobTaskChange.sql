DO $$
BEGIN
  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'jobs')) THEN
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'jobs' AND column_name = 'resource_id')) THEN
      ALTER TABLE public.jobs
      DROP COLUMN resource_id;
    END IF;
    
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'jobs' AND column_name = 'resource_object')) THEN
      ALTER TABLE public.jobs
      DROP COLUMN resource_object;
    END IF;
  END IF;

  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'approval_histories')) THEN
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'approval_histories' AND column_name = 'updated_on')) THEN
      ALTER TABLE public.approval_histories
      DROP COLUMN updated_on;
    END IF;
    
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'approval_histories' AND column_name = 'updater_id')) THEN
      ALTER TABLE public.approval_histories
      DROP COLUMN updater_id;
    END IF;
    
    IF (SELECT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'approval_histories' AND column_name = 'updated_by')) THEN
      ALTER TABLE public.approval_histories
      DROP COLUMN updated_by;
    END IF;
    
    IF (SELECT NOT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'approval_histories' AND column_name = 'next_approver')) THEN
      ALTER TABLE public.approval_histories
      ADD COLUMN next_approver text NULL;
    END IF;

    IF (SELECT NOT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'approval_histories' AND column_name = 'next_approver')) THEN
      ALTER TABLE public.approval_histories
      ADD COLUMN next_approver_id uuid NULL;
    END IF;
  END IF;

  IF (SELECT EXISTS(SELECT FROM information_schema.tables WHERE table_schema = 'public' AND table_name = 'job_tasks')) THEN
    IF (SELECT NOT EXISTS(SELECT FROM information_schema.columns WHERE table_schema = 'public' AND table_name = 'job_tasks' AND column_name = 'event_id')) THEN
      ALTER TABLE public.job_tasks
      ADD COLUMN event_id uuid NULL;
    END IF;
  END IF;
END
$$ LANGUAGE PLPGSQL;
