using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ReBIM121
{
    public partial class AllElementsDimensionInputDialog : Window
    {
        public double? WallThicknessValue            { get; private set; }
        public double? ColumnWidthValue              { get; private set; }
        public double? ColumnDepthValue              { get; private set; }
        public double? ColumnDiameterValue           { get; private set; }
        public double? FoundationSlabThicknessValue  { get; private set; }
        public double? RoofThicknessValue            { get; private set; }
        public double? FloorThicknessValue           { get; private set; }

        private List<PrinterProfile> _profiles;

        public AllElementsDimensionInputDialog(
            List<double?> wallThicknessValues,
            List<double?> columnWidthValues,
            List<double?> columnDepthValues,
            List<double?> columnDiameterValues,
            List<double?> foundationSlabThicknessValues,
            List<double?> roofThicknessValues,
            List<double?> floorThicknessValues)
        {
            InitializeComponent();
            LoadPrinterPresets();

            // Pre-fill with current model values
            if (wallThicknessValues.Count > 0)
                WallThicknessTextBox.Text = string.Join(", ", wallThicknessValues);
            if (columnWidthValues.Count > 0)
                ColumnWidthTextBox.Text = string.Join(", ", columnWidthValues);
            if (columnDepthValues.Count > 0)
                ColumnDepthTextBox.Text = string.Join(", ", columnDepthValues);
            if (columnDiameterValues.Count > 0)
                ColumnDiameterTextBox.Text = string.Join(", ", columnDiameterValues);
            if (foundationSlabThicknessValues.Count > 0)
                FoundationSlabThicknessTextBox.Text = string.Join(", ", foundationSlabThicknessValues);
            if (roofThicknessValues.Count > 0)
                RoofThicknessTextBox.Text = string.Join(", ", roofThicknessValues);
            if (floorThicknessValues.Count > 0)
                FloorThicknessTextBox.Text = string.Join(", ", floorThicknessValues);
        }

        // ── Printer presets ──────────────────────────────────────────────────

        private void LoadPrinterPresets()
        {
            _profiles = PrinterProfile.GetAllProfiles();
            foreach (var p in _profiles)
                PresetComboBox.Items.Add(p.Name);

            PresetComboBox.SelectedIndex = 0;   // placeholder
        }

        private void PresetComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = PresetComboBox.SelectedIndex;
            if (idx <= 0 || idx >= _profiles.Count) return;

            var p = _profiles[idx];

            // Auto-fill dimension fields with printer's recommended minimums
            WallThicknessTextBox.Text           = p.MinWallThicknessCm.ToString("0.####");
            ColumnWidthTextBox.Text             = p.MinColumnDiameterCm.ToString("0.####");
            ColumnDepthTextBox.Text             = p.MinColumnDiameterCm.ToString("0.####");
            ColumnDiameterTextBox.Text          = p.MinColumnDiameterCm.ToString("0.####");
            FoundationSlabThicknessTextBox.Text = p.MinFoundationSlabThicknessCm.ToString("0.####");
            RoofThicknessTextBox.Text           = p.MinRoofThicknessCm.ToString("0.####");
            FloorThicknessTextBox.Text          = p.MinFloorThicknessCm.ToString("0.####");
        }

        // ── OK / Cancel ──────────────────────────────────────────────────────

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            WallThicknessValue           = GetDoubleFromTextBox(WallThicknessTextBox);
            ColumnWidthValue             = GetDoubleFromTextBox(ColumnWidthTextBox);
            ColumnDepthValue             = GetDoubleFromTextBox(ColumnDepthTextBox);
            ColumnDiameterValue          = GetDoubleFromTextBox(ColumnDiameterTextBox);
            FoundationSlabThicknessValue = GetDoubleFromTextBox(FoundationSlabThicknessTextBox);
            RoofThicknessValue           = GetDoubleFromTextBox(RoofThicknessTextBox);
            FloorThicknessValue          = GetDoubleFromTextBox(FloorThicknessTextBox);

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private static double? GetDoubleFromTextBox(TextBox tb)
        {
            if (double.TryParse(tb.Text, out double v)) return v;
            return null;
        }
    }
}
