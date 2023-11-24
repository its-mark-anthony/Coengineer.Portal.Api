do $$
begin

  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'users')) then

    -- Make unique index lower function for email. To prevent casing
    create unique index idx_unique_users_email_lower ON users (lower(email));

  end if;
end;
$$