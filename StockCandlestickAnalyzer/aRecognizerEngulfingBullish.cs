using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StockCandlestickAnalyzer
{
	public class aRecognizerEngulfingBullish: aRecognizer
	{
		//inherits aRecognizer constructor with ps = 2 and pn = "EnglufingBullish"
		public aRecognizerEngulfingBullish() : base(2, "EngulfingBullish") { }

		override public bool matchPattern(List<aSmartCandlestick> smartCandlesticks)
		{

			aSmartCandlestick sc1 = smartCandlesticks[0];
			aSmartCandlestick sc2 = smartCandlesticks[1];

			return sc2.bodyBottom < sc1.bodyBottom && sc2.bodyTop > sc1.bodyTop && sc2.isBullish;

		}


	}
}
