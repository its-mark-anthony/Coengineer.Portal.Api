delete
from      [Portal_Administration]..[ReportRowGroup];

delete
from      [Portal_Administration]..[ReportFilters];

delete
from      [Portal_Administration]..[ReportFilterColumnGroups];

delete
from      [Portal_Administration]..[ReportColumns];

delete
from      [Portal_Administration]..[ReportColumnGroups];

delete
from      [Portal_Administration]..[Reports];

delete
from      [Portal_Administration]..[ModuleTemplateColumns]
where     CreatedOn <= CAST('2021-01-12 00:00:00' as datetime);

delete
from      [Portal_Administration]..[ModuleTemplateColumnGroups]
where     CreatedOn <= CAST('2021-01-12 00:00:00' as datetime);

delete
from      [Portal_Administration]..[ModuleTemplates]
where     CreatedOn <= CAST('2021-01-12 00:00:00' as datetime);

delete
from      [Portal_Administration]..[Columns]
where     CreatedOn <= CAST('2021-01-12 00:00:00' as datetime);
