using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockCandlestickAnalyzer
{
	public class aRecognizerMarubozuBearish: aRecognizer
	{
		//inherits aRecognizer constructor with ps = 1 and pn = "MarubozuBearish"
		public aRecognizerMarubozuBearish() : base(1, "MarubozuBearish") { }

		override public bool matchPattern(List<aSmartCandlestick> smartCandlesticks)
		{

			aSmartCandlestick sc = smartCandlesticks[0];
			return sc.range == sc.bodyRange && sc.isBearish;

		}


	}
}
