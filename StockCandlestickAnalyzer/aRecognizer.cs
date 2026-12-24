using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace StockCandlestickAnalyzer
{

	public abstract class aRecognizer
	{
		int patternSize { get; set; }
		public string patternName { get; set; }
		
		/// <summary>
		/// A function used to find all of the indexes that a pattern certain patterns reside using the match pattern function
		/// </summary>
		/// <param name="smartCandlesticks"></param>
		/// <returns></returns>
		public List<int> recognizePatterns(List<aSmartCandlestick> smartCandlesticks){
			
			List<int> ListOfIndices = new List<int>(smartCandlesticks.Count / 10);

			for (int i = patternSize - 1; i < smartCandlesticks.Count; ++i)
			{
				if (matchPattern(smartCandlesticks.GetRange(i - (patternSize - 1), patternSize)))
				{
					ListOfIndices.Add(i);
				}

			}


			return ListOfIndices;
		}
		public abstract bool matchPattern(List<aSmartCandlestick> smartCandlesticks);
		
		/// <summary>
		/// aRecognizer constructor
		/// </summary>
		/// <param name="ps"></param>
		/// <param name="name"></param>
		public aRecognizer(int ps = 1, string name = "?")
		{
			patternSize = ps;
			patternName = name;
		}





	}
}
