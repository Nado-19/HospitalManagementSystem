FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY HospitalManagementAPI/HospitalManagementAPI.csproj HospitalManagementAPI/
RUN dotnet restore HospitalManagementAPI/HospitalManagementAPI.csproj
COPY HospitalManagementAPI/ HospitalManagementAPI/
RUN dotnet publish HospitalManagementAPI/HospitalManagementAPI.csproj -c Release -o /app/publish --no-restore
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
RUN apt-get update && apt-get install -y --no-install-recommends curl && rm -rf /var/lib/apt/lists/*
WORKDIR /app
COPY --from=build /app/publish .
EXPOSE 8080
ENTRYPOINT ["dotnet", "HospitalManagementAPI.dll"]