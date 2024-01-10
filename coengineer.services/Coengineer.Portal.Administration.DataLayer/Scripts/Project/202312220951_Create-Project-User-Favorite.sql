do $$
begin

  -- Project User Favorites
  create table if not exists public.project_user_favorites
  (
    id uuid not null,
    user_id uuid not null,
    project_id uuid not null,
    created_on timestamp with time zone not null,
    creator_id uuid,
    created_by text,
    updated_on timestamp with time zone,
    updater_id uuid,
    updated_by text,
    constraint pk_project_user_favorites primary key (id)
  )
  tablespace pg_default;

  create unique index if not exists idx_project_user_favorites_user_id
    on public.project_user_favorites using btree
    (user_id asc nulls last, project_id asc nulls last)
    tablespace pg_default;

end;
$$;