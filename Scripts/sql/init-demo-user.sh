#!/bin/bash
# Creates (or finds) the demo user through the Identity API and publishes its Id
# to /shared/demo-user-id, so the SyntheticPortfolio agent can scope all seeded data to it.
# Development only. The password is hashed by Identity (Argon2), never written by SQL.
set -euo pipefail

SQLCMD="${SQLCMD:-/opt/mssql-tools18/bin/sqlcmd}"
IDENTITY_HOST="${IDENTITY_HOST:-identity-api}"
IDENTITY_PORT="${IDENTITY_PORT:-8080}"
OUTPUT_FILE="${OUTPUT_FILE:-/shared/demo-user-id}"
DEMO_USER_FULLNAME="${DEMO_USER_FULLNAME:-Demo User}"

require() {
  for name in "$@"; do
    if [ -z "${!name:-}" ]; then
      echo "ERROR: environment variable $name is not set" >&2
      exit 1
    fi
  done
}

# Values are embedded in JSON and T-SQL literals, so reject characters that would break them
reject_unsafe() {
  case "$2" in
    *\"*|*\\*|*\'*) echo "ERROR: $1 must not contain \", \\ or '" >&2; exit 1 ;;
  esac
}

require ASPNETCORE_ENVIRONMENT SQLSERVER_HOST SQLSERVER_PORT DB_NAME_IDENTITY \
        DB_USER_MIGRATOR DB_PASSWORD_MIGRATOR DEMO_USER_EMAIL DEMO_USER_PASSWORD

# Safety guard: never create a demo account outside Development
if [ "$ASPNETCORE_ENVIRONMENT" != "Development" ]; then
  echo "ERROR: refusing to create a demo user when ASPNETCORE_ENVIRONMENT=$ASPNETCORE_ENVIRONMENT" >&2
  exit 1
fi

reject_unsafe DEMO_USER_EMAIL "$DEMO_USER_EMAIL"
reject_unsafe DEMO_USER_PASSWORD "$DEMO_USER_PASSWORD"
reject_unsafe DEMO_USER_FULLNAME "$DEMO_USER_FULLNAME"

# Plain HTTP POST over bash /dev/tcp (no curl needed). Prints the HTTP status code.
# Runs in a subshell (command substitution), so a failed connection only ends the subshell.
register_status() {
  local body len status_line
  body=$(printf '{"fullName":"%s","email":"%s","password":"%s","confirmPassword":"%s"}' \
    "$DEMO_USER_FULLNAME" "$DEMO_USER_EMAIL" "$DEMO_USER_PASSWORD" "$DEMO_USER_PASSWORD")
  len=$(printf '%s' "$body" | wc -c)

  exec 3<>"/dev/tcp/${IDENTITY_HOST}/${IDENTITY_PORT}"
  printf 'POST /api/v1/auth/register HTTP/1.1\r\nHost: %s\r\nContent-Type: application/json\r\nContent-Length: %s\r\nConnection: close\r\n\r\n%s' \
    "$IDENTITY_HOST" "$len" "$body" >&3
  IFS= read -r -t 10 status_line <&3 || true
  echo "$status_line" | awk '{print $2}'
}

# 1) Register (retry until the Identity API accepts connections)
registered=false
for attempt in $(seq 1 30); do
  status=$(register_status 2>/dev/null || true)
  case "$status" in
    200) echo "Demo user registered."; registered=true; break ;;
    400) echo "Registration returned 400 (user probably exists already); looking it up."; break ;;
    *)   echo "Identity API not ready (status='${status:-none}'), attempt $attempt/30..."; sleep 2 ;;
  esac
done

if [ "$registered" = false ] && [ "${status:-}" != "400" ]; then
  echo "ERROR: Identity API never answered" >&2
  exit 1
fi

# 2) Read the generated Id (the migrator login has read access to the Identity database)
export SQLCMDPASSWORD="$DB_PASSWORD_MIGRATOR"
user_id=$("$SQLCMD" -S "${SQLSERVER_HOST},${SQLSERVER_PORT}" -U "$DB_USER_MIGRATOR" -C -b \
  -d "$DB_NAME_IDENTITY" -h -1 -W \
  -Q "SET NOCOUNT ON; SELECT Id FROM dbo.AspNetUsers WHERE NormalizedEmail = UPPER(N'${DEMO_USER_EMAIL}');" \
  | tr -d '[:space:]')

if ! [[ "$user_id" =~ ^[0-9A-Fa-f-]{36}$ ]]; then
  echo "ERROR: demo user not found in Identity DB. If registration returned 400, check the password policy (min 12 chars, upper, lower, digit, symbol)." >&2
  exit 1
fi

mkdir -p "$(dirname "$OUTPUT_FILE")"
printf '%s' "$user_id" > "$OUTPUT_FILE"
chmod 644 "$OUTPUT_FILE"
echo "DEMO_USER_ID=$user_id written to $OUTPUT_FILE"