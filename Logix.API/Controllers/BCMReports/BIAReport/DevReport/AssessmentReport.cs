using DevExpress.XtraReports.UI;
using Logix.API.Controllers.BCMReports.RiskGenaritReport.ViewModel;
using Logix.Application.DTOs.BCM.BIA;
using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;

namespace Logix.API.Controllers.BCMReports.BIAReport.DevReport
{
	public partial class AssessmentReport : DevExpress.XtraReports.UI.XtraReport
	{
        private List<DisruptionImpact> _list;
        private List<BcmBiaImpactPeriodDto> _Impactperiods ;
        public AssessmentReport(List<DisruptionImpact> list, List<BcmBiaImpactPeriodDto> Impactperiods)
		{
            InitializeComponent();
            this._list = list;
            this._Impactperiods = Impactperiods;
            if (Impactperiods != null && Impactperiods.Any() && list !=null && list.Any() )
            {
                this.AddDynamicTable(this._list, this._Impactperiods);
            }            
		}
        private void AddDynamicTable(List<DisruptionImpact> list, List<BcmBiaImpactPeriodDto> Impactperiods)
        {
        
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

            foreach (var key in Impactperiods)
            {
                XRTableCell cell = new XRTableCell { Text = key.Name, WidthF = 70 }; // عرض الأعمدة الأخرى
              
                cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;
                headerRow.Cells.Add(cell);
            }

            table.Rows.Add(headerRow);

            // إنشاء الصفوف مع التلوين
            int rowIndex = 0;
            foreach (var impact in list)
            {
                XRTableRow row = new XRTableRow();
                row.Font = new System.Drawing.Font("Arial", 9);

                XRTableCell impactCell = new XRTableCell { Text = impact.Name, WidthF = 80 }; // عرض العمود الأول
                impactCell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleLeft;
                row.Cells.Add(impactCell);
                if (impact?.BcmBiaImpact == null) continue;
                int colIndex = 0;
                foreach (var kvp in impact.BcmBiaImpact)
                {
                    if (kvp.BcmBiaPeriodImpactId == null)
                    {
                        var color = "wheat";
                        var label = "Not Selected";

                        XRTableCell cell = new XRTableCell { Text = $"{label}", WidthF = 70 }; // عرض الأعمدة الأخرى
                        cell.BorderColor = System.Drawing.Color.White;
                        cell.Borders = DevExpress.XtraPrinting.BorderSide.All;
                        cell.BorderWidth = 1;
                        cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

                        if (!string.IsNullOrEmpty(color))
                        {
                            cell.BackColor = System.Drawing.ColorTranslator.FromHtml(color);

                        }

                        row.Cells.Add(cell);
                        colIndex++;

                    }
                    else
                    {
                        var color = kvp?.BcmBiaPeriodImpact?.Color ?? string.Empty;
                        var label = kvp?.BcmBiaPeriodImpact?.Name ?? string.Empty;
                        XRTableCell cell = new XRTableCell { Text = $"{kvp.BcmBiaPeriodImpact.Name}", WidthF = 70 }; // عرض الأعمدة الأخرى
                        cell.BorderColor = System.Drawing.Color.White;
                        cell.Borders = DevExpress.XtraPrinting.BorderSide.All;
                        cell.BorderWidth = 1;
                        cell.TextAlignment = DevExpress.XtraPrinting.TextAlignment.MiddleCenter;

                        if (!string.IsNullOrEmpty(color))
                        {
                            cell.BackColor = System.Drawing.ColorTranslator.FromHtml(color);

                        }

                        row.Cells.Add(cell);
                        colIndex++;

                    }
                    
                }

                table.Rows.Add(row);
                rowIndex++;
            }

            table.EndInit();
            this.Detail11.Controls.Add(table); // إضافة الجدول إلى DetailBand
        }

        private void xrLabel4_BeforePrint(object sender, CancelEventArgs e)
        {

        }
    }
}
