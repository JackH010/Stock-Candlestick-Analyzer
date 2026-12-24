using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockCandlestickAnalyzer
{
	public class StockReader
	{

		/// <summary>
		/// Reads a CSV file containing candlestick data and returns a list of parsed <see cref="aCandlestick"/> objects. Skips the first line assuming it is a header row.
		/// </summary>
		/// <param name="filePath">The file path to the CSV file to read from.</param>
		/// <returns>A list of <see cref="aCandlestick"/> objects parsed from the CSV file.</returns>
		public List<aCandlestick> ReadCandlesticksFromCsv(string filePath)
		{
			var candlesticks = new List<aCandlestick>();  //creates a new List of type aCandlestick to hold candlestick objects
			using (var reader = new StreamReader(filePath))  //creates a new StreamReader for filePath to read the data contained within the file connected to filePath
			{
				var header = reader.ReadLine();
				if (string.IsNullOrWhiteSpace(header))
					throw new FormatException("The CSV must contain a header row.");

				var columns = header.Split(',');
				var required = new[] { "Date", "Open", "High", "Low", "Close", "Volume" };
				if (columns.Length < required.Length ||
					!columns.Take(required.Length).Select(c => c.Trim().Trim('"'))
						.SequenceEqual(required, StringComparer.OrdinalIgnoreCase))
					throw new FormatException("The first six CSV columns must be Date, Open, High, Low, Close, Volume.");

				int lineNumber = 1;
				while (!reader.EndOfStream)
				{
					var line = reader.ReadLine();
					lineNumber++;
					if (string.IsNullOrWhiteSpace(line))
						continue;
					try
					{
						candlesticks.Add(new aCandlestick(line));
					}
					catch (Exception ex) when (ex is FormatException || ex is OverflowException)
					{
						throw new FormatException("Invalid stock data on line " + lineNumber + ": " + ex.Message, ex);
					}
				}

			}

			return candlesticks.OrderBy(candle => candle.date).ToList();

		}


		public List<aSmartCandlestick> ConvertList(List<aCandlestick> candlesticks)
		{
			var smartCandlesticks = new List<aSmartCandlestick>();  //creates a new List of type aSmartCandlestick to hold smart candlestick objects
			
			foreach (var candlestick in candlesticks)  //iterates through each candlestick object in the input list of candlesticks
			{
				var smartCandlestick = new aSmartCandlestick(candlestick);  //creates a new smart candlestick object using the information from the current candlestick object
				smartCandlesticks.Add(smartCandlestick);  //adds newly created smart candlestick object to the smartCandlesticks list
			}
			return smartCandlesticks;  //returns the list of smart candlesticks
		}

	}
}
