# Stock Candlestick Analyzer

A C# Windows Forms desktop application for visualizing historical stock prices and trading volume, filtering data by date, and identifying candlestick patterns.

Originally developed as a software development course project, the application demonstrates object-oriented programming, CSV ingestion, time-series visualization, and pattern recognition.

## Features

- Interactive charts for open, high, low, close (OHLC) prices and trading volume.
- Date-range filtering with a chart refresh.
- Multiple CSV files can be opened in separate windows for comparison.
- Six pattern recognition options: Marubozu, bullish/bearish Marubozu, Engulfing, and bullish/bearish Engulfing.
- Chart annotations that can be retained when switching pattern types.
- Included demonstration dataset

## Getting started

### Requirements

- Windows
- Visual Studio with the **.NET desktop development** workload
- .NET Framework 4.7.2 targeting pack (and an applicable .NET Framework runtime)

### Build and run

1. Clone or download and extract this repository.
2. Open `StockCandlestickAnalyzer.sln` in Visual Studio.
3. Select **Build > Build Solution** (Ctrl+Shift+B).
4. Press **F5** to start the application.

The project copies the demo CSV into the output directory automatically on build. The app opens the synthetic dataset at startup. Use **Load Stock CSV** to open your own data, choose dates, click **Update**, and select a pattern in the dropdown.

## CSV format

The first row must be a header and the first six columns must follow this order:

```csv
Date,Open,High,Low,Close,Volume
2021-01-28,101,105,99,103,100000
2021-01-29,104,104,98,98,104500
2021-02-01,97,106,97,106,109000
```

Dates may be ISO-style date strings or ISO 8601 timestamps. Use a decimal point for prices and a whole, nonnegative number for volume. Additional columns after Volume are ignored. Inputs are sorted by date; prices are rounded to two decimals, consistent with the original project. The loader supports simple numeric CSV rows with optional quotes, not arbitrary quoted fields containing embedded commas.

The included `Data/Demo_daily.csv` is synthetic and intentionally contains example patterns. It is not actual stock performance. The original ABBV data is not bundled because its redistribution terms were not supplied; you can still load that CSV locally through the file picker.

## Design

| Component | Responsibility |
| --- | --- |
| `aCandlestick` | Stores and parses historical OHLCV data |
| `aSmartCandlestick` | Extends a candlestick with body, wick, range and direction properties |
| `StockReader` | Loads and sorts CSV records; converts them to smart candlesticks |
| `aRecognizer` | Abstract recognizer with a sliding-window search over candlesticks |
| `aRecognizer*` | Six concrete implementations of the pattern matching interface |
| `Project_Form` | Handles charting, file selection, date filtering and annotations |

The recognizer structure uses inheritance and polymorphism: the form can store every concrete recognizer in a common list and call the corresponding recognition logic without needing to implement each matching rule in the UI.

## Recognition rules

The algorithms preserve the definitions from the original course project:

- **Marubozu:** the candle's full range equals its body range; directional variants additionally check whether the close is above or below the open.
- **Engulfing:** the second candle's body strictly extends beyond both ends of the first candle's body. Directional variants additionally check the direction of the second candle.

These are simplified educational rules; they do not implement trend context, reversal confirmation, live market tracking, or trading recommendations.
