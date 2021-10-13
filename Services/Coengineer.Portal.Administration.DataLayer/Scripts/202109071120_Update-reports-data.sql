do $$
declare
  report_filter record;

  report_column record;
  report_column_timesheets text array;
  report_column_timesheet text;

  report_column_timeoffs text array;
  report_column_timeoff text;

  report_column_splitted_text text array;
begin
  -- Update report_filters table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_filters')) then
    -- Update Field Name
    update public.report_filters
      set field_name = concat(upper(substring(field_name,1,1)),substring(field_name,2));

    -- Create new data for DateRange
    for report_filter in (select * from public.report_filters where field_name = 'DateFrom') loop
      insert into public.report_filters(id, display_order, field_name, display_name, data_type,
        report_filter_group_id, created_on, creator_id, created_by)
      values(gen_random_uuid(), report_filter.display_order, 'DateRange', 'Date Range', 4,
        report_filter.report_filter_group_id, timezone('utc', now()),
        '4bd5fa22-4d20-442e-a098-a734c43739ce', 'Wesley Hess');
    end loop;

    -- Delete DateFrom and DateTo
    delete from public.report_filters where field_name = 'DateFrom' or field_name = 'DateTo';

    -- Set Display Name
    update public.report_filters
      set display_name = regexp_replace(field_name, '([a-z])([A-Z])', '\1 \2','g');
  end if;

  -- Update report_columns table
  if (select exists(select from information_schema.tables where table_schema = 'public' and table_name = 'report_columns')) then
    -- Update timesheet type report
    for report_column in (select report_columns.id, report_columns.field_name from public.report_columns
      inner join public.reports on reports.id = report_columns.report_id
      where reports.entity_type = 3) loop

      -- Update field_name to convert it to PascalCase
      -- update public.report_columns
      --   set field_name = concat(upper(substring(field_name,1,1)),substring(field_name,2))
      --   where id = report_column.id;

      -- Update each records to match the actual api fields
      report_column_timesheets = (select array[
        'dateEntry: TimesheetDateEntry: Date Entry: 3',
        'projectNames: ProjectName: Project: 1',
        'taskNames: TimesheetTaskName: Task: 1',
        'timeIn: TimesheetTimeIn: Time In: 5',
        'timeOut: TimesheetTimeOut: Time Out: 5',
        'totalHours: TimesheetTotalHours: Total Hours: 2',
        'userNames: UserFullName: User: 1',
        'comment: TimesheetComment: Comment: 1',
        'billableHours: TimesheetBillableHours: Billable Hours: 2'
      ]);

      foreach report_column_timesheet in array report_column_timesheets loop
        report_column_splitted_text = string_to_array(report_column_timesheet, ': ');

        if report_column_splitted_text[1] = report_column.field_name then
          update public.report_columns
            set field_name = report_column_splitted_text[2],
              display_name = report_column_splitted_text[3],
              data_type = report_column_splitted_text[4]::integer
            where id = report_column.id;
        end if;
      end loop;
    end loop;

    -- Update timeoff type report
    for report_column in (select report_columns.id, report_columns.field_name from public.report_columns
      inner join public.reports on reports.id = report_columns.report_id
      where reports.entity_type = 4) loop

      -- Update field_name to convert it to PascalCase
      -- update public.report_columns
      --   set field_name = concat(upper(substring(field_name,1,1)),substring(field_name,2))
      --   where id = report_column.id;

      -- Update each records to match the actual api fields
      report_column_timeoffs = (select array[
        'durationInHours: TimeoffDuration: Duration: 2',
        'ranges: TimeoffDayRange: Range: 9',
        'dateEntry: TimeoffDateEntry: Date Entry: 3',
        'types: TimeoffType: Type: 9',
        'userNames: UserFullName: User: 1'
      ]);

      foreach report_column_timeoff in array report_column_timeoffs loop
        report_column_splitted_text = string_to_array(report_column_timeoff, ': ');

        if report_column_splitted_text[1] = report_column.field_name then
          update public.report_columns
            set field_name = report_column_splitted_text[2],
              display_name = report_column_splitted_text[3],
              data_type = report_column_splitted_text[4]::integer
            where id = report_column.id;
        end if;
      end loop;
    end loop;
  end if;
end
$$
