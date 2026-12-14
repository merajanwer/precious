FROM node:22-bookworm-slim AS frontend-build
WORKDIR /src/frontend
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files for restore
COPY backend/Precious.sln backend/
COPY backend/src/Precious.Domain/Precious.Domain.csproj backend/src/Precious.Domain/
COPY backend/src/Precious.Application/Precious.Application.csproj backend/src/Precious.Application/
COPY backend/src/Precious.Infrastructure/Precious.Infrastructure.csproj backend/src/Precious.Infrastructure/
COPY backend/src/Precious.Api/Precious.Api.csproj backend/src/Precious.Api/

RUN dotnet restore backend/src/Precious.Api/Precious.Api.csproj

# Copy the rest of backend source and publish
COPY backend/ backend/
RUN dotnet publish backend/src/Precious.Api/Precious.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
COPY --from=frontend-build /src/frontend/dist ./wwwroot

ENV ASPNETCORE_ENVIRONMENT=Production
EXPOSE 8080

ENTRYPOINT ["sh", "-c", "export ASPNETCORE_URLS=http://0.0.0.0:${PORT:-8080}; exec dotnet Precious.Api.dll"]
