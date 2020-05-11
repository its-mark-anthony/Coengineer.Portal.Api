# Build runtime image and run .net core
FROM mcr.microsoft.com/dotnet/core/aspnet:3.1
WORKDIR /app
COPY /out .
ENTRYPOINT ["dotnet", "Coengineer.Portal.Administration.Api.dll"]
