using System;
using System.IO;
using System.Windows.Forms;

namespace StockCandlestickAnalyzer
{
	internal static class Program
	{
		/// <summary>
		/// The main entry point for the application.
		/// </summary>
		[STAThread]
		static void Main()
		{
			Application.EnableVisualStyles();
			Application.SetCompatibleTextRenderingDefault(false);
			string filePath = Path.Combine(Application.StartupPath, "Data", "Demo_daily.csv");
			if (File.Exists(filePath))
				Application.Run(new Project_Form(filePath));
			else
				Application.Run(new Project_Form());
		}
	}
}
