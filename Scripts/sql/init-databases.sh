#!/bin/bash
# Idempotent bootstrap of FinVault databases, logins and database users.
# Runs as a one-shot compose service (sqlserver-init) before database-migrator.
set -euo pipefail

export SQLCMDPASSWORD="${MSSQL_SA_PASSWORD}"
SQLCMD="/opt/mssql-tools18/bin/sqlcmd"
SERVER="${SQLSERVER_HOST},${SQLSERVER_PORT}"

# Fail early if a required variable is missing or empty
require() {
  for name in "$@"; do
    if [ -z "${!name:-}" ]; then
      echo "ERROR: environment variable $name is not set" >&2
      exit 1
    fi
  done
}

# Passwords are embedded in T-SQL string literals, so single quotes are not allowed
reject_quote() {
  case "$1" in
    *\'*) echo "ERROR: passwords must not contain a single quote (')" >&2; exit 1 ;;
  esac
}

run_sql() {
  # $1 = database, $2 = T-SQL batch
  local database="$1"
  local query="$2"

  if [ "$database" = "master" ]; then
    "$SQLCMD" -S "$SERVER" -U sa -C -b -d master -Q "$query"
  else
    "$SQLCMD" -S "$SERVER" -U sa -C -b -d master \
      -Q "USE [$database]; $query"
  fi
}

ensure_database() {
  run_sql master "IF DB_ID(N'$1') IS NULL CREATE DATABASE [$1];"
}

ensure_login() {
  # $1 = login, $2 = password (re-applied on every run so .env stays the source of truth)
  run_sql master "
    IF SUSER_ID(N'$1') IS NULL
      CREATE LOGIN [$1] WITH PASSWORD = N'$2';
    ELSE
      ALTER LOGIN [$1] WITH PASSWORD = N'$2';"
}

ensure_db_user() {
  # $1 = database, $2 = user/login, $3... = database roles
  local db="$1" user="$2"; shift 2

  run_sql "$db" "
    IF USER_ID(N'$user') IS NULL
      CREATE USER [$user] FOR LOGIN [$user];"

  for role in "$@"; do
    run_sql "$db" "
      IF NOT EXISTS (
        SELECT 1
        FROM sys.database_role_members drm
        INNER JOIN sys.database_principals r
          ON r.principal_id = drm.role_principal_id
        INNER JOIN sys.database_principals m
          ON m.principal_id = drm.member_principal_id
        WHERE r.name = N'$role'
          AND m.name = N'$user'
      )
        ALTER ROLE [$role] ADD MEMBER [$user];"
  done
}

require MSSQL_SA_PASSWORD SQLSERVER_HOST SQLSERVER_PORT DB_USER_MIGRATOR DB_PASSWORD_MIGRATOR
reject_quote "$DB_PASSWORD_MIGRATOR"

# service key -> uses DB_NAME_<KEY>, DB_USER_<KEY>, DB_PASSWORD_<KEY>
SERVICES="IDENTITY CURRENTACCOUNT INVESTMENTS PENSIONPLANS SAVINGSCERTIFICATES DOCUMENTINGESTION"

# 1) Migrator login (one login, a user in every service database)
ensure_login "$DB_USER_MIGRATOR" "$DB_PASSWORD_MIGRATOR"

for key in $SERVICES; do
  name_var="DB_NAME_${key}"; user_var="DB_USER_${key}"; pass_var="DB_PASSWORD_${key}"
  require "$name_var" "$user_var" "$pass_var"
  reject_quote "${!pass_var}"

  db="${!name_var}"; user="${!user_var}"; pass="${!pass_var}"
  echo ">> $key: database '$db', service user '$user'"

  ensure_database "$db"

  # 2) Service user: read/write only (least privilege)
  ensure_login "$user" "$pass"
  ensure_db_user "$db" "$user" db_datareader db_datawriter

  # 3) Migrator user in this database: read/write + DDL (EF migrations create/alter tables)
  ensure_db_user "$db" "$DB_USER_MIGRATOR" db_datareader db_datawriter db_ddladmin
done

echo "FinVault SQL bootstrap completed."