do $$
begin
  if (select exists (select from information_schema.tables where table_schema = 'public' AND table_name = 'approval_histories')) then

  -- Get Approval Histories without created by and fill it based on creator id
    update approval_histories orig
    set 
        created_by = concat(u.first_name, ' ', u.last_name)
    from approval_histories ah inner join users u
    on ah.creator_id = u.id
    where orig.id = ah.id and orig.created_by is null;

  end if;
end;
$$