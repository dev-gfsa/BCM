using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using Logix.Application.DTOs.BCM.Risk;
using MVCReport.Reports.Risk.ViewModels;
using System.Collections.Generic;
using System.Drawing;

namespace MVCReport.Reports.Risk.DevReports
{
	public partial class RiskManagement : DevExpress.XtraReports.UI.XtraReport
	{
		private RiskManagementVM _riskData;

		public RiskManagement(RiskManagementVM riskData)
		{
			InitializeComponent();
			_riskData = riskData;

			// تنفيذ العمليات المطلوبة
			LoadRiskChart();
		}

		private void LoadRiskChart()
		{
			// البحث عن عنصر XRChart في التقرير (تأكد من أن اسمه "xrChart1")
			XRChart chart = this.FindControl("xrChart1", true) as XRChart;
			if (chart != null && _riskData != null)
			{
				// مسح السلاسل الموجودة إن وجدت
				chart.Series.Clear();

				// إنشاء سلسلة لعرض النقاط كمخطط Scatter
				Series riskPointsSeries = new Series("Risk Initial", ViewType.ScatterLine);
				Series riskLinesSeries = new Series("Risk After", ViewType.Line);

				// التأكد من أن عدد عناصر RiskAssessment وRiskMitigation متطابق
				int count = Math.Min(_riskData.RiskAssessment.Count, _riskData.RiskMitigation.Count);
				for (int i = 0; i < count; i++)
				{
					var assessment = _riskData.RiskAssessment[i];
					var mitigation = _riskData.RiskMitigation[i];

					// إضافة النقطة الأولى (التقييم الأولي)
					riskPointsSeries.Points.Add(new SeriesPoint(assessment.RiskLikelyhood, assessment.TotalImpact));

					// إضافة النقطة الثانية (المعالجة)
					riskPointsSeries.Points.Add(new SeriesPoint(mitigation.RivisedLikelihood, mitigation.RivisedRisdualRiskimpact));

					// إضافة الخط بين النقطتين
					riskLinesSeries.Points.Add(new SeriesPoint(assessment.RiskLikelyhood, assessment.TotalImpact));
					riskLinesSeries.Points.Add(new SeriesPoint(mitigation.RivisedLikelihood, mitigation.RivisedRisdualRiskimpact));
				}

				// تخصيص سلسلة النقاط (Scatter)
				ScatterLineSeriesView scatterView = riskPointsSeries.View as ScatterLineSeriesView;
				if (scatterView != null)
				{
					scatterView.PointMarkerOptions.BorderVisible = true;
					scatterView.PointMarkerOptions.Kind = MarkerKind.Circle;  // تغيير شكل النقطة
					scatterView.PointMarkerOptions.Size = 6;                // تحديد حجم النقطة
					scatterView.PointMarkerOptions.FillStyle.FillMode = FillMode.Solid; // تعبئة النقاط
					scatterView.Color = Color.Blue; // لون النقاط
				}

				// تخصيص سلسلة الخطوط
				LineSeriesView lineView = riskLinesSeries.View as LineSeriesView;
				if (lineView != null)
				{
					lineView.LineMarkerOptions.Visible = false; // إخفاء العلامات على الخط
					lineView.LineStyle.DashStyle = DashStyle.Solid;   // نمط الخط
					lineView.Color = Color.Red; // لون الخط
				}

				// إضافة السلاسل إلى المخطط
				chart.Series.Add(riskPointsSeries);
				chart.Series.Add(riskLinesSeries);

				// تخصيص المحاور (اختياري)
				XYDiagram diagram = chart.Diagram as XYDiagram;
				if (diagram != null)
				{
					diagram.AxisX.Title.Text = "Likelihood";
					diagram.AxisX.Title.Visible = true;
					diagram.AxisY.Title.Text = "Impact";
					diagram.AxisY.Title.Visible = true;

					// تخصيص نطاق المحورين (اختياري)
					diagram.AxisX.VisualRange.SetMinMaxValues(0, 5); // نطاق المحور X من 0 إلى 5
					diagram.AxisY.VisualRange.SetMinMaxValues(0, 5); // نطاق المحور Y من 0 إلى 5

					// تخصيص Ticks (العلامات) على المحور X
					diagram.AxisX.NumericScaleOptions.AutoGrid = false; // تعطيل التقسيم التلقائي
					diagram.AxisX.NumericScaleOptions.GridSpacing = 1; // التباعد بين العلامات
					diagram.AxisX.NumericScaleOptions.GridAlignment = NumericGridAlignment.Custom;
					diagram.AxisX.NumericScaleOptions.CustomGridAlignment = 1; // محاذاة العلامات على الأعداد الصحيحة

					// تخصيص Ticks (العلامات) على المحور Y
					diagram.AxisY.NumericScaleOptions.AutoGrid = false; // تعطيل التقسيم التلقائي
					diagram.AxisY.NumericScaleOptions.GridSpacing = 1; // التباعد بين العلامات
					diagram.AxisY.NumericScaleOptions.GridAlignment = NumericGridAlignment.Custom;
					diagram.AxisY.NumericScaleOptions.CustomGridAlignment = 1; // محاذاة العلامات على الأعداد الصحيحة
				}

				// رسم المناطق الملونة
				DrawColorZones(chart);
			}
		}

		private void DrawColorZones(XRChart chart)
		{
			XYDiagram diagram = chart.Diagram as XYDiagram;
			if (diagram == null) return;

			// الحصول على المحاور
			AxisX xAxis = diagram.AxisX;
			AxisY yAxis = diagram.AxisY;

			// رسم المناطق الملونة
			for (int colIndex = 0; colIndex <= 5; colIndex++)
			{
				for (int rowIndex = 0; rowIndex <= 5; rowIndex++)
				{
					int value = rowIndex * colIndex;

					// تحديد اللون بناءً على قيمة BcmRiskRating
					string color = GetColorForValue(value, _riskData.riskRating);

					if (!string.IsNullOrEmpty(color))
					{
						// حساب إحداثيات المنطقة
						float left = Convert.ToSingle(xAxis.VisualRange.MinValue) + colIndex;
						float right = left + 1;
						float top = Convert.ToSingle(yAxis.VisualRange.MinValue) + rowIndex;
						float bottom = top + 1;

						// رسم المنطقة الملونة
						XRShape rectangle = new XRShape
						{
							LocationF = new PointF(left, top),
							SizeF = new SizeF(1, 1), // حجم المنطقة
							BackColor = ColorTranslator.FromHtml(color),
							BorderColor = Color.Transparent,
							BorderWidth = 0
						};

						// إضافة المنطقة إلى DetailBand
						this.Detail9.Controls.Add(rectangle);
					}
				}
			}
		}

		private string GetColorForValue(int value, List<BcmRiskRatingDto> riskRatings)
		{
			foreach (var rating in riskRatings)
			{
				if (value >= rating.MinimumValue && value <= rating.MakimumValue)
				{
					return rating.Color;
				}
			}
			return null; // إذا لم يتم العثور على لون
		}
	}
}