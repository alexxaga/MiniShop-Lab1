# Установка .NET 8 в GitHub Codespaces

```bash
curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --channel 8.0
export DOTNET_ROOT="$HOME/.dotnet"
export PATH="$DOTNET_ROOT:$PATH"
```

# Запуск

```bash
dotnet --list-sdks
bash run_tests.sh
bash coverage.sh before
bash coverage.sh after
bash performance.sh
```
