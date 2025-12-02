using System;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp2
{
    public partial class ReportForm : Form
    {
        private readonly BoletoExpressDataService _dataService = new BoletoExpressDataService();
        private readonly BindingSource _reportBindingSource = new BindingSource();

        public ReportForm()
        {
            InitializeComponent();
            dataGridViewReport.AutoGenerateColumns = true;
            dataGridViewReport.DataSource = _reportBindingSource;
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            dtpStartDate.Value = DateTime.Today.AddDays(-7);
            dtpEndDate.Value = DateTime.Today;
            LoadReport();
        }

        private void btnGenerateReport_Click(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
            try
            {
                var (start, end) = NormalizeRange();
                var table = _dataService.GetSalesReport(start, end);
                _reportBindingSource.DataSource = table;
            }
            catch (Exception ex)
            {
                ShowError("No se pudo generar el reporte.", ex);
            }
        }

        private (DateTime Start, DateTime End) NormalizeRange()
        {
            var start = dtpStartDate.Value.Date;
            var end = dtpEndDate.Value.Date;
            if (end < start)
            {
                var temp = start;
                start = end;
                end = temp;
            }

            return (start, end);
        }

        private static void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}{Environment.NewLine}{ex.Message}", "BoletoExpress", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
