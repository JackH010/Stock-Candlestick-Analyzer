using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace StockCandlestickAnalyzer
{
	public partial class Project_Form : Form
	{
		/// <summary>
		/// Default constructor that initializes a new instance of the Project_Form class, setting up the user interface components.
		/// </summary>
		public Project_Form()
		{
			InitializeComponent();
			BindingSource_aCandlestick.DataSource = candlesticks_filtered;
			InitializeRecognition();
		}

		/// <summary>
		/// Initializes a new instance of the Project_Form class using the specified project file path.
		/// </summary>
		/// <remarks>This constructor sets up the form's user interface components and loads form data from the
		/// provided file path. An ArgumentException may be thrown if the file path is invalid.</remarks>
		/// <param name="file_path">The path to the project file to load into the form. This parameter cannot be null or empty.</param>
		public Project_Form(string file_path) : this()
		{
			new_form_data(file_path);
			
		}

		/// <summary>
		/// A list that holds all of the aCandlestick objects loaded in from a csv file
		/// </summary>
		private List<aCandlestick> candlesticks = new List<aCandlestick>();

		/// <summary>
		/// A filtered subset of <see cref="candlesticks"/> containing only candlesticks that fall within a specified date range.
		/// </summary>
		private List<aCandlestick> candlesticks_filtered = new List<aCandlestick>();

		/// <summary>
		/// A list to hold the smartCandlesticks
		/// </summary>
		private List<aSmartCandlestick> smartCandlesticks = new List<aSmartCandlestick>();

		/// <summary>
		/// A list to hold all of the constructed recognizer objects
		/// </summary>
		private List<aRecognizer> recognizers = new List<aRecognizer>();

		/// <summary>
		/// A list to hold the names that go in the comboBox since it is dynamically filled at run time
		/// </summary>
		private List<string> dropdownItems = new List<string>();

		/// <summary>
		/// Click event handler for the Select File button. Opens a file dialog starting in the Data 
		/// directory, allowing the user to select a CSV file containing candlestick data.
		/// </summary>
		/// <param name="sender">The button that triggered the event.</param>
		/// <param name="e">Event data associated with the click event.</param>
		private void Button_LoadStock_Click(object sender, EventArgs e)
		{
			OpenFileDialog_SelectStock.InitialDirectory = Path.Combine(Application.StartupPath, "Data"); //sets the initial directory of the file dialog to the Data folder located in the same directory as the application executable
			OpenFileDialog_SelectStock.ShowDialog(); //opens the file dialog for the user to select a file. The FileOk event will be triggered if the user selects a file and clicks "Open"

		}

		/// <summary>
		/// Event handler triggered when the user successfully selects a file in the file dialog.
		/// Reads candlestick data from the selected CSV file, filters it by date range, and binds it to the chart.
		/// </summary>
		/// <param name="sender">The file dialog that triggered the event.</param>
		/// <param name="e">Event data that can be used to cancel the operation.</param>
		private void OpenFileDialog_FileOk(object sender, CancelEventArgs e)
		{

			for (int i = 0; i < OpenFileDialog_SelectStock.FileNames.Length; i++)  //loops through any additional files selected by the user in the file dialog, allowing them to load multiple stocks at once if they want
			{

				string file_path = OpenFileDialog_SelectStock.FileNames[i]; //saves the user selected file path to filePath, allowing access to the files contents
				try
				{
					Project_Form newForm = new Project_Form(file_path);
					newForm.Show();
				}
				catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException)
				{
					MessageBox.Show(this, Path.GetFileName(file_path) + ": " + ex.Message,
						"Unable to load stock data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				}

			}

		}

		/// <summary>
		/// Click event handler for the Update button. Re-filters the candlestick data based on the 
		/// current date range selection and refreshes the chart.
		/// </summary>
		/// <param name="sender">The button that triggered the event.</param>
		/// <param name="e">Event data associated with the click event.</param>

		private void Button_Update_Click(object sender, EventArgs e)
		{
			if (DateTimePicker_StartDate.Value.Date > DateTimePicker_EndDate.Value.Date)
			{
				MessageBox.Show(this, "The start date must not be after the end date.",
					"Invalid date range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}
			Date_range();  //call date_range() to update the filtered candlestick list with th new date ranges
			smartCandlesticks.Clear(); 
			chart_Stock.Annotations.Clear();  //remove annotations from graph
			
			StockReader reader = new StockReader();
			smartCandlesticks = reader.ConvertList(candlesticks_filtered);  //convert the filtered candlesticks to smartcandlesticks
			BindingSource_aCandlestick.ResetBindings(false);
			chart_Stock.DataBind();

			comboBox_RecognizerSelector.SelectedIndex = 0;  //reset comboBox to the first item 
			checkBox_Annotations.Checked = false;  //unclick check box

		}

		/// <summary>
		/// Filters the candlesticks list by the date range selected in the date pickers and populates 
		/// candlesticks_filtered with the results. Assumes candlesticks are sorted in ascending date order.
		/// </summary>
		private void Date_range()
		{
			candlesticks_filtered.Clear();  //clears list for the case when a filtering has taken place before, ensuring that the list only contains the most recent filtering results

			foreach (aCandlestick candle in candlesticks)  //loops through all candlesticks
			{
				if (candle.date.Date >= DateTimePicker_StartDate.Value.Date && candle.date.Date <= DateTimePicker_EndDate.Value.Date)  //if the date of a candlestick falls within the date range specified by the start and end date pickers, add it to the filtered list
				{
					candlesticks_filtered.Add(candle);

				}

				if (candle.date.Date > DateTimePicker_EndDate.Value.Date)
				{
					break; //breaks out of the loop early if the current candle's date is greater than the end date, since the list is sorted by date and all subsequent candles will also be outside the date range
				}

			}
		}

		/// <summary>
		/// Loads candlestick data from the specified CSV file and populates the chart with the new data.
		/// data.
		/// </summary>
		/// <remarks>This method takes a new file name and uses a chart to display the candlestick data.</remarks>
		/// <param name="file_path">The path to the CSV file containing candlestick data. The file must exist and be formatted correctly for
		/// successful reading.</param>
		private void new_form_data(string file_path)
		{

			StockReader reader = new StockReader();  //creates a new StockReader object to read CSV file
			candlesticks = reader.ReadCandlesticksFromCsv(file_path);   //calls function that returns the list of all candlesticks read from he CSV file that filePath points to, saving the data to the candlesticks list




			if (candlesticks.Count > 0 &&
				!candlesticks.Any(c => c.date.Date >= DateTimePicker_StartDate.Value.Date &&
					c.date.Date <= DateTimePicker_EndDate.Value.Date))
			{
				DateTime lastDate = candlesticks[candlesticks.Count - 1].date.Date;
				DateTime firstDate = candlesticks[0].date.Date;
				DateTimePicker_EndDate.Value = lastDate;
				DateTimePicker_StartDate.Value = lastDate.AddDays(-30) < firstDate ? firstDate : lastDate.AddDays(-30);
			}

			Date_range();  //call to Date_range function that will populate the filtered candlesticks list based on the start and end date picked by the user
			BindingSource_aCandlestick.DataSource = candlesticks_filtered;  //sets the binding sources datasource to the filtered candlesticks list whos members will now appear on the chart  
			chart_Stock.DataBind();  //calls the DataBind method of the chart to update the chart with the new data
			Text = "Stock Candlestick Analyzer - " + Path.GetFileName(file_path); //sets the form's title text to the name of the file that was just loaded

			smartCandlesticks = reader.ConvertList(candlesticks_filtered); //convert the filtered candlesticks to smartcandlesicks, saving them to a new list

		}

		/// <summary>
		/// An event handler that adds annotations to the chart when a user selects one of the dropdown options
		/// </summary>
		/// <param name="sender"></param>
		/// <param name="e"></param>
		private void comboBox_RecognizerSelector_SelectedIndexChanged(object sender, EventArgs e)
		{
			//A check to make sure the drop box is not ticked
			if (!checkBox_Annotations.Checked)
			{
				chart_Stock.Annotations.Clear(); //if the drop box saying keep annotations is not checked then reset the annotations on the graph
			}

			//if comboBox is on "Select option", then no annotations need to be added
			if (comboBox_RecognizerSelector.SelectedIndex <= 0 || comboBox_RecognizerSelector.SelectedIndex > recognizers.Count)
			{
				return;
			}


			aRecognizer rec = recognizers[comboBox_RecognizerSelector.SelectedIndex - 1];  //initializes and declares rec to hold the selected recognizer
			List<int> indicies = rec.recognizePatterns(smartCandlesticks);  //initializes and declares a list of indeicies that hold the index where recongizePattern returned true for a match

			//loop through all the indexes in the index list
			foreach (int i in indicies)
			{
				TextAnnotation T = new TextAnnotation(); //creates a new annotation object, T
				T.Text = rec.patternName; //set the annotation text to the pattern name of the selected pattern type
				T.AnchorDataPoint = chart_Stock.Series[0].Points[i]; //anchor the data point to the specific candlestick that matter pattern found to be a match 
				chart_Stock.Annotations.Add(T); //add annotations to the chart 

			}

			chart_Stock.Refresh(); //refresh chart to show annotations


		}

		/// <summary>
		/// Runs when the form loads, this method populates two lists, the recognizer list and dropdown list at run time when the form is loaded.
		/// The recognizers list will later be used to recognize smartcandlestick patterns 
		/// </summary>
		private void InitializeRecognition()
		{
			//construct all of the needed recognizer objects
			aRecognizerMarubozu marubozuRec = new aRecognizerMarubozu();
			aRecognizerMarubozuBullish marubozuBullishRec = new aRecognizerMarubozuBullish();
			aRecognizerMarubozuBearish marubozuBearishRec = new aRecognizerMarubozuBearish();
			aRecognizerEngulfing engulfingRec = new aRecognizerEngulfing();
			aRecognizerEngulfingBullish engulfingBullishRec = new aRecognizerEngulfingBullish();
			aRecognizerEngulfingBearish engulfingBearishRec = new aRecognizerEngulfingBearish();
			//add each constructed object to the forms recognizers list
			recognizers.Add(marubozuRec);
			recognizers.Add(marubozuBullishRec);
			recognizers.Add(marubozuBearishRec);
			recognizers.Add(engulfingRec);
			recognizers.Add(engulfingBullishRec);
			recognizers.Add(engulfingBearishRec);
	
			
			//add each pattern name to the dropdownItems list
			dropdownItems.Add("Select a pattern");
			dropdownItems.Add(marubozuRec.patternName);
			dropdownItems.Add(marubozuBullishRec.patternName);
			dropdownItems.Add(marubozuBearishRec.patternName);
			dropdownItems.Add(engulfingRec.patternName);
			dropdownItems.Add(engulfingBullishRec.patternName);
			dropdownItems.Add(engulfingBearishRec.patternName);
			//set the dataSource of the drop down equal to the list containing all pattern names to populate the drop box
			comboBox_RecognizerSelector.DataSource = dropdownItems;
		}

	}
}