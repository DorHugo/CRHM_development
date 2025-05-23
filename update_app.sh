#!/bin/bash

set -e

# ===========================================
# update_app.sh — pulled-based updater voor BurgerPanel
# Wordt automatisch uitgevoerd via systemd timer (03:00)
# Kan ook manueel gestart worden via main.sh
# ===========================================

APP_DIR="/var/www/Burgerpanel"
SERVICE_NAME="burgerpanel.service"
GIT_BRANCH="deployment-config"
REPO_URL="https://gitlab.com/kdg-ti/integratieproject-1/202425/21_crmh-solutions/deployment.git"
GIT_USERNAME=$(gcloud secrets versions access latest --secret=gitlab-username)
GIT_TOKEN=$(gcloud secrets versions access latest --secret=gitlab-deploy-token)



LOG_FILE="/var/log/update_app.log"

echo "==[ $(date) — Start update check ]==" >> "$LOG_FILE"

cd "$APP_DIR"
echo "Git fetch..." >> "$LOG_FILE"
git fetch origin "$GIT_BRANCH"

LOCAL_HASH=$(git rev-parse HEAD)
REMOTE_HASH=$(git rev-parse origin/"$GIT_BRANCH")

if [ "$LOCAL_HASH" = "$REMOTE_HASH" ]; then
  echo "Geen updates gevonden. Laatste commit: $LOCAL_HASH" >> "$LOG_FILE"
  exit 0
fi

echo "Nieuwe commit gevonden. Updaten..." >> "$LOG_FILE"
git reset --hard origin/"$GIT_BRANCH"
git clean -fd

# === Frontend build ===
echo "NPM installeren & builden..." >> "$LOG_FILE"
cd BurgerPanelUI-MVC/ClientApp
npm install >> "$LOG_FILE" 2>&1
npm run build >> "$LOG_FILE" 2>&1

# === Backend build ===
echo ".NET publish..." >> "$LOG_FILE"
cd "$APP_DIR/BurgerPanelUI-MVC"
dotnet publish -c Release -o "$APP_DIR/PublishOutput" >> "$LOG_FILE" 2>&1

if [ ! -f "$APP_DIR/PublishOutput/BurgerPanelUI-MVC.dll" ]; then
  echo "Build gefaald. Geen DLL output gevonden. Service niet herstart." >> "$LOG_FILE"
  exit 1
fi

# === Service restart ===
echo "Service herstarten..." >> "$LOG_FILE"
systemctl restart "$SERVICE_NAME"
