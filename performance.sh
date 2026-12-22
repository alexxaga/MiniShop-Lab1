#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet test MiniShop.sln -c Release --filter 'Stage=Performance' --logger 'console;verbosity=detailed'
