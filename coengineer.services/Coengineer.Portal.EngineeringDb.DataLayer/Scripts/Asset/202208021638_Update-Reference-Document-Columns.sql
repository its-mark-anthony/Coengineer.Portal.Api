do $$
begin

  -- Add reference_document_type_id column to device_reference_documents table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'device_reference_documents')) then
  
    alter table public.device_reference_documents
        add column reference_document_type_id uuid not null;

    alter table public.device_reference_documents
        add constraint fk_device_reference_documents_reference_document_type foreign key (reference_document_type_id) 
        references public.reference_document_types (id) match simple
        on update no action
        on delete cascade;

  end if;
end;
$$