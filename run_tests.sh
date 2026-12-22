#!/usr/bin/env bash
set -euo pipefail
cd "$(dirname "$0")"
dotnet test MiniShop.sln --filter 'Stage!=Performance' --logger 'console;verbosity=normal'
