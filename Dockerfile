FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY MaintenanceApi.sln ./
COPY src/MaintenanceApi/MaintenanceApi.csproj src/MaintenanceApi/
COPY tests/MaintenanceApi.Tests/MaintenanceApi.Tests.csproj tests/MaintenanceApi.Tests/
RUN dotnet restore src/MaintenanceApi/MaintenanceApi.csproj
COPY src/ src/
RUN dotnet publish src/MaintenanceApi/MaintenanceApi.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app ./
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "MaintenanceApi.dll"]
