# Linux VPS Deployment Guide (Ubuntu 22.04/24.04 + PostgreSQL + Nginx)

## 1. PostgreSQL Setup
```bash
sudo apt update && sudo apt install -y postgresql nginx
sudo -u postgres psql -c "CREATE USER precious_app WITH PASSWORD 'CHANGE_ME_STRONG_DB_PASSWORD';"
sudo -u postgres psql -c "CREATE DATABASE precious_db OWNER precious_app;"
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/001_schema_postgres.sql
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/002_seed_phase1.sql
```

## 2. Build & Publish for `linux-x64`
Backend (self-contained or framework-dependent for .NET 8 Linux):
```bash
dotnet publish backend/src/Precious.Api/Precious.Api.csproj -c Release -r linux-x64 --self-contained true -o publish/api
```

Frontend:
```bash
cd frontend && npm ci && npm run build
```

## 3. Configure Environment & Systemd
Copy `publish/api` to `/var/www/precious/api`, `frontend/dist` to `/var/www/precious/frontend`, and create `/etc/precious/precious.env` from `.env.example`.

```bash
sudo cp deployment/systemd/precious-api.service /etc/systemd/system/precious-api.service
sudo systemctl daemon-reload
sudo systemctl enable --now precious-api

sudo cp deployment/nginx/precious.conf /etc/nginx/sites-available/precious.conf
sudo ln -sf /etc/nginx/sites-available/precious.conf /etc/nginx/sites-enabled/precious.conf
sudo nginx -t && sudo systemctl reload nginx
```
