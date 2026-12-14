# Linux VPS Deployment Guide (Ubuntu 22.04/24.04 + PostgreSQL + Nginx)

Optimized for 15-20+ concurrent users on a single 1-2 vCPU Linux VPS.

## 1. Install PostgreSQL, Nginx & Certbot
```bash
sudo apt update && sudo apt install -y postgresql nginx certbot python3-certbot-nginx rsync
sudo -u postgres psql -c "CREATE USER precious_app WITH PASSWORD 'CHANGE_ME_STRONG_DB_PASSWORD';"
sudo -u postgres psql -c "CREATE DATABASE precious_db OWNER precious_app;"
```

## 2. Apply Schema (Fresh Install OR Legacy SQL Server Migration)
Fresh install with demo seed:
```bash
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/001_schema_postgres.sql
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/002_seed_phase1.sql
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/003_seed_phase2.sql
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/004_seed_phase4.sql
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/005_seed_phase5.sql
psql -U precious_app -d precious_db -h 127.0.0.1 -f database/006_seed_phase6.sql
```
If migrating existing production SQL Server data, follow [database/MIGRATE_FROM_SQLSERVER.md](../database/MIGRATE_FROM_SQLSERVER.md) and finish with `database/007_post_migration_reset_sequences.sql`.

## 3. Configure Secrets (`/etc/precious/precious.env`)
Copy `.env.example` to `/etc/precious/precious.env` (`chmod 600`) and set real `ConnectionStrings__DefaultConnection`, `Jwt__SigningKey` (32+ chars), `Cors__AllowedOrigins__0`, and `PaymentGateways__*`.

## 4. Install systemd & Nginx Config
```bash
sudo cp deployment/systemd/precious-api.service /etc/systemd/system/precious-api.service
sudo systemctl daemon-reload && sudo systemctl enable precious-api

sudo cp deployment/nginx/precious.conf /etc/nginx/sites-available/precious.conf
sudo ln -sf /etc/nginx/sites-available/precious.conf /etc/nginx/sites-enabled/precious.conf
sudo nginx -t && sudo systemctl reload nginx
```

## 5. Run Automated Build & Deploy
```bash
chmod +x deployment/deploy_vps.sh
./deployment/deploy_vps.sh
```

## 6. Enable HTTPS (SSL)
```bash
sudo certbot --nginx -d preciouscomputer.com -d www.preciouscomputer.com
```
