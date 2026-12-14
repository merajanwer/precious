#!/usr/bin/env bash
set -euo pipefail

# Production Linux VPS deploy script for Precious Computer ERP (Ubuntu + Nginx + PostgreSQL + systemd)
# Run from repository root after setting /etc/precious/precious.env

APP_ROOT="/var/www/precious"
SERVICE_NAME="precious-api"

echo "1. Publishing ASP.NET Core 8 API for linux-x64..."
dotnet publish backend/src/Precious.Api/Precious.Api.csproj \
  -c Release -r linux-x64 --self-contained true -o /tmp/precious-publish/api

echo "2. Building React + Vite frontend..."
(cd frontend && npm ci && npm run build)

echo "3. Deploying binaries and static bundle..."
sudo mkdir -p "$APP_ROOT/api" "$APP_ROOT/frontend"
sudo systemctl stop "$SERVICE_NAME" || true
sudo rsync -av --delete /tmp/precious-publish/api/ "$APP_ROOT/api/"
sudo rsync -av --delete frontend/dist/ "$APP_ROOT/frontend/"
sudo chmod +x "$APP_ROOT/api/Precious.Api"
sudo chown -R www-data:www-data "$APP_ROOT"
rm -rf /tmp/precious-publish

echo "4. Restarting API and reloading Nginx..."
sudo systemctl start "$SERVICE_NAME"
sudo nginx -t && sudo systemctl reload nginx

echo "5. Verifying API health..."
curl -fsS http://127.0.0.1:5080/api/health/live
echo ""
curl -fsS http://127.0.0.1:5080/api/health/ready
echo ""
echo "Deployment complete."
