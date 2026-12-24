using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StockCandlestickAnalyzer
{
	public class aRecognizerMarubozu : aRecognizer
	{
		//inherits aRecognizer constructor with ps = 1 and pn = "Marubozu"
		public aRecognizerMarubozu() : base(1, "Marubozu") { }

		override public bool matchPattern(List<aSmartCandlestick> smartCandlesticks)
		{

			aSmartCandlestick sc = smartCandlesticks[0];
			return sc.range == sc.bodyRange;

		}


	}
}
