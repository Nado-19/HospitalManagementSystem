FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY HospitalManagementUI/HospitalManagementUI.csproj HospitalManagementUI/
RUN dotnet restore HospitalManagementUI/HospitalManagementUI.csproj
COPY HospitalManagementUI/ HospitalManagementUI/
RUN dotnet publish HospitalManagementUI/HospitalManagementUI.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8443
ENTRYPOINT ["dotnet", "HospitalManagementUI.dll"]