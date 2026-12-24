using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockCandlestickAnalyzer
{
	public class aRecognizerMarubozuBullish: aRecognizer
	{
		//inherits aRecognizer constructor with ps = 1 and pn = "MarubozuBullish"
		public aRecognizerMarubozuBullish() : base(1, "MarubozuBullish") { }

		override public bool matchPattern(List<aSmartCandlestick> smartCandlesticks)
		{

			aSmartCandlestick sc = smartCandlesticks[0];
			return sc.range == sc.bodyRange && sc.isBullish;

		}



	}
}
