# ---- Stage 1: build (big SDK image) ----
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1a. Project files only, then restore (cached until a .csproj changes)
COPY ForgeOS.Host/ForgeOS.Host.csproj ForgeOS.Host/
COPY ForgeOS.SharedKernel/ForgeOS.SharedKernel.csproj ForgeOS.SharedKernel/
COPY Modules/Tenancy/ForgeOS.Modules.Tenancy/ForgeOS.Modules.Tenancy.csproj Modules/Tenancy/ForgeOS.Modules.Tenancy/
RUN dotnet restore ForgeOS.Host/ForgeOS.Host.csproj

# 1b. Now the code, then publish
COPY . .
RUN dotnet publish ForgeOS.Host/ForgeOS.Host.csproj -c Release -o /app --no-restore

# ---- Stage 2: run (small ASP.NET runtime image) ----
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "ForgeOS.Host.dll"]