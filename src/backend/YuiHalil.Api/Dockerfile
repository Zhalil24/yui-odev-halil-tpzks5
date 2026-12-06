# Build context: repository root (see docker-compose.yml)
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# 1) Restore with only the project files so this layer is cached until dependencies change.
COPY global.json Directory.Build.props Directory.Packages.props ./
COPY src/backend/YuiHalil.Api/YuiHalil.Api.csproj src/backend/YuiHalil.Api/
COPY src/backend/YuiHalil.Bll/YuiHalil.Bll.csproj src/backend/YuiHalil.Bll/
COPY src/backend/YuiHalil.Dal/YuiHalil.Dal.csproj src/backend/YuiHalil.Dal/
COPY src/backend/YuiHalil.Dto/YuiHalil.Dto.csproj src/backend/YuiHalil.Dto/
COPY src/backend/YuiHalil.Entity/YuiHalil.Entity.csproj src/backend/YuiHalil.Entity/
COPY src/backend/YuiHalil.IoC/YuiHalil.IoC.csproj src/backend/YuiHalil.IoC/
COPY src/backend/YuiHalil.Model/YuiHalil.Model.csproj src/backend/YuiHalil.Model/
COPY src/backend/YuiHalil.Utility/YuiHalil.Utility.csproj src/backend/YuiHalil.Utility/
RUN dotnet restore src/backend/YuiHalil.Api/YuiHalil.Api.csproj

# 2) Build and publish.
COPY src/backend/ src/backend/
RUN dotnet publish src/backend/YuiHalil.Api/YuiHalil.Api.csproj -c Release -o /app/publish --no-restore /p:UseAppHost=false

# Small runtime image, runs as the non-root "app" user.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
COPY --from=build /app/publish .
USER $APP_UID
ENTRYPOINT ["dotnet", "YuiHalil.Api.dll"]
