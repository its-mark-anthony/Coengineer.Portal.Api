# Build runtime image and run .net core
FROM mcr.microsoft.com/dotnet/aspnet:5.0
WORKDIR /app
COPY /out .
ENTRYPOINT ["dotnet", "Coengineer.Portal.Administration.Api.dll"]
