# FC 27 Coin Master

Windows desktop companion for planning Ultimate Team objectives and tracking coins.

## First version
- Squad planning from a user-maintained player pool
- Basic rating and budget checks
- CSV player import
- Coin income/expense ledger
- Local JSON storage

## CSV format
Create a UTF-8 CSV with this header and column order:

`Name,Rating,Nation,League,Club,Position,Price`

Example rows must contain player data you have permission to use. Prices are manually maintained; the app does not claim live EA market access.

## Build
Requires .NET 8 SDK on Windows:

`dotnet publish FC27CoinMaster.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true`

GitHub Actions also builds the Windows x64 artifact on pushes to `main`.

## Scope
This is an offline companion/analytics tool. It does not connect to EA servers, generate coins, automate gameplay, or perform market transactions. Always follow EA's rules.
