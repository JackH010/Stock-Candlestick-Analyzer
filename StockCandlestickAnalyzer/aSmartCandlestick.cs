using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace StockCandlestickAnalyzer
{

	public class aSmartCandlestick: aCandlestick
	{
		public decimal range { get; set; }
		public decimal bodyBottom { get; set; }

		public decimal bodyTop { get; set; }

		public decimal bodyRange { get; set; }

		public decimal upperRange { get; set; }

		public decimal lowerRange { get; set; }

		public bool isBullish { get; set; }

		public bool isBearish { get; set; }

		/// <summary>
		/// default constructor for aSmartCandlestick, which inherits from aCandlestick
		public aSmartCandlestick() : base() 
		{

			ComputeRanges();

		}

		/// <summary>
		/// aSmartcandlestick constructor where the user inputs all of the properties manually
		/// </summary>
		/// <param name="date"></param>
		/// <param name="open"></param>
		/// <param name="high"></param>
		/// <param name="low"></param>
		/// <param name="close"></param>
		/// <param name="volume"></param>
		public aSmartCandlestick(DateTime date, decimal open, decimal high, decimal low, decimal close, ulong volume) : base(date, open, high, low, close, volume)
		{
			ComputeRanges();
		}

		/// <summary>
		/// A constructor that creates aSmartcandlestick using a string
		/// </summary>
		/// <param name="s"></param>
		public aSmartCandlestick(string s) : base(s)
		{
			ComputeRanges();
		}


		/// <summary>
		/// aSmartcandlestick constructor that uses a candlestick to construct itself
		/// </summary>
		/// <param name="candlestick"></param>
		public aSmartCandlestick(aCandlestick candlestick) : base(candlestick)
		{
			ComputeRanges();
		}


		/// <summary>
		/// aSmartcandlestick copy constructor
		/// </summary>
		/// <param name="smartCandlestick"></param>
		public aSmartCandlestick(aSmartCandlestick smartCandlestick) : base(smartCandlestick)
		{
			ComputeRanges();
		}

		/// <summary>
		/// Computes the smart candlestick's special (non inherited) properties 
		/// </summary>
		private void ComputeRanges()
		{
			range = high - low;
			bodyBottom = Math.Min(open, close);
			bodyTop = Math.Max(open, close);
			bodyRange = bodyTop - bodyBottom;
			upperRange = high - bodyTop;
			lowerRange = bodyBottom - low;
			isBullish = close > open;
			isBearish = close < open;

		}
	}
}
