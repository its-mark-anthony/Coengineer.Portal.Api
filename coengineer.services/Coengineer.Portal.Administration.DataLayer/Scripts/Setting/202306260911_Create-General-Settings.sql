do $$
begin
  -- Create setting_companies table
  create table if not exists public.setting_companies (
    id uuid not null,
    company_id uuid not null,
    key text not null,
    value text not null,

    constraint pk_setting_companies primary key (id),
    constraint fk_setting_companies_companies_company_id foreign key (company_id)
      references public.companies (id) match simple
      on update no action
      on delete no action
  );

  -- Create setting_users table
  create table if not exists public.setting_users (
    id uuid not null,
    user_id uuid not null,
    key text not null,
    value text not null,

    constraint pk_setting_users primary key (id),
    constraint fk_setting_users_users_user_id foreign key (user_id)
      references public.users (id) match simple
      on update no action
      on delete no action
  );
end;
$$