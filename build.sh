echo "building all dotnet packages"

SOURCE_DIR=$(pwd)
OUTPUT_DIR_NAME=out

dotnet restore ${SOURCE_DIR}

dotnet publish ${SOURCE_DIR}/Coengineer.Portal.Api -c Release -o ${SOURCE_DIR}/Coengineer.Portal.Api/${OUTPUT_DIR_NAME}
dotnet publish ${SOURCE_DIR}/Coengineer.Portal.Project.Api -c Release -o ${SOURCE_DIR}/Coengineer.Portal.Project.Api/${OUTPUT_DIR_NAME}
dotnet publish ${SOURCE_DIR}/Coengineer.Portal.Timesheet.Api -c Release -o ${SOURCE_DIR}/Coengineer.Portal.Timesheet.Api/${OUTPUT_DIR_NAME}
dotnet publish ${SOURCE_DIR}/Coengineer.Portal.User.Api -c Release -o ${SOURCE_DIR}/Coengineer.Portal.User.Api/${OUTPUT_DIR_NAME}
# dotnet publish ${SOURCE_DIR}/Coengineer.Portal.Approver.Api -c Release -o ${SOURCE_DIR}/Coengineer.Portal.Approver.Api/${OUTPUT_DIR_NAME}