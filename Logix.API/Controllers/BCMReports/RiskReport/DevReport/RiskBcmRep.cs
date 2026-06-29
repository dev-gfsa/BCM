using DevExpress.XtraCharts;
using DevExpress.XtraReports.UI;
using Logix.API.Controllers.BCMReports.RiskReport.ViewModel;
using Logix.Application.DTOs.BCM.Risk;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Logix.API.Controllers.BCMReports.RiskReport.DevReport
{
	public partial class RiskBcmRep : DevExpress.XtraReports.UI.XtraReport
	{
		private RiskVM _riskData;

		public RiskBcmRep(RiskVM riskData)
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
			if (chart == null)
			{
				System.Diagnostics.Debug.WriteLine("لم يتم العثور على XRChart في التقرير.");
				return;
			}

			if (_riskData == null || _riskData.RiskAssessment == null || _riskData.RiskMitigation == null)
			{
				System.Diagnostics.Debug.WriteLine("البيانات غير متوفرة أو فارغة.");
				return;
			}

			// مسح السلاسل الموجودة إن وجدت
			chart.Series.Clear();

			// إنشاء سلسلة لعرض Risk Initial
			Series riskInitialSeries = new Series("Risk Initial", ViewType.Bar);
			// إنشاء سلسلة لعرض Risk After
			Series riskAfterSeries = new Series("Risk After", ViewType.Bar);

			// التأكد من أن عدد عناصر RiskAssessment وRiskMitigation متطابق
			int count = Math.Min(_riskData.RiskAssessment.Count, _riskData.RiskMitigation.Count);
			for (int i = 0; i < count; i++)
			{
				var assessment = _riskData.RiskAssessment[i];
				var mitigation = _riskData.RiskMitigation[i];

				// حساب القيم لـ Risk Initial و Risk After
				var riskInitialValue = assessment.RiskLikelyhood * assessment.TotalImpact;
				var riskAfterValue = mitigation.RivisedLikelihood * mitigation.RivisedRisdualRiskimpact;

				// إضافة القيم إلى السلاسل
				riskInitialSeries.Points.Add(new SeriesPoint("Risk Initial", riskInitialValue));
				riskAfterSeries.Points.Add(new SeriesPoint("Risk After", riskAfterValue));
			}

			// تخصيص سلسلة Risk Initial
			BarSeriesView riskInitialView = riskInitialSeries.View as BarSeriesView;
			if (riskInitialView != null)
			{
				riskInitialView.Color = Color.Blue; // لون العمود الأول
			}

			// تخصيص سلسلة Risk After
			BarSeriesView riskAfterView = riskAfterSeries.View as BarSeriesView;
			if (riskAfterView != null)
			{
				riskAfterView.Color = Color.Red; // لون العمود الثاني
			}

			// إضافة السلاسل إلى المخطط
			chart.Series.Add(riskInitialSeries);
			chart.Series.Add(riskAfterSeries);

			// تخصيص المحاور
			XYDiagram diagram = chart.Diagram as XYDiagram;
			if (diagram != null)
			{
				// تخصيص المحور Y
				diagram.AxisY.VisualRange.SetMinMaxValues(1, 25); // نطاق المحور Y من 1 إلى 25
				diagram.AxisY.Title.Text = "Risk Score";
				diagram.AxisY.Title.Visible = true;

				// تخصيص المحور X
				diagram.AxisX.Title.Visible = false; // إخفاء عنوان المحور X
				diagram.AxisX.Label.Visible = false; // إخفاء تسميات المحور X

				// إضافة عناوين الأعمدة يدويًا
				diagram.AxisX.CustomLabels.Add(new CustomAxisLabel("Risk Initial", "Risk Initial"));
				diagram.AxisX.CustomLabels.Add(new CustomAxisLabel("Risk After", "Risk After"));
			}

			// إضافة المخطط إلى DetailReport9
			this.Detail11.Controls.Add(chart);
			chart.Visible = true; // تأكد من أن المخطط مرئي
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
						this.Detail10.Controls.Add(rectangle);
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
