# OrderEngine

An in-memory Order Matching and Position/PnL Engine built with .NET 10 (C#).

## Project Structure
```
OrderEngine/
├── src/OrderEngine.App/
│   ├── Models/
│   │   ├── Order.cs       # Order model + enums
│   │   └── Trade.cs       # Trade record
│   ├── Engine/
│   │   ├── OrderBook.cs      # Order matching engine
│   │   └── PositionEngine.cs # Position & PnL tracker
│   └── Program.cs         # Demo
└── tests/OrderEngine.Tests/
    ├── OrderBookTests.cs
    └── PositionEngineTests.cs
```

## How to Run
```bash
dotnet run --project src/OrderEngine.App/OrderEngine.App.csproj
```

## How to Test
```bash
dotnet test tests/OrderEngine.Tests/OrderEngine.Tests.csproj
```

## Task 1 — Order Matching Engine

Supports commands: `NEW`, `CANCEL`, `MODIFY`, `PRINT`

- BUY matches against lowest SELL (best ask)
- SELL matches against highest BUY (best bid)
- Price-time priority enforced via `SortedDictionary<decimal, Queue<Order>>`
- Partial fills supported
- MODIFY = cancel + resubmit (loses time priority)

## Task 2 — Position & PnL Engine

Supports commands: `FILL`, `PRICE`, `PRINT`

| Field | Description |
|---|---|
| NetQty | Net position (buys - sells) |
| AvgPrice | Volume-weighted average entry price |
| RealizedPnL | PnL from closed portions |
| UnrealizedPnL | PnL on open position at market price |