using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockCandlestickAnalyzer
{
	public class aCandlestick
	{


		/// <summary>
		/// The date and time of the candlestick period, stored as a DateTime object. Expected to be in ISO 8601 format (e.g. 2025-11-28T05:00:00.000Z) when parsed from CSV.
		/// </summary>
		public DateTime date { get; set; }

		/// <summary>
		/// The opening price of the candlestick period, stored as a decimal. Expected to be rounded to 2 decimal places when parsed from CSV.
		/// </summary>
		public decimal open { get; set; }

		/// <summary>
		/// The highest price of the candlestick period, stored as a decimal. Expected to be rounded to 2 decimal places when parsed from CSV.
		/// </summary>
		public decimal high { get; set; }

		/// <summary>
		/// The lowest price of the candlestick period, stored as a decimal. Expected to be rounded to 2 decimal places when parsed from CSV.
		/// </summary>
		public decimal low { get; set; }

		/// <summary>
		/// The closing price of the candlestick period, stored as a decimal. Expected to be rounded to 2 decimal places when parsed from CSV.
		/// </summary>
		public decimal close { get; set; }

		/// <summary>
		/// The total volume traded during the candlestick period, stored as an unsigned long (ulong).
		/// </summary>
		public ulong volume { get; set; }



		/// <summary>
		/// Default constructor
		/// </summary>
		public aCandlestick() { }

		/// <summary>
		/// Initializes a new <see cref="aCandlestick"/> instance with explicitly provided values.
		/// </summary>
		/// <param name="date">The date and time of the candlestick period.</param>
		/// <param name="open">The opening price of the candlestick period.</param>
		/// <param name="high">The highest price of the candlestick period.</param>
		/// <param name="low">The lowest price of the candlestick period.</param>
		/// <param name="close">The closing price of the candlestick period.</param>
		/// <param name="volume">The total volume traded during the candlestick period.</param>
		public aCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume)
		{
			this.date = date;
			this.open = open;
			this.high = high;
			this.low = low;
			this.close = close;
			this.volume = volume;

		}


		/// <summary>
		/// Copy constructor that initializes a new <see cref="aCandlestick"/> as a deep copy of <paramref name="sourceCandlestick"/>.
		/// </summary>
		/// <param name="sourceCandlestick">The <see cref="aCandlestick"/> instance to copy from.</param>
		public aCandlestick(aCandlestick sourceCandlestick)
		{

			date = sourceCandlestick.date;
			open = sourceCandlestick.open;
			high = sourceCandlestick.high;
			low = sourceCandlestick.low;
			close = sourceCandlestick.close;
			volume = sourceCandlestick.volume;


		}

		/// <summary>
		/// Initializes a new <see cref="aCandlestick"/> instance by parsing a comma-delimited CSV row.
		/// Expects at least 6 fields in the order: Date, Open, High, Low, Close, Volume.
		/// Open, High, Low, and Close are rounded to 2 decimal places.
		/// </summary>
		/// <param name="data">A raw CSV row string containing candlestick data, optionally quoted with double quotation marks.</param>
		/// <exception cref="FormatException">Thrown when required fields are missing, invalid, or inconsistent.</exception>
		public aCandlestick(String data)
		{
			if (data == null)
				throw new ArgumentNullException(nameof(data));

			var values = data.Split(',');
			if (values.Length < 6)
				throw new FormatException("Expected Date, Open, High, Low, Close, Volume.");

			// The first six fields are simple dates and numbers, optionally quoted.
			for (int i = 0; i < 6; i++)
				values[i] = values[i].Trim().Trim('"');

			date = DateTime.Parse(values[0], CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
			open = Math.Round(decimal.Parse(values[1], NumberStyles.Float, CultureInfo.InvariantCulture), 2);
			high = Math.Round(decimal.Parse(values[2], NumberStyles.Float, CultureInfo.InvariantCulture), 2);
			low = Math.Round(decimal.Parse(values[3], NumberStyles.Float, CultureInfo.InvariantCulture), 2);
			close = Math.Round(decimal.Parse(values[4], NumberStyles.Float, CultureInfo.InvariantCulture), 2);
			volume = ulong.Parse(values[5], CultureInfo.InvariantCulture);
			if (low > Math.Min(open, close) || high < Math.Max(open, close))
				throw new FormatException("High and low must contain both open and close.");

		}


	}
}
