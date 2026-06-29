using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using Logix.Domain.BCM.Risk;
using MVCReport.Reports.generalReport.ViewModels;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Printing;
using System.Dynamic;

namespace MVCReport.Reports.generalReport.DevReports
{
	public partial class GeneralReport : DevExpress.XtraReports.UI.XtraReport
	{
		private List<GeneralVM> riskMatrixListInitial;
		private List<GeneralAfterVM> riskMatrixListAfter; // تغيير النوع إلى GeneralAfterVM
		private List<RatingVM> riskRatingList;
		private List<RiskSummaryVM> riskSummaryList;
		private List<RiskSummaryVM> riskMatrSummary;
		private RiskInfoVM riskInfoVM;
		public List<BcmRiskMatrixVw> BcmRiskMatrixList { get; set; } // إضافة BcmRiskMatrixList

		public GeneralReport(List<GeneralVM> riskDataInitial, List<GeneralAfterVM> riskDataAfter, List<RatingVM> riskRatingList, List<RiskSummaryVM> riskSummaryList, RiskInfoVM riskInfoVM, List<BcmRiskMatrixVw> BcmRiskMatrixList)
		{
			InitializeComponent();
			this.riskMatrixListInitial = riskDataInitial;
			this.riskMatrixListAfter = riskDataAfter;
			this.riskRatingList = riskRatingList;
			this.riskInfoVM = riskInfoVM;
			this.BcmRiskMatrixList = BcmRiskMatrixList; // تعيين BcmRiskMatrixList

			if (riskDataInitial != null && riskDataInitial.Any())
			{
				AddDynamicTable(riskDataInitial, "Risk Assessment Initial");
			}

			if (riskDataAfter != null && riskDataAfter.Any())
			{
				AddDynamicTableAfter(riskDataAfter, "Risk Assessment After"); // استخدام دالة جديدة لعرض الجدول الثاني
			}
			if(riskSummaryList != null && riskSummaryList.Any())
			{
				LoadRiskSummaryData(riskSummaryList, "Risk Summary");
			}

			// إنشاء المخطط الأول (Initial)
			if (riskSummaryList != null && riskSummaryList.Any())
			{
				CreateInitialChart(riskSummaryList);
			}

			// إضافة مسافة بين المخططين
			XRLabel spaceLabel = new XRLabel
			{
				Text = "",
				HeightF = 40 // ارتفاع المسافة
			};
			this.detailBand12.Controls.Add(spaceLabel);

			// إنشاء المخطط الثاني (After Actions)
			if (riskSummaryList != null && riskSummaryList.Any())
			{
				CreateAfterActionsChart( riskSummaryList);
			}
			LoadBcmRiskMatrixData(BcmRiskMatrixList);
            LoadRiskInfoData(riskInfoVM);
			
		}

		
		private void AddDynamicTable(List<GeneralVM> riskData, string title)
		{
			// إضافة عنوان الجدول في ReportHeaderBand
			XRLabel titleLabel = new XRLabel
			{
				Text = title,
				Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold),
				Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5),
				SizeF = new System.Drawing.SizeF(750, 30), // عرض العنوان ليتناسب مع عرض الجدول
				ForeColor = System.Drawing.Color.Black,
				TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
				LocationF = new System.Drawing.PointF(0, 10) // موقع العنوان
			};

			// إضافة العنوان إلى ReportHeaderBand
			this.groupHeaderBand2.Controls.Add(titleLabel);

			// إنشاء الجدول في DetailBand
			XRTable table = new XRTable();
			table.BeginInit();

			// تحديد عرض الأعمدة
			table.SizeF = new System.Drawing.SizeF(750, 0); // عرض الجدول
			table.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5);
			table.LocationF = new System.Drawing.PointF(0, 50); // موقع الجدول (أسفل العنوان)

			// إنشاء رأس الجدول
			XRTableRow headerRow = new XRTableRow();
			headerRow.BackColor = System.Drawing.Color.LightGray;
			headerRow.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);

			XRTableCell impactHeaderCell = new XRTableCell { Text = "Impact", WidthF = 80 }; // عرض العمود الأول
			impactHeaderCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
			headerRow.Cells.Add(impactHeaderCell);

			foreach (var key in riskData.First().Likelihoods.Keys)
			{
				XRTableCell cell = new XRTableCell { Text = key, WidthF = 70 }; // عرض الأعمدة الأخرى
				cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
				headerRow.Cells.Add(cell);
			}

			table.Rows.Add(headerRow);

			// إنشاء الصفوف مع التلوين
			int rowIndex = 0;
			foreach (var risk in riskData)
			{
				XRTableRow row = new XRTableRow();
				row.Font = new System.Drawing.Font("Arial", 9);

				XRTableCell impactCell = new XRTableCell { Text = risk.ImpactName, WidthF = 80 }; // عرض العمود الأول
				impactCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
				row.Cells.Add(impactCell);

				int colIndex = 0;
				foreach (var kvp in risk.Likelihoods)
				{
					var (color, label) = GetRiskRevisedScoreClassAndLabel(rowIndex + 1, colIndex + 1);
					XRTableCell cell = new XRTableCell { Text = $"{kvp.Value} - {label}", WidthF = 70 }; // عرض الأعمدة الأخرى
					cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

					if (!string.IsNullOrEmpty(color))
					{
						cell.BackColor = System.Drawing.ColorTranslator.FromHtml(color);
					}

					row.Cells.Add(cell);
					colIndex++;
				}

				table.Rows.Add(row);
				rowIndex++;
			}

			table.EndInit();
			this.detailBand9.Controls.Add(table); // إضافة الجدول إلى DetailBand
		}

		private void AddDynamicTableAfter(List<GeneralAfterVM> riskData, string title)
		{
			
			// إضافة عنوان الجدول
			XRLabel titleLabel = new XRLabel
			{
				Text = title,
				Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold),
				Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5),
				SizeF = new System.Drawing.SizeF(750, 30), // عرض العنوان ليتناسب مع عرض الجدول
				ForeColor = System.Drawing.Color.Black,
				TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
				LocationF = new System.Drawing.PointF(0, 10) // موقع العنوان
			};
			this.groupHeaderBand3.Controls.Add(titleLabel);

			// إنشاء الجدول
			XRTable table = new XRTable();
			table.BeginInit();

			// تحديد عرض الأعمدة
			table.SizeF = new System.Drawing.SizeF(750, 0); // عرض الجدول
			table.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5);

			// إنشاء رأس الجدول
			XRTableRow headerRow = new XRTableRow();
			headerRow.BackColor = System.Drawing.Color.LightGray;
			headerRow.Font = new System.Drawing.Font("Arial", 10, System.Drawing.FontStyle.Bold);

			XRTableCell impactHeaderCell = new XRTableCell { Text = "Impact", WidthF = 80 }; // زيادة عرض العمود الأول
			impactHeaderCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
			headerRow.Cells.Add(impactHeaderCell);

			foreach (var key in riskData.First().Likelihoods.Keys)
			{
				XRTableCell cell = new XRTableCell { Text = key, WidthF = 70 }; // عرض الأعمدة الأخرى
				cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
				headerRow.Cells.Add(cell);
			}

			table.Rows.Add(headerRow);

			// إنشاء الصفوف مع التلوين
			int rowIndex = 0;
			foreach (var risk in riskData)
			{
				XRTableRow row = new XRTableRow();
				row.Font = new System.Drawing.Font("Arial", 9);

				XRTableCell impactCell = new XRTableCell { Text = risk.ImpactName, WidthF = 80 }; // زيادة عرض العمود الأول
				impactCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
				row.Cells.Add(impactCell);

				int colIndex = 0;
				foreach (var kvp in risk.Likelihoods)
				{
					var (color, label) = GetRiskRevisedScoreClassAndLabel(rowIndex + 1, colIndex + 1);
					XRTableCell cell = new XRTableCell { Text = $"{kvp.Value} - {label}", WidthF = 70 }; // عرض الأعمدة الأخرى
					cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

					if (!string.IsNullOrEmpty(color))
					{
						cell.BackColor = System.Drawing.ColorTranslator.FromHtml(color);
					}

					row.Cells.Add(cell);
					colIndex++;
				}

				table.Rows.Add(row);
				rowIndex++;
			}

			table.EndInit();
			this.detailBand10.Controls.Add(table);
		}

		//private void LoadRiskSummaryData(List<RiskSummaryVM> riskSummaryData, string title)
		//{
		//	// إضافة عنوان الجدول
		//	XRLabel titleLabel = new XRLabel
		//	{
		//		Text = title,
		//		Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold),
		//		Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5),
		//		SizeF = new System.Drawing.SizeF(750, 30), // عرض العنوان ليتناسب مع عرض الجدول
		//		ForeColor = System.Drawing.Color.Black,
		//		TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
		//		LocationF = new System.Drawing.PointF(0, 10) // موقع العنوان
		//	};
		//	this.groupHeaderBand4.Controls.Add(titleLabel);
		//	// إنشاء الجدول
		//	XRTable table = new XRTable();
		//	table.BeginInit();

		//	// تحديد عرض الأعمدة
		//	table.WidthF = 750; // عرض الجدول
		//	table.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5);

		//	// إنشاء رأس الجدول
		//	XRTableRow headerRow = new XRTableRow();
		//	headerRow.BackColor = Color.LightGray;
		//	headerRow.Font = new Font("Arial", 10, FontStyle.Bold);

		//	headerRow.Cells.Add(new XRTableCell { Text = "Rating Name", WidthF = 150 });
		//	headerRow.Cells.Add(new XRTableCell { Text = "Initial", WidthF = 100 });
		//	headerRow.Cells.Add(new XRTableCell { Text = "After Actions", WidthF = 100 });
		//	headerRow.Cells.Add(new XRTableCell { Text = "Rating Change", WidthF = 100 });

		//	table.Rows.Add(headerRow);

		//	// إنشاء الصفوف مع التلوين
		//	foreach (var riskSummary in riskSummaryData)
		//	{
		//		XRTableRow row = new XRTableRow();
		//		row.Font = new Font("Arial", 9);

		//		// تلوين الصف بناءً على عمود Color
		//		if (!string.IsNullOrEmpty(riskSummary.Color))
		//		{
		//			row.BackColor = ColorTranslator.FromHtml(riskSummary.Color);
		//		}

		//		row.Cells.Add(new XRTableCell { Text = riskSummary.RatingName, WidthF = 150 });
		//		row.Cells.Add(new XRTableCell { Text = riskSummary.Initial.ToString(), WidthF = 100 });
		//		row.Cells.Add(new XRTableCell { Text = riskSummary.AfterActions.ToString(), WidthF = 100 });
		//		row.Cells.Add(new XRTableCell { Text = riskSummary.RatingChange.ToString(), WidthF = 100 });

		//		table.Rows.Add(row);
		//	}

		//	table.EndInit();
		//	this.detailBand11.Controls.Add(table); // إضافة الجدول إلى الـ Detail Band
		//}
		private void LoadRiskSummaryData(List<RiskSummaryVM> riskSummaryData, string title)
		{
			// إضافة عنوان الجدول
			XRLabel titleLabel = new XRLabel
			{
				Text = title,
				Font = new System.Drawing.Font("Arial", 12, FontStyle.Bold),
				Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5),
				SizeF = new System.Drawing.SizeF(750, 30), // عرض العنوان ليتناسب مع عرض الجدول
				ForeColor = System.Drawing.Color.Black,
				TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
				LocationF = new System.Drawing.PointF(0, 10) // موقع العنوان
			};
			this.groupHeaderBand4.Controls.Add(titleLabel);

			// إنشاء الجدول
			XRTable table = new XRTable();
			table.BeginInit();

			// تحديد عرض الأعمدة
			table.WidthF = 750; // عرض الجدول
			table.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5);

			// إنشاء رأس الجدول
			XRTableRow headerRow = new XRTableRow();
			headerRow.BackColor = Color.LightGray;
			headerRow.Font = new Font("Arial", 10, FontStyle.Bold);

			headerRow.Cells.Add(new XRTableCell { Text = "Rating Name", WidthF = 150 });
			headerRow.Cells.Add(new XRTableCell { Text = "Initial", WidthF = 100 });
			headerRow.Cells.Add(new XRTableCell { Text = "After Actions", WidthF = 100 });
			headerRow.Cells.Add(new XRTableCell { Text = "Rating Change", WidthF = 100 });

			table.Rows.Add(headerRow);

			// إنشاء الصفوف مع التلوين
			int totalInitial = 0;
			int totalAfterActions = 0;
			int totalRatingChange = 0;

			foreach (var riskSummary in riskSummaryData)
			{
				XRTableRow row = new XRTableRow();
				row.Font = new Font("Arial", 9);

				// تلوين الصف بناءً على عمود Color
				if (!string.IsNullOrEmpty(riskSummary.Color))
				{
					row.BackColor = ColorTranslator.FromHtml(riskSummary.Color);
				}

				row.Cells.Add(new XRTableCell { Text = riskSummary.RatingName, WidthF = 150 });
				row.Cells.Add(new XRTableCell { Text = riskSummary.Initial.ToString(), WidthF = 100 });
				row.Cells.Add(new XRTableCell { Text = riskSummary.AfterActions.ToString(), WidthF = 100 });
				row.Cells.Add(new XRTableCell { Text = riskSummary.RatingChange.ToString(), WidthF = 100 });

				table.Rows.Add(row);

				// حساب الإجماليات
				totalInitial += riskSummary.Initial;
				totalAfterActions += riskSummary.AfterActions;
				totalRatingChange += riskSummary.RatingChange;
			}

			// إضافة صف الإجمالي
			XRTableRow totalRow = new XRTableRow();
			totalRow.Font = new Font("Arial", 9, FontStyle.Bold);

			totalRow.Cells.Add(new XRTableCell { Text = "Total", WidthF = 150 });
			totalRow.Cells.Add(new XRTableCell { Text = totalInitial.ToString(), WidthF = 100 });
			totalRow.Cells.Add(new XRTableCell { Text = totalAfterActions.ToString(), WidthF = 100 });
			totalRow.Cells.Add(new XRTableCell { Text = totalRatingChange.ToString(), WidthF = 100 });

			table.Rows.Add(totalRow);

			table.EndInit();
			this.detailBand11.Controls.Add(table); // إضافة الجدول إلى الـ Detail Band
		}
		private void CreateInitialChart(List<RiskSummaryVM> riskSummaryData)
		{
			// إنشاء عنوان المخطط
			XRLabel titleLabel = new XRLabel
			{
				Text = "Residual Risk",
				Font = new Font("Arial", 14, FontStyle.Bold),
				TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
				WidthF = 600,
				HeightF = 30
			};
			this.groupHeaderBand5.Controls.Add(titleLabel);

			// إنشاء المخطط الدائري
			XRChart chart = new XRChart();
			chart.WidthF = 600;
			chart.HeightF = 400;

			// إنشاء سلسلة البيانات
			Series series = new Series("Initial", ViewType.Doughnut);

			foreach (var item in riskSummaryData)
			{
				series.Points.Add(new SeriesPoint(item.RatingName, item.Initial));
			}

			// تخصيص المخطط
			DoughnutSeriesView view = series.View as DoughnutSeriesView;
			if (view != null)
			{
				view.Border.Color = Color.White; // لون الحواف
				view.Border.Thickness = 2; // عرض الحواف
				view.HoleRadiusPercent = 40; // حجم الفتحة في المنتصف
			}

			// تخصيص الألوان
			for (int i = 0; i < riskSummaryData.Count; i++)
			{
				series.Points[i].Color = ColorTranslator.FromHtml(riskSummaryData[i].Color);
			}

			// إضافة السلسلة إلى المخطط
			chart.Series.Add(series);

			// تخصيص خيارات المخطط
			//ChartTitle chartTitle = new ChartTitle
			//{
			//	Text = "Initial Risk Summary",
			//	Font = new Font("Arial", 12, FontStyle.Bold),
			//	TextColor = Color.Black
			//};
			//chart.Titles.Add(chartTitle);

			// إضافة المخطط إلى التقرير
			this.detailBand12.Controls.Add(chart);
		}

		private void CreateAfterActionsChart(List<RiskSummaryVM> riskSummaryData)
		{
			// إنشاء عنوان المخطط
			XRLabel titleLabel = new XRLabel
			{
				Text = "Inherent Risk",
				Font = new Font("Arial", 14, FontStyle.Bold),
				TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter,
				WidthF = 600,
				HeightF = 30
			};
			this.detailBand13.Controls.Add(titleLabel);

			// إنشاء المخطط الدائري
			XRChart chart = new XRChart();
			chart.WidthF = 600;
			chart.HeightF = 400;

			// إنشاء سلسلة البيانات
			Series series = new Series("AfterActions", ViewType.Doughnut);

			foreach (var item in riskSummaryData)
			{
				series.Points.Add(new SeriesPoint(item.RatingName, item.AfterActions));
			}

			// تخصيص المخطط
			DoughnutSeriesView view = series.View as DoughnutSeriesView;
			if (view != null)
			{
				view.Border.Color = Color.White; // لون الحواف
				view.Border.Thickness = 2; // عرض الحواف
				view.HoleRadiusPercent = 40; // حجم الفتحة في المنتصف
			}

			// تخصيص الألوان
			for (int i = 0; i < riskSummaryData.Count; i++)
			{
				series.Points[i].Color = ColorTranslator.FromHtml(riskSummaryData[i].Color);
			}

			// إضافة السلسلة إلى المخطط
			chart.Series.Add(series);

			// تخصيص خيارات المخطط
			//ChartTitle chartTitle = new ChartTitle
			//{
			//	Text = "After Actions Risk Summary",
			//	Font = new Font("Arial", 12, FontStyle.Bold),
			//	TextColor = Color.Black
			//};
			//chart.Titles.Add(chartTitle);

			// إضافة المخطط إلى التقرير
			this.detailBand13.Controls.Add(chart);
		}


		private void LoadRiskInfoData(RiskInfoVM riskInfoData)
		{
			// إنشاء الجدول
			XRTable table = new XRTable();
			table.BeginInit();

			// تحديد عرض الأعمدة
			table.WidthF = 600; // عرض الجدول
			table.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5);

			// إنشاء رأس الجدول
			XRTableRow headerRow = new XRTableRow();
			headerRow.BackColor = Color.LightGray;
			headerRow.Font = new Font("Arial", 10, FontStyle.Bold);

			headerRow.Cells.Add(new XRTableCell { Text = "Metric", WidthF = 200 });
			headerRow.Cells.Add(new XRTableCell { Text = "Value", WidthF = 100 });

			table.Rows.Add(headerRow);

			// إضافة الصفوف مع البيانات
			AddTableRow(table, "Row Count (Risk)", riskInfoData.rowCounts.ToString());
			AddTableRow(table, "Total Risk Exposure", riskInfoData.totalRiskExposures.ToString("N2"));
			AddTableRow(table, "Total Treatment", riskInfoData.totalTreatments.ToString());
			AddTableRow(table, "Total Progress Percentage", riskInfoData.totalProgressPercentages.ToString("N2") + "%");

			table.EndInit();
			this.detailBand8.Controls.Add(table); // إضافة الجدول إلى الـ Detail Band
		}

		private void AddTableRow(XRTable table, string metric, string value)
		{
			XRTableRow row = new XRTableRow();
			row.Font = new Font("Arial", 9);

			row.Cells.Add(new XRTableCell { Text = metric, WidthF = 200 });
			row.Cells.Add(new XRTableCell { Text = value, WidthF = 100 });

			table.Rows.Add(row);
		}



		private void AddSpace()
		{
			XRLabel spaceLabel = new XRLabel
			{
				Text = "",
				HeightF = 40 // ارتفاع المسافة
			};
			this.detailBand9.Controls.Add(spaceLabel);
		}

		private (string color, string label) GetRiskRevisedScoreClassAndLabel(int rowIndex, int colIndex)
		{
			int adjustedRowIndex = rowIndex == 0 ? rowIndex : 6 - rowIndex;
			int value = adjustedRowIndex * colIndex;

			foreach (var rating in riskRatingList)
			{
				if (value >= rating.riskRating.MinimumValue && value <= rating.riskRating.MakimumValue)
				{
					return (rating.riskRating.Color, rating.riskRating.Name);
				}
			}

			return (null, "");
		}



		private void LoadBcmRiskMatrixData(List<BcmRiskMatrixVw> bcmRiskMatrixData)
		{
			// إنشاء الجدول
			XRTable table = new XRTable();
			table.BeginInit();

			// تحديد عرض الأعمدة
			table.WidthF = 750; // عرض الجدول
			table.Padding = new DevExpress.XtraPrinting.PaddingInfo(5, 5, 5, 5);

			// إنشاء رأس الجدول
			XRTableRow headerRow = new XRTableRow();
			headerRow.BackColor = Color.LightGray;
			headerRow.Font = new Font("Arial", 10, FontStyle.Bold);

			headerRow.Cells.Add(new XRTableCell { Text = "ID", WidthF = 50 });
			headerRow.Cells.Add(new XRTableCell { Text = "Likelyhood Initial", WidthF = 100 });
			headerRow.Cells.Add(new XRTableCell { Text = "Impact Initial", WidthF = 100 });
			headerRow.Cells.Add(new XRTableCell { Text = "Likelyhood After", WidthF = 100 });
			headerRow.Cells.Add(new XRTableCell { Text = "Impact After", WidthF = 100 });
			headerRow.Cells.Add(new XRTableCell { Text = "Risk Type", WidthF = 100 });
			headerRow.Cells.Add(new XRTableCell { Text = "Context", WidthF = 100 });

			table.Rows.Add(headerRow);

			// إضافة الصفوف مع البيانات
			foreach (var item in bcmRiskMatrixData)
			{
				XRTableRow row = new XRTableRow();
				row.Font = new Font("Arial", 9);

				row.Cells.Add(new XRTableCell { Text = item.Risksid.ToString(), WidthF = 50 });
				row.Cells.Add(new XRTableCell { Text = item.LikelyhoodIntial.ToString(), WidthF = 100 });
				row.Cells.Add(new XRTableCell { Text = item.ImpactIntial.ToString(), WidthF = 100 });
				row.Cells.Add(new XRTableCell { Text = item.LikelyHoodAfter.ToString(), WidthF = 100 });
				row.Cells.Add(new XRTableCell { Text = item.ImpactAfter.ToString(), WidthF = 100 });
				row.Cells.Add(new XRTableCell { Text = item.RiskType, WidthF = 100 });
				row.Cells.Add(new XRTableCell { Text = item.Context, WidthF = 100 });

				// تحديد لون الصف بناءً على القيم
				var (color, label) = GetRiskRevisedScoreClassAndLabel((int)item.LikelyhoodIntial, (int)item.ImpactIntial);
				if (!string.IsNullOrEmpty(color))
				{
					row.BackColor = ColorTranslator.FromHtml(color);
				}

				table.Rows.Add(row);
			}

			table.EndInit();
			this.detailBand14.Controls.Add(table); // إضافة الجدول إلى الـ Detail Band
		}
	}
}