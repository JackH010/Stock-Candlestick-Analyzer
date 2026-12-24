namespace StockCandlestickAnalyzer
{
	partial class Project_Form
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.Windows.Forms.DataVisualization.Charting.LineAnnotation lineAnnotation1 = new System.Windows.Forms.DataVisualization.Charting.LineAnnotation();
			System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
			System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
			System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
			System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
			System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
			System.Windows.Forms.DataVisualization.Charting.Title title1 = new System.Windows.Forms.DataVisualization.Charting.Title();
			this.Button_LoadStock = new System.Windows.Forms.Button();
			this.Button_Update = new System.Windows.Forms.Button();
			this.OpenFileDialog_SelectStock = new System.Windows.Forms.OpenFileDialog();
			this.DateTimePicker_EndDate = new System.Windows.Forms.DateTimePicker();
			this.DateTimePicker_StartDate = new System.Windows.Forms.DateTimePicker();
			this.Label_StartDate = new System.Windows.Forms.Label();
			this.Label_EndDate = new System.Windows.Forms.Label();
			this.chart_Stock = new System.Windows.Forms.DataVisualization.Charting.Chart();
			this.BindingSource_aCandlestick = new System.Windows.Forms.BindingSource(this.components);
			this.comboBox_RecognizerSelector = new System.Windows.Forms.ComboBox();
			this.label1 = new System.Windows.Forms.Label();
			this.checkBox_Annotations = new System.Windows.Forms.CheckBox();
			((System.ComponentModel.ISupportInitialize)(this.chart_Stock)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this.BindingSource_aCandlestick)).BeginInit();
			this.SuspendLayout();
			// 
			// Button_LoadStock
			// 
			this.Button_LoadStock.BackColor = System.Drawing.Color.RoyalBlue;
			this.Button_LoadStock.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.Button_LoadStock.Location = new System.Drawing.Point(0, 724);
			this.Button_LoadStock.Name = "Button_LoadStock";
			this.Button_LoadStock.Size = new System.Drawing.Size(2214, 73);
			this.Button_LoadStock.TabIndex = 0;
			this.Button_LoadStock.Text = "Load Stock CSV";
			this.Button_LoadStock.UseVisualStyleBackColor = false;
			this.Button_LoadStock.Click += new System.EventHandler(this.Button_LoadStock_Click);
			// 
			// Button_Update
			// 
			this.Button_Update.AutoSize = true;
			this.Button_Update.BackColor = System.Drawing.Color.ForestGreen;
			this.Button_Update.Dock = System.Windows.Forms.DockStyle.Bottom;
			this.Button_Update.Location = new System.Drawing.Point(0, 659);
			this.Button_Update.Name = "Button_Update";
			this.Button_Update.Size = new System.Drawing.Size(2214, 65);
			this.Button_Update.TabIndex = 1;
			this.Button_Update.Text = "Update";
			this.Button_Update.UseVisualStyleBackColor = false;
			this.Button_Update.Click += new System.EventHandler(this.Button_Update_Click);
			// 
			// OpenFileDialog_SelectStock
			// 
			this.OpenFileDialog_SelectStock.FileName = "";
			this.OpenFileDialog_SelectStock.Filter = "All|*.csv|Yearly|*_yearly.csv|Monthly|*_monthly.csv|Weekly|*_weekly.csv|Daily|*_d" +
    "aily.csv";
			this.OpenFileDialog_SelectStock.FilterIndex = 1;
			this.OpenFileDialog_SelectStock.Multiselect = true;
			this.OpenFileDialog_SelectStock.FileOk += new System.ComponentModel.CancelEventHandler(this.OpenFileDialog_FileOk);
			// 
			// DateTimePicker_EndDate
			// 
			this.DateTimePicker_EndDate.Location = new System.Drawing.Point(120, 540);
			this.DateTimePicker_EndDate.Name = "DateTimePicker_EndDate";
			this.DateTimePicker_EndDate.Size = new System.Drawing.Size(404, 31);
			this.DateTimePicker_EndDate.TabIndex = 2;
			this.DateTimePicker_EndDate.Value = new System.DateTime(2021, 2, 28, 23, 59, 0, 0);
			// 
			// DateTimePicker_StartDate
			// 
			this.DateTimePicker_StartDate.Location = new System.Drawing.Point(120, 496);
			this.DateTimePicker_StartDate.Name = "DateTimePicker_StartDate";
			this.DateTimePicker_StartDate.Size = new System.Drawing.Size(404, 31);
			this.DateTimePicker_StartDate.TabIndex = 3;
			this.DateTimePicker_StartDate.Value = new System.DateTime(2021, 1, 28, 0, 1, 0, 0);
			// 
			// Label_StartDate
			// 
			this.Label_StartDate.AutoSize = true;
			this.Label_StartDate.Location = new System.Drawing.Point(0, 496);
			this.Label_StartDate.Name = "Label_StartDate";
			this.Label_StartDate.Size = new System.Drawing.Size(114, 25);
			this.Label_StartDate.TabIndex = 4;
			this.Label_StartDate.Text = "Start Date:";
			// 
			// Label_EndDate
			// 
			this.Label_EndDate.AutoSize = true;
			this.Label_EndDate.Location = new System.Drawing.Point(0, 545);
			this.Label_EndDate.Name = "Label_EndDate";
			this.Label_EndDate.Size = new System.Drawing.Size(107, 25);
			this.Label_EndDate.TabIndex = 5;
			this.Label_EndDate.Text = "End Date:";
			// 
			// chart_Stock
			// 
			lineAnnotation1.AnchorOffsetY = -10D;
			lineAnnotation1.Name = "T";
			this.chart_Stock.Annotations.Add(lineAnnotation1);
			chartArea1.AxisX.IsLabelAutoFit = false;
			chartArea1.AxisY.IsStartedFromZero = false;
			chartArea1.InnerPlotPosition.Auto = false;
			chartArea1.InnerPlotPosition.Height = 65F;
			chartArea1.InnerPlotPosition.Width = 90F;
			chartArea1.InnerPlotPosition.X = 5F;
			chartArea1.InnerPlotPosition.Y = 5F;
			chartArea1.Name = "ChartArea_candlesticks";
			chartArea2.AxisY.IsStartedFromZero = false;
			chartArea2.AxisY2.IsStartedFromZero = false;
			chartArea2.Name = "ChartArea_Volume";
			this.chart_Stock.ChartAreas.Add(chartArea1);
			this.chart_Stock.ChartAreas.Add(chartArea2);
			this.chart_Stock.DataSource = this.BindingSource_aCandlestick;
			this.chart_Stock.Dock = System.Windows.Forms.DockStyle.Top;
			legend1.Name = "Legend1";
			this.chart_Stock.Legends.Add(legend1);
			this.chart_Stock.Location = new System.Drawing.Point(0, 0);
			this.chart_Stock.Name = "chart_Stock";
			series1.ChartArea = "ChartArea_candlesticks";
			series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Candlestick;
			series1.CustomProperties = "PriceDownColor=Red, PriceUpColor=Green";
			series1.IsXValueIndexed = true;
			series1.Legend = "Legend1";
			series1.Name = "Series_OHLC";
			series1.XValueMember = "date";
			series1.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
			series1.YValueMembers = "high, low, open, close";
			series1.YValuesPerPoint = 4;
			series2.ChartArea = "ChartArea_Volume";
			series2.IsXValueIndexed = true;
			series2.Legend = "Legend1";
			series2.Name = "Series_Volume";
			series2.XValueMember = "date";
			series2.XValueType = System.Windows.Forms.DataVisualization.Charting.ChartValueType.Date;
			series2.YValueMembers = "volume";
			this.chart_Stock.Series.Add(series1);
			this.chart_Stock.Series.Add(series2);
			this.chart_Stock.Size = new System.Drawing.Size(2214, 446);
			this.chart_Stock.TabIndex = 6;
			this.chart_Stock.Text = "chart_Stock";
			title1.BorderColor = System.Drawing.Color.White;
			title1.Name = "Title_stockChart";
			this.chart_Stock.Titles.Add(title1);
			// 
			// BindingSource_aCandlestick
			// 
			this.BindingSource_aCandlestick.DataSource = typeof(StockCandlestickAnalyzer.aCandlestick);
			// 
			// comboBox_RecognizerSelector
			// 
			this.comboBox_RecognizerSelector.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.comboBox_RecognizerSelector.FormattingEnabled = true;
			this.comboBox_RecognizerSelector.Location = new System.Drawing.Point(813, 488);
			this.comboBox_RecognizerSelector.Name = "comboBox_RecognizerSelector";
			this.comboBox_RecognizerSelector.Size = new System.Drawing.Size(218, 33);
			this.comboBox_RecognizerSelector.TabIndex = 7;
			this.comboBox_RecognizerSelector.SelectedIndexChanged += new System.EventHandler(this.comboBox_RecognizerSelector_SelectedIndexChanged);
			// 
			// label1
			// 
			this.label1.AutoSize = true;
			this.label1.Location = new System.Drawing.Point(808, 540);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(147, 25);
			this.label1.TabIndex = 8;
			this.label1.Text = "Select Pattern\r\n";
			// 
			// checkBox_Annotations
			// 
			this.checkBox_Annotations.AutoSize = true;
			this.checkBox_Annotations.Location = new System.Drawing.Point(1078, 495);
			this.checkBox_Annotations.Name = "checkBox_Annotations";
			this.checkBox_Annotations.Size = new System.Drawing.Size(214, 29);
			this.checkBox_Annotations.TabIndex = 9;
			this.checkBox_Annotations.Text = "Keep Annotations\r\n";
			this.checkBox_Annotations.UseVisualStyleBackColor = true;
			// 
			// Project_Form
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(2214, 797);
			this.Controls.Add(this.checkBox_Annotations);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.comboBox_RecognizerSelector);
			this.Controls.Add(this.chart_Stock);
			this.Controls.Add(this.Label_EndDate);
			this.Controls.Add(this.Label_StartDate);
			this.Controls.Add(this.DateTimePicker_StartDate);
			this.Controls.Add(this.DateTimePicker_EndDate);
			this.Controls.Add(this.Button_Update);
			this.Controls.Add(this.Button_LoadStock);
			this.Name = "Project_Form";
			this.Text = "Stock Candlestick Analyzer";
			((System.ComponentModel.ISupportInitialize)(this.chart_Stock)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this.BindingSource_aCandlestick)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}

		#endregion
		private System.Windows.Forms.BindingSource BindingSource_aCandlestick;
		private System.Windows.Forms.Button Button_LoadStock;
		private System.Windows.Forms.Button Button_Update;
		private System.Windows.Forms.OpenFileDialog OpenFileDialog_SelectStock;
		private System.Windows.Forms.DateTimePicker DateTimePicker_EndDate;
		private System.Windows.Forms.DateTimePicker DateTimePicker_StartDate;
		private System.Windows.Forms.Label Label_StartDate;
		private System.Windows.Forms.Label Label_EndDate;
		private System.Windows.Forms.DataVisualization.Charting.Chart chart_Stock;
		private System.Windows.Forms.ComboBox comboBox_RecognizerSelector;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.CheckBox checkBox_Annotations;
	}
}



