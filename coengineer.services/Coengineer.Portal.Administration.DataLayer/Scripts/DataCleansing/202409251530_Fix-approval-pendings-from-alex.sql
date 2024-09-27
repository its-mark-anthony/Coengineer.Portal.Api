do $$
declare
  target_record record;
begin

  -- obtain records that are pending to alex on invoices
  for target_record in (select a.id, a.action_status, a.approver_id, a.batch_number, a.comment, a.created_by, a.created_on, a.creator_id, a.entity_id, a.entity_reference_id, a.entity_status, a.next_approver, a.next_approver_id, a.target_entity_type, a.user_id, u.id, a1.id, u0.id, a2.id, a2.approval_history_id, a2.comment, a2.created_by, a2.created_on, a2.creator_id, a2.sub_status, u.created_by, u.created_on, u.creator_id, u.department_id, u.email, u.employee_id, u.first_name, u.is_active, u.last_login_on, u.last_name, u.middle_name, u.mobile_phone, u.position_id, u.time_zone, u.updated_by, u.updated_on, u.updater_id, a1.created_by, a1.created_on, a1.creator_id, a1.updated_by, a1.updated_on, a1.updater_id, a1.user_id, u0.created_by, u0.created_on, u0.creator_id, u0.department_id, u0.email, u0.employee_id, u0.first_name, u0.is_active, u0.last_login_on, u0.last_name, u0.middle_name, u0.mobile_phone, u0.position_id, u0.time_zone, u0.updated_by, u0.updated_on, u0.updater_id
  from approval_histories as a
  inner join users as u on a.user_id = u.id
  left join approvers as a1 on a.approver_id = a1.id
  left join users as u0 on a1.user_id = u0.id
  left join approval_history_statuses as a2 on a.id = a2.approval_history_id
  where a.target_entity_type = 11 and exists (
    select distinct 1
    from entity_module_approval_paths as e
    where e.target_entity_type = 11 and e.entity_id = a.entity_reference_id) and not exists (
    select 1
    from approval_histories as a0
    where a0.target_entity_type = 11 and exists (
        select distinct 1
        from entity_module_approval_paths as e1
        where e1.target_entity_type = 11 and e1.entity_id = a0.entity_reference_id)
        and a.entity_id = a0.entity_id and a.batch_number <= a0.batch_number and a.created_on < a0.created_on) and a.entity_status = 2 and (a.next_approver_id is null or a.next_approver_id = 'c7db648e-b1a7-43fc-a319-e0658419555a')) loop

    insert into approval_histories (id, action_status, batch_number, entity_id, target_entity_type, comment, creator_id, created_on, created_by, user_id, entity_reference_id, entity_status)
    values(gen_random_uuid(), 1, (target_record.batch_number + 1), target_record.entity_id, target_record.target_entity_type, 'Close Previous Approval and reset to Draft.', target_record.creator_id, now(), 'Developer', target_record.user_id, target_record.entity_reference_id, 1);
  end loop;

  -- obtain records that are pending to alex on procurements
  for target_record in (select a.id, a.action_status, a.approver_id, a.batch_number, a.comment, a.created_by, a.created_on, a.creator_id, a.entity_id, a.entity_reference_id, a.entity_status, a.next_approver, a.next_approver_id, a.target_entity_type, a.user_id, u.id, a1.id, u0.id, a2.id, a2.approval_history_id, a2.comment, a2.created_by, a2.created_on, a2.creator_id, a2.sub_status, u.created_by, u.created_on, u.creator_id, u.department_id, u.email, u.employee_id, u.first_name, u.is_active, u.last_login_on, u.last_name, u.middle_name, u.mobile_phone, u.position_id, u.time_zone, u.updated_by, u.updated_on, u.updater_id, a1.created_by, a1.created_on, a1.creator_id, a1.updated_by, a1.updated_on, a1.updater_id, a1.user_id, u0.created_by, u0.created_on, u0.creator_id, u0.department_id, u0.email, u0.employee_id, u0.first_name, u0.is_active, u0.last_login_on, u0.last_name, u0.middle_name, u0.mobile_phone, u0.position_id, u0.time_zone, u0.updated_by, u0.updated_on, u0.updater_id
  from approval_histories as a
  inner join users as u on a.user_id = u.id
  left join approvers as a1 on a.approver_id = a1.id
  left join users as u0 on a1.user_id = u0.id
  left join approval_history_statuses as a2 on a.id = a2.approval_history_id
  where a.target_entity_type = 10 and exists (
    select distinct 1
    from entity_module_approval_paths as e
    where e.target_entity_type = 10 and e.entity_id = a.entity_reference_id) and not exists (
    select 1
    from approval_histories as a0
    where a0.target_entity_type = 10 and exists (
        select distinct 1
        from entity_module_approval_paths as e1
        where e1.target_entity_type = 10 and e1.entity_id = a0.entity_reference_id)
        and a.entity_id = a0.entity_id and a.batch_number <= a0.batch_number and a.created_on < a0.created_on) and a.entity_status = 2 and (a.next_approver_id is null or a.next_approver_id = 'c7db648e-b1a7-43fc-a319-e0658419555a')) loop

    insert into approval_histories (id, action_status, batch_number, entity_id, target_entity_type, comment, creator_id, created_on, created_by, user_id, entity_reference_id, entity_status)
    values(gen_random_uuid(), 1, (target_record.batch_number + 1), target_record.entity_id, target_record.target_entity_type, 'Close Previous Approval and reset to Draft.', target_record.creator_id, now(), 'Developer', target_record.user_id, target_record.entity_reference_id, 1);
  end loop;
end;
$$