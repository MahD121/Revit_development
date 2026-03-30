using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace ReBIM121
{
    public partial class ExportOptionsControl : UserControl
    {
        public string ExportFormat { get; private set; } = "Binary";
        public string Resolution   { get; private set; } = "Medium";
        public string Units        { get; private set; } = "Millimeters";
        public int    PrintScale   { get; private set; } = 100;

        private List<PrinterProfile> _profiles;

        public ExportOptionsControl()
        {
            InitializeComponent();
            LoadPrinterProfiles();
            UnitsComboBox.SelectedIndex = 0;  // Millimeters default
        }

        // ── Printer profiles ─────────────────────────────────────────────────

        private void LoadPrinterProfiles()
        {
            _profiles = PrinterProfile.GetAllProfiles();
            foreach (var p in _profiles)
                PrinterComboBox.Items.Add(p.Name);

            PrinterComboBox.SelectedIndex = 0;  // placeholder
        }

        private void PrinterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            int idx = PrinterComboBox.SelectedIndex;
            if (idx <= 0 || idx >= _profiles.Count)
            {
                PrinterInfoBorder.Visibility   = Visibility.Collapsed;
                MinThicknessBorder.Visibility  = Visibility.Collapsed;
                return;
            }

            var profile = _profiles[idx];

            // Fill info card
            PrinterCategoryText.Text = profile.Category;
            PrinterInfoText.Text     = profile.InfoSummary;
            PrinterNotesText.Text    = profile.Notes;
            PrinterInfoBorder.Visibility = Visibility.Visible;

            // Auto-apply recommended settings
            ApplyResolution(profile.RecommendedResolution);
            ApplyFormat(profile.ExportFormat);
            ApplyUnits(profile.Units);

            // Update print scale textbox
            PrintScaleTextBox.Text = profile.RecommendedScaleDenominator.ToString();

            // Fill min thickness card
            MinThicknessText.Text     = profile.MinThicknessDisplay;
            MinThicknessBorder.Visibility = Visibility.Visible;
        }

        private void ApplyResolution(string res)
        {
            CoarseRadioButton.IsChecked = res == "Coarse";
            MediumRadioButton.IsChecked = res == "Medium";
            FineRadioButton.IsChecked   = res == "Fine";
            Resolution = res;
        }

        private void ApplyFormat(string fmt)
        {
            BinaryRadioButton.IsChecked = fmt == "Binary";
            AsciiRadioButton.IsChecked  = fmt == "ASCII";
            ExportFormat = fmt;
        }

        private void ApplyUnits(string units)
        {
            foreach (ComboBoxItem item in UnitsComboBox.Items)
            {
                if (item.Content.ToString() == units)
                {
                    UnitsComboBox.SelectedItem = item;
                    break;
                }
            }
            Units = units;
        }

        // ── Format radio buttons ─────────────────────────────────────────────

        private void BinaryRadioButton_Checked(object sender, RoutedEventArgs e) =>
            ExportFormat = "Binary";

        private void AsciiRadioButton_Checked(object sender, RoutedEventArgs e) =>
            ExportFormat = "ASCII";

        // ── Resolution radio buttons ─────────────────────────────────────────

        private void CoarseRadioButton_Checked(object sender, RoutedEventArgs e) =>
            Resolution = "Coarse";

        private void MediumRadioButton_Checked(object sender, RoutedEventArgs e) =>
            Resolution = "Medium";

        private void FineRadioButton_Checked(object sender, RoutedEventArgs e) =>
            Resolution = "Fine";

        // ── Units combo ──────────────────────────────────────────────────────

        private void UnitsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (UnitsComboBox.SelectedItem is ComboBoxItem item)
                Units = item.Content.ToString();
        }

        // ── OK / Cancel ──────────────────────────────────────────────────────

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            // Parse and validate print scale
            if (!int.TryParse(PrintScaleTextBox.Text, out int scale) || scale <= 0)
            {
                MessageBox.Show("Please enter a valid print scale denominator (e.g. 100 for 1:100).",
                                "Invalid Scale", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            PrintScale = scale;
            Window.GetWindow(this).DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).DialogResult = false;
        }
    }
}
