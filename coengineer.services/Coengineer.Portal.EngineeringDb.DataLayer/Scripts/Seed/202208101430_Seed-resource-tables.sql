do $$
begin
  if (not exists(select from public.tags)) then
    insert into public.tags(id, asset_name, asset_description, created_on)
      values (gen_random_uuid(), N'Test Asset Name 1', N'Test Asset Name 1', timezone('utc', now()));
  end if;

  if (not exists(select from public.device_types)) then
    insert into public.device_types(id, type, description, created_on)
      values (gen_random_uuid(), N'Test Type 1', N'Test Type 1', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.manufacturers)) then
    insert into public.manufacturers(id, name, description, created_on)
      values (gen_random_uuid(), N'Test Manufacturer 1', N'Test Manufacturer 1', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.device_models)) then
    insert into public.device_models(id, model, description, created_on)
      values (gen_random_uuid(), N'Test Model 1', N'Test Model 1', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.reference_document_types)) then
    insert into public.reference_document_types(id, type, created_on)
      values (gen_random_uuid(), N'Test Reference Document Type 1', timezone('utc', now()));
    insert into public.reference_document_types(id, type, created_on)
      values (gen_random_uuid(), N'Test Reference Document Type 2', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.skid_numbers)) then
    insert into public.skid_numbers(id, skid, created_on)
      values (gen_random_uuid(), N'Test Skid Number 1', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.junction_box_numbers)) then
    insert into public.junction_box_numbers(id, junction, created_on)
      values (gen_random_uuid(), N'Test Junction Box Number 1', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.service_zones)) then
    insert into public.service_zones(id, zone, created_on)
      values (gen_random_uuid(), N'Test Service Zone 1', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.stand_numbers)) then
    insert into public.stand_numbers(id, stand, created_on)
      values (gen_random_uuid(), N'Test Stand Number 1', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.system_codes)) then
    insert into public.system_codes(id, code, created_on)
      values (gen_random_uuid(), N'Test System Code 1', timezone('utc', now()));
    insert into public.system_codes(id, code, created_on)
      values (gen_random_uuid(), N'Test System Code 2', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.reference_documents)) then
    insert into public.reference_documents(id, reference_document_type_id, document_number, created_on)
      values (gen_random_uuid(), (select id from public.reference_document_types where type like N'Test Reference Document Type 1'),  N'Test Reference Document 1', timezone('utc', now()));
    insert into public.reference_documents(id, reference_document_type_id, document_number, created_on)
      values (gen_random_uuid(), (select id from public.reference_document_types where type like N'Test Reference Document Type 1'),  N'Test Reference Document 2', timezone('utc', now()));
    insert into public.reference_documents(id, reference_document_type_id, document_number, created_on)
      values (gen_random_uuid(), (select id from public.reference_document_types where type like N'Test Reference Document Type 2'),  N'Test Reference Document 3', timezone('utc', now()));
  end if;
  
  if (not exists(select from public.subsystem_codes)) then
    insert into public.subsystem_codes(id, code, created_on, system_id)
      values (gen_random_uuid(), N'Test System Code 1', timezone('utc', now()), (select id from public.system_codes where code like N'Test System Code 1'));
    insert into public.subsystem_codes(id, code, created_on, system_id)
      values (gen_random_uuid(), N'Test System Code 2', timezone('utc', now()), (select id from public.system_codes where code like N'Test System Code 2'));
    insert into public.subsystem_codes(id, code, created_on, system_id)
      values (gen_random_uuid(), N'Test System Code 3', timezone('utc', now()), (select id from public.system_codes where code like N'Test System Code 2'));
  end if;
 end;
$$