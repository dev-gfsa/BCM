namespace MVCReport.Reports.Crises.DevReports
{
	partial class CrisesReport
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

		#region Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			this.components = new System.ComponentModel.Container();
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CrisesReport));
			this.Detail = new DevExpress.XtraReports.UI.DetailBand();
			this.TopMargin = new DevExpress.XtraReports.UI.TopMarginBand();
			this.BottomMargin = new DevExpress.XtraReports.UI.BottomMarginBand();
			this.ReportHeader = new DevExpress.XtraReports.UI.ReportHeaderBand();
			this.xrPanel1 = new DevExpress.XtraReports.UI.XRPanel();
			this.xrLabel2 = new DevExpress.XtraReports.UI.XRLabel();
			this.xrLabel5 = new DevExpress.XtraReports.UI.XRLabel();
			this.xrPictureBox2 = new DevExpress.XtraReports.UI.XRPictureBox();
			this.xrPageInfo15 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.xrPageInfo14 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.xrPageInfo13 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.xrPageInfo12 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.xrPageInfo8 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.xrPageInfo6 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.xrPageInfo4 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.xrPageInfo11 = new DevExpress.XtraReports.UI.XRPageInfo();
			this.objectDataSource1 = new DevExpress.DataAccess.ObjectBinding.ObjectDataSource(this.components);
			((System.ComponentModel.ISupportInitialize)(this.objectDataSource1)).BeginInit();
			((System.ComponentModel.ISupportInitialize)(this)).BeginInit();
			// 
			// Detail
			// 
			this.Detail.Name = "Detail";
			this.Detail.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
			this.Detail.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
			// 
			// TopMargin
			// 
			this.TopMargin.Name = "TopMargin";
			this.TopMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
			this.TopMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
			// 
			// BottomMargin
			// 
			this.BottomMargin.Name = "BottomMargin";
			this.BottomMargin.Padding = new DevExpress.XtraPrinting.PaddingInfo(0, 0, 0, 0, 100F);
			this.BottomMargin.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopLeft;
			// 
			// ReportHeader
			// 
			this.ReportHeader.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrPanel1});
			this.ReportHeader.HeightF = 111.6667F;
			this.ReportHeader.Name = "ReportHeader";
			// 
			// xrPanel1
			// 
			this.xrPanel1.Borders = ((DevExpress.XtraPrinting.BorderSide)((((DevExpress.XtraPrinting.BorderSide.Left | DevExpress.XtraPrinting.BorderSide.Top) 
            | DevExpress.XtraPrinting.BorderSide.Right) 
            | DevExpress.XtraPrinting.BorderSide.Bottom)));
			this.xrPanel1.Controls.AddRange(new DevExpress.XtraReports.UI.XRControl[] {
            this.xrLabel2,
            this.xrLabel5,
            this.xrPictureBox2,
            this.xrPageInfo15,
            this.xrPageInfo14,
            this.xrPageInfo13,
            this.xrPageInfo12,
            this.xrPageInfo8,
            this.xrPageInfo6,
            this.xrPageInfo4,
            this.xrPageInfo11});
			this.xrPanel1.LocationFloat = new DevExpress.Utils.PointFloat(0F, 0F);
			this.xrPanel1.Name = "xrPanel1";
			this.xrPanel1.SizeF = new System.Drawing.SizeF(788.9999F, 111.6667F);
			this.xrPanel1.StylePriority.UseBorders = false;
			// 
			// xrLabel2
			// 
			this.xrLabel2.BorderColor = System.Drawing.Color.White;
			this.xrLabel2.ExpressionBindings.AddRange(new DevExpress.XtraReports.UI.ExpressionBinding[] {
            new DevExpress.XtraReports.UI.ExpressionBinding("BeforePrint", "Text", "[CriseEvent].[Name]")});
			this.xrLabel2.LocationFloat = new DevExpress.Utils.PointFloat(627.3334F, 79.16669F);
			this.xrLabel2.Multiline = true;
			this.xrLabel2.Name = "xrLabel2";
			this.xrLabel2.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrLabel2.SizeF = new System.Drawing.SizeF(146.6664F, 25.00002F);
			this.xrLabel2.StylePriority.UseBorderColor = false;
			this.xrLabel2.StylePriority.UseTextAlignment = false;
			this.xrLabel2.Text = "xrLabel2";
			this.xrLabel2.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
			// 
			// xrLabel5
			// 
			this.xrLabel5.BorderColor = System.Drawing.Color.White;
			this.xrLabel5.LocationFloat = new DevExpress.Utils.PointFloat(627.3334F, 12.16671F);
			this.xrLabel5.Multiline = true;
			this.xrLabel5.Name = "xrLabel5";
			this.xrLabel5.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrLabel5.SizeF = new System.Drawing.SizeF(146.6667F, 56.33333F);
			this.xrLabel5.StylePriority.UseBorderColor = false;
			this.xrLabel5.StylePriority.UseTextAlignment = false;
			this.xrLabel5.Text = "Saudi Grain Organisation \r\n(SAGO),  \r\nKingdom of Saudi Arabia";
			this.xrLabel5.TextAlignment = DevExpress.XtraPrinting.TextAlignment.TopCenter;
			// 
			// xrPictureBox2
			// 
			this.xrPictureBox2.BorderColor = System.Drawing.Color.White;
			this.xrPictureBox2.ImageSource = new DevExpress.XtraPrinting.Drawing.ImageSource("img", resources.GetString("xrPictureBox2.ImageSource"));
			this.xrPictureBox2.LocationFloat = new DevExpress.Utils.PointFloat(347.9243F, 10F);
			this.xrPictureBox2.Name = "xrPictureBox2";
			this.xrPictureBox2.SizeF = new System.Drawing.SizeF(99.99997F, 94.16672F);
			this.xrPictureBox2.Sizing = DevExpress.XtraPrinting.ImageSizeMode.ZoomImage;
			this.xrPictureBox2.StylePriority.UseBorderColor = false;
			// 
			// xrPageInfo15
			// 
			this.xrPageInfo15.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo15.LocationFloat = new DevExpress.Utils.PointFloat(118.6405F, 81.16671F);
			this.xrPageInfo15.Name = "xrPageInfo15";
			this.xrPageInfo15.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo15.SizeF = new System.Drawing.SizeF(152.6927F, 23F);
			this.xrPageInfo15.StylePriority.UseBorderColor = false;
			this.xrPageInfo15.TextFormatString = "\'N/A";
			// 
			// xrPageInfo14
			// 
			this.xrPageInfo14.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo14.LocationFloat = new DevExpress.Utils.PointFloat(118.6404F, 58.16671F);
			this.xrPageInfo14.Name = "xrPageInfo14";
			this.xrPageInfo14.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo14.SizeF = new System.Drawing.SizeF(176.8593F, 23F);
			this.xrPageInfo14.StylePriority.UseBorderColor = false;
			this.xrPageInfo14.TextFormatString = "\'O.E.";
			// 
			// xrPageInfo13
			// 
			this.xrPageInfo13.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo13.LocationFloat = new DevExpress.Utils.PointFloat(121.1806F, 35.1667F);
			this.xrPageInfo13.Name = "xrPageInfo13";
			this.xrPageInfo13.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo13.PageInfo = DevExpress.XtraPrinting.PageInfo.DateTime;
			this.xrPageInfo13.SizeF = new System.Drawing.SizeF(176.8593F, 23F);
			this.xrPageInfo13.StylePriority.UseBorderColor = false;
			// 
			// xrPageInfo12
			// 
			this.xrPageInfo12.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo12.LocationFloat = new DevExpress.Utils.PointFloat(118.6404F, 12.16671F);
			this.xrPageInfo12.Name = "xrPageInfo12";
			this.xrPageInfo12.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo12.SizeF = new System.Drawing.SizeF(176.8593F, 23F);
			this.xrPageInfo12.StylePriority.UseBorderColor = false;
			this.xrPageInfo12.TextFormatString = "SAGO/BCM/Crises/IT/001";
			// 
			// xrPageInfo8
			// 
			this.xrPageInfo8.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo8.LocationFloat = new DevExpress.Utils.PointFloat(7.332934F, 81.16671F);
			this.xrPageInfo8.Name = "xrPageInfo8";
			this.xrPageInfo8.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo8.SizeF = new System.Drawing.SizeF(111.3076F, 23F);
			this.xrPageInfo8.StylePriority.UseBorderColor = false;
			this.xrPageInfo8.TextFormatString = "Revision Date:";
			// 
			// xrPageInfo6
			// 
			this.xrPageInfo6.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo6.LocationFloat = new DevExpress.Utils.PointFloat(7.332934F, 58.16671F);
			this.xrPageInfo6.Name = "xrPageInfo6";
			this.xrPageInfo6.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo6.SizeF = new System.Drawing.SizeF(111.3076F, 23F);
			this.xrPageInfo6.StylePriority.UseBorderColor = false;
			this.xrPageInfo6.TextFormatString = "Revision:";
			// 
			// xrPageInfo4
			// 
			this.xrPageInfo4.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo4.LocationFloat = new DevExpress.Utils.PointFloat(7.332934F, 35.1667F);
			this.xrPageInfo4.Name = "xrPageInfo4";
			this.xrPageInfo4.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo4.SizeF = new System.Drawing.SizeF(111.3075F, 23F);
			this.xrPageInfo4.StylePriority.UseBorderColor = false;
			this.xrPageInfo4.TextFormatString = "Initial Issue Date:";
			// 
			// xrPageInfo11
			// 
			this.xrPageInfo11.BorderColor = System.Drawing.Color.White;
			this.xrPageInfo11.LocationFloat = new DevExpress.Utils.PointFloat(7.332929F, 10F);
			this.xrPageInfo11.Name = "xrPageInfo11";
			this.xrPageInfo11.Padding = new DevExpress.XtraPrinting.PaddingInfo(2, 2, 0, 0, 100F);
			this.xrPageInfo11.SizeF = new System.Drawing.SizeF(111.3075F, 23F);
			this.xrPageInfo11.StylePriority.UseBorderColor = false;
			this.xrPageInfo11.TextFormatString = "Doc. No.:";
			// 
			// objectDataSource1
			// 
			this.objectDataSource1.DataSource = typeof(global::MVCReport.Reports.Crises.ViewModels.CriseViewModel);
			this.objectDataSource1.Name = "objectDataSource1";
			// 
			// CrisesReport
			// 
			this.Bands.AddRange(new DevExpress.XtraReports.UI.Band[] {
            this.Detail,
            this.TopMargin,
            this.BottomMargin,
            this.ReportHeader});
			this.ComponentStorage.AddRange(new System.ComponentModel.IComponent[] {
            this.objectDataSource1});
			this.DataSource = this.objectDataSource1;
			this.Margins = new DevExpress.Drawing.DXMargins(27F, 34F, 100F, 100F);
			this.Version = "22.2";
			((System.ComponentModel.ISupportInitialize)(this.objectDataSource1)).EndInit();
			((System.ComponentModel.ISupportInitialize)(this)).EndInit();

		}

		#endregion

		private DevExpress.XtraReports.UI.DetailBand Detail;
		private DevExpress.XtraReports.UI.TopMarginBand TopMargin;
		private DevExpress.XtraReports.UI.BottomMarginBand BottomMargin;
		private DevExpress.XtraReports.UI.ReportHeaderBand ReportHeader;
		private DevExpress.XtraReports.UI.XRPanel xrPanel1;
		private DevExpress.XtraReports.UI.XRLabel xrLabel2;
		private DevExpress.XtraReports.UI.XRLabel xrLabel5;
		private DevExpress.XtraReports.UI.XRPictureBox xrPictureBox2;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo15;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo14;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo13;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo12;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo8;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo6;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo4;
		private DevExpress.XtraReports.UI.XRPageInfo xrPageInfo11;
		private DevExpress.DataAccess.ObjectBinding.ObjectDataSource objectDataSource1;
	}
}
