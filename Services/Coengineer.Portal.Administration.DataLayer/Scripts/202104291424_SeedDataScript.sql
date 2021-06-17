DO $$
BEGIN
  IF (NOT EXISTS(SELECT FROM public.companies)) THEN
    INSERT INTO public.companies(id, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), N'Lend Lease', N'Lend Lease', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.companies(id, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), N'Coengineer', N'A rock solid partner for engineering and electrical services, we''re the team you need in your corner.', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.positions)) THEN
    INSERT INTO public.positions(id, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), N'Manager', 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.positions(id, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), N'Supervisor', 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
      INSERT INTO public.positions(id, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), N'Project Manager', 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
      INSERT INTO public.positions(id, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), N'Software Engineer', 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.company_positions)) THEN
    INSERT INTO public.company_positions(company_id, position_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT (SELECT id FROM public.companies WHERE name = 'Coengineer'), id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.positions;
  END IF;

  IF (NOT EXISTS(SELECT FROM public.modules)) THEN
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 1, N'Administration', N'This is the module for administrative related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 2, N'Project', N'This is the module for project related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 3, N'Timesheet', N'This is the module for timesheet related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 4, N'Timeoff', N'This is the module for timeoff related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 5, N'User', N'This is the module for user related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 6, N'Company', N'This is the module for company related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 7, N'Department', N'This is the module for department related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.modules(id, code, name, description, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 8, N'Task', N'This is the module for task related functions and services', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.roles)) THEN
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
        VALUES (gen_random_uuid(), N'SystemAdministrator', N'Can view and manage all resources including development resources', true, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'InternalAdministrator', N'Can view and manage all resources', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'InternalManager', N'Can view and manage all resources for managers', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'InternalUser', N'Can view and manage all resources for users', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimesheetAdministrator', N'Can view and manage all resources for timesheets and modify other timesheets', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimesheetApprover', N'Can approve approve other timesheets', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimesheetUser', N'Can view and manage own timesheets', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimeoffAdministrator', N'Can view and manage all resources for timeoffs and modify other timeoffs', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimeoffUser', N'Can view and manage own timeoffs', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.roles(id, name, description, is_system_admin, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimeoffApprover', N'Can approve approve other timeoffs', false, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.permissions)) THEN
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ApproverView', N'Can view the approval-path list', 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ApproverEdit', N'Can edit approval-path list', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ApprovalPathView', N'Can view the approval-path list', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ApprovalPathEdit', N'Can edit approval-path list', 4, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'RoleView', N'Can View Roles', 5, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'RoleEdit', N'Can Edit Roles', 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'RoleManage', N'Can Assign Roles', 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'UserView', N'Can view its own user profile', 8, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'UserEdit', N'Can edit its own user profile', 9, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'UserManage', N'Can Manage Users Data and assign roles and permission to user', 10, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimesheetView', N'Can View Timesheet', 11, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimesheetEdit', N'Can Edit Timesheet', 12, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimesheetManage', N'Can Manage Timesheet', 13, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ProjectView', N'Can View Project', 14, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ProjectEdit', N'Can Edit Project', 15, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ProjectManage', N'Can Manage Project', 16, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ReportView', N'Can View Reports', 17, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ReportEdit', N'Can Edit Reports', 18, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'ReportManage', N'Can Manage Reports', 19, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimeOffView', N'Can View Timeoff', 20, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimeOffEdit', N'Can Edit Timeoff', 21, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'TimeOffManage', N'Can Manage Timeoff', 22, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'CompanyView', N'Can View Companies', 23, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'CompanyEdit', N'Can Edit Companies', 24, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'CompanyManage', N'Can Manage Companies', 25, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'DepartmentView', N'Can View Departments', 26, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'DepartmentEdit', N'Can Edit Departments', 27, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'DepartmentManage', N'Can Manage Departments', 28, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'PositionView', N'Can View Positions', 29, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'PositionEdit', N'Can Edit Positions', 30, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'PositionManage', N'Can Manage Positions', 31, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'GeneralSettingManage', N'Can Manage General Settings', 32, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.permissions(id, name, description, code, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'JobView', N'Can view Jobs', 33, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.role_permissions)) THEN
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'SystemAdministrator';
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'InternalAdministrator';
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'InternalManager';
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'InternalUser' AND p.name IN ('CompanyView', 'DepartmentView', 'JobView', 'PositionView', 'ProjectView', 'TimeOffEdit', 'TimeOffView', 'TimesheetEdit', 'TimesheetView', 'UserEdit', 'UserView');
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'TimesheetAdministrator' AND p.name IN ('CompanyView', 'DepartmentView', 'JobView', 'PositionView', 'ProjectView', 'ReportEdit', 'ReportManage', 'ReportView', 'TimesheetEdit', 'TimesheetManage', 'TimesheetView', 'UserEdit', 'UserView');
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'TimesheetUser' AND p.name IN ('CompanyView', 'DepartmentView', 'JobView', 'PositionView', 'ProjectView', 'TimesheetEdit', 'TimesheetView', 'UserEdit', 'UserView');
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'TimesheetApprover' AND p.name IN ('CompanyView', 'DepartmentView', 'JobView', 'PositionView', 'ProjectView', 'ReportEdit', 'ReportManage', 'ReportView', 'TimesheetEdit', 'TimesheetManage', 'TimesheetView', 'UserEdit', 'UserView');
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'TimeoffApprover' AND p.name IN ('CompanyView', 'DepartmentView', 'JobView', 'PositionView', 'ProjectView', 'ReportEdit', 'ReportManage', 'ReportView', 'TimeOffEdit', 'TimeOffManage', 'TimeOffView', 'UserEdit', 'UserView');
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'TimeoffUser' AND p.name IN ('CompanyView', 'DepartmentView', 'JobView', 'PositionView', 'ProjectView', 'TimeOffEdit', 'TimeOffView', 'UserEdit', 'UserView');
    INSERT INTO public.role_permissions(role_id, permission_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      SELECT r.id, p.id, gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL FROM public.roles r CROSS JOIN public.permissions p WHERE r.name = 'TimeoffAdministrator' AND p.name IN ('CompanyView', 'DepartmentView', 'JobView', 'PositionView', 'ProjectView', 'ReportEdit', 'ReportManage', 'ReportView', 'TimeOffEdit', 'TimeOffManage', 'TimeOffView', 'UserEdit', 'UserView');
  END IF;

  IF (NOT EXISTS(SELECT FROM public.columns)) THEN
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'employeeId', N'Employee Id', 1, 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'email', N'Email', 5, 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'userName', N'User Name', 5, 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'mobilePhone', N'Mobile Phone', 1, 1, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'projectName', N'Project Name', 5, 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'taskName', N'Task Name', 5, 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'dateEntry', N'Date Entry', 3, 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'dateFrom', N'Date From', 3, 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'dateTo', N'Date To', 3, 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'timeIn', N'Time In', 4, 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'timeOut', N'Time Out', 4, 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'totalHours', N'Total Hours', 2, 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'comment', N'Comment', 1, 6, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'type', N'Type', 5, 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'range', N'Range', 5, 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'dateEntry', N'Date Entry', 3, 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'dateFrom', N'Date From', 3, 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'dateTo', N'Date To', 3, 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'durationInHours', N'Duration (Hours)', 2, 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.columns(id, field, name, type, entity_type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'comment', N'Comment', 1, 7, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.module_templates)) THEN
    INSERT INTO public.module_templates(id, name, description, module_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'Timesheet', N'This template is used to output timesheet reports', (SELECT id FROM public.modules WHERE name = 'Timesheet'), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_templates(id, name, description, module_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), N'Timeoff', N'This template is used to output timeoff reports', (SELECT id FROM public.modules WHERE name = 'Timeoff'), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;
  
  IF (NOT EXISTS(SELECT FROM public.module_template_column_groups)) THEN
    INSERT INTO public.module_template_column_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timesheet'), 1, N'User Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_column_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timesheet'), 2, N'Timesheet Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_column_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timesheet'), 3, N'Timesheet Period', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_column_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timeoff'), 1, N'User Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_column_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timeoff'), 2, N'Timeoff Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_column_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timeoff'), 3, N'Timeoff Period', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.module_template_columns)) THEN
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 1, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'employeeId' AND entity_type = 1), 0, N'employeeId', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 2, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'userName' AND entity_type = 1), 0, N'userNames', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 3, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'email' AND entity_type = 1), 0, N'emails', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 4, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'mobilePhone' AND entity_type = 1), 0, N'mobilePhone', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 5, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Period'), (SELECT id FROM public.columns WHERE field = 'dateEntry' AND entity_type = 6), 0, N'dateEntry', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 6, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'timeIn' AND entity_type = 6), 0, N'timeIn', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 7, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'timeOut' AND entity_type = 6), 0, N'timeOut', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 8, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'totalHours' AND entity_type = 6), 2, N'totalHours', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 9, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'projectName' AND entity_type = 2), 0, N'projectNames', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 10, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'taskName' AND entity_type = 3), 0, N'taskNames', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 11, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'comment' AND entity_type = 6), 0, N'comment', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 1, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'employeeId' AND entity_type = 1), 0, N'employeeId', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 2, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'userName' AND entity_type = 1), 0, N'userNames', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 3, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'email' AND entity_type = 1), 0, N'emails', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 4, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'mobilePhone' AND entity_type = 1), 0, N'mobilePhone', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 5, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Period'), (SELECT id FROM public.columns WHERE field = 'dateEntry' AND entity_type = 7), 0, N'dateEntry', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 6, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'type' AND entity_type = 7), 0, N'types', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 7, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'range' AND entity_type = 7), 0, N'ranges', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 8, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'durationInHours' AND entity_type = 7), 2, N'durationInHours', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_columns(id, display_order, module_template_group_id, column_id, operator, field_name, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
      VALUES (gen_random_uuid(), 9, (SELECT id FROM public.module_template_column_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'comment' AND entity_type = 7), 0, N'comment', now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.module_template_filter_groups)) THEN
    INSERT INTO public.module_template_filter_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timesheet'), 1, N'User Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filter_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timesheet'), 2, N'Timesheet Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filter_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timesheet'), 3, N'Timesheet Period', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filter_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timeoff'), 1, N'User Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filter_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timeoff'), 3, N'Timeoff Period', 2, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filter_groups(id, module_template_id, display_order, name, type, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), (SELECT id FROM public.module_templates WHERE name = 'Timeoff'), 2, N'Timeoff Details', 3, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.module_template_filters)) THEN
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 1, N'employeeId', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'employeeId' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 2, N'userNames', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'userName' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 3, N'emails', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'email' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 4, N'mobilePhone', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'mobilePhone' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 5, N'dateEntry', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Period'), (SELECT id FROM public.columns WHERE field = 'dateEntry' AND entity_type = 6), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 6, N'dateFrom', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Period'), (SELECT id FROM public.columns WHERE field = 'dateFrom' AND entity_type = 6), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 7, N'dateTo', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Period'), (SELECT id FROM public.columns WHERE field = 'dateTo' AND entity_type = 6), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 8, N'timeIn', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'timeIn' AND entity_type = 6), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 9, N'timeOut', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'timeOut' AND entity_type = 6), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 10, N'totalHours', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'totalHours' AND entity_type = 6), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 11, N'projectNames', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'projectName' AND entity_type = 2), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 12, N'taskNames', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'taskName' AND entity_type = 3), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 13, N'comment', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timesheet') AND name = 'Timesheet Details'), (SELECT id FROM public.columns WHERE field = 'comment' AND entity_type = 6), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 1, N'employeeId', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'employeeId' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 2, N'userNames', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'userName' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 3, N'emails', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'email' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 4, N'mobilePhone', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'User Details'), (SELECT id FROM public.columns WHERE field = 'mobilePhone' AND entity_type = 1), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 5, N'dateEntry', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Period'), (SELECT id FROM public.columns WHERE field = 'dateEntry' AND entity_type = 7), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 6, N'dateFrom', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Period'), (SELECT id FROM public.columns WHERE field = 'dateFrom' AND entity_type = 7), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 7, N'dateTo', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Period'), (SELECT id FROM public.columns WHERE field = 'dateTo' AND entity_type = 7), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 8, N'types', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'type' AND entity_type = 7), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 9, N'ranges', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'range' AND entity_type = 7), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 10, N'durationInHours', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'durationInHours' AND entity_type = 7), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
    INSERT INTO public.module_template_filters(id, display_order, field_name, module_template_filter_group_id, column_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), 11, N'comment', (SELECT id FROM public.module_template_filter_groups WHERE module_template_id = (SELECT id FROM module_templates WHERE name = 'Timeoff') AND name = 'Timeoff Details'), (SELECT id FROM public.columns WHERE field = 'comment' AND entity_type = 7), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.users)) THEN
    INSERT INTO public.users(id, employee_id, first_name, middle_name, last_name, email, mobile_phone, time_zone, status, last_login_on, company_id, department_id, position_id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES (gen_random_uuid(), NULL, 'Coengineer', NULL, 'Admin', 'ce-admin@coengineer.com.au', '0', NULL, 1, NULL, NULL, NULL, NULL, now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;

  IF (NOT EXISTS(SELECT FROM public.user_roles)) THEN
    INSERT INTO public.user_roles(user_id, role_id, id, created_on, creator_id, created_by, updated_on, updater_id, updated_by)
	    VALUES ((SELECT id FROM public.users WHERE email = 'ce-admin@coengineer.com.au'), (SELECT id FROM public.roles WHERE name = 'SystemAdministrator'), gen_random_uuid(), now()::timestamp, NULL, NULL, NULL, NULL, NULL);
  END IF;
END
$$
