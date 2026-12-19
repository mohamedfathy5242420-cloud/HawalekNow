FROM mcr.microsoft.com/dotnet/sdk:10.0.405@sha256:aff8e56307cc2389d1b07d60a2d9512402361d445be6e24630e1edf89ae50bcd AS build
WORKDIR /source
COPY global.json Directory.Build.props NuGet.Config ./
COPY backend/src/HawalekNow.Domain/*.csproj backend/src/HawalekNow.Domain/packages.lock.json backend/src/HawalekNow.Domain/
COPY backend/src/HawalekNow.Application/*.csproj backend/src/HawalekNow.Application/packages.lock.json backend/src/HawalekNow.Application/
COPY backend/src/HawalekNow.Infrastructure/*.csproj backend/src/HawalekNow.Infrastructure/packages.lock.json backend/src/HawalekNow.Infrastructure/
COPY backend/src/HawalekNow.Api/*.csproj backend/src/HawalekNow.Api/packages.lock.json backend/src/HawalekNow.Api/
RUN test "$(dotnet --version)" = "10.0.405" \
    && dotnet restore backend/src/HawalekNow.Api/HawalekNow.Api.csproj --locked-mode -p:HawalekNowAuditGate=true
COPY backend/src/ backend/src/
RUN dotnet publish backend/src/HawalekNow.Api/HawalekNow.Api.csproj \
    --configuration Release --no-restore --no-self-contained --output /app/publish -p:UseAppHost=false \
    && find /app/publish -type d -exec chmod 755 {} + \
    && find /app/publish -type f -exec chmod 644 {} +

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16@sha256:e4f02c02f087efd118ac2d279306df7ef2c686945dd9e42e53a5666564830cd7 AS runtime
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080
USER $APP_UID
COPY --from=build /app/publish ./
ENTRYPOINT ["dotnet", "HawalekNow.Api.dll"]
