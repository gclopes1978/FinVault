#!/bin/sh
set -eu

DEMO_USER_ID_FILE="/shared/demo-user-id"

if [ ! -f "$DEMO_USER_ID_FILE" ]; then
    echo "ERROR: Demo user ID file not found: $DEMO_USER_ID_FILE" >&2
    exit 1
fi

DEMO_USER_ID="$(tr -d '\r\n' < "$DEMO_USER_ID_FILE")"

if [ -z "$DEMO_USER_ID" ]; then
    echo "ERROR: Demo user ID file is empty" >&2
    exit 1
fi

export SyntheticPortfolio__DemoUserId="$DEMO_USER_ID"

exec dotnet Gclopes.FinVault.SyntheticPortfolio.dll