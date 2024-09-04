using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace BIM2Print
{
    public partial class AllElementsDimensionInputDialog : Window
    {
        public double? WallThicknessValue { get; private set; }
        public double? ColumnWidthValue { get; private set; }
        public double? ColumnDepthValue { get; private set; }
        public double? ColumnDiameterValue { get; private set; }
        public double? FoundationSlabThicknessValue { get; private set; }
        public double? RoofThicknessValue { get; private set; }
        public double? FloorThicknessValue { get; private set; }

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

            if (wallThicknessValues.Count > 0) WallThicknessTextBox.Text = string.Join(", ", wallThicknessValues);
            if (columnWidthValues.Count > 0) ColumnWidthTextBox.Text = string.Join(", ", columnWidthValues);
            if (columnDepthValues.Count > 0) ColumnDepthTextBox.Text = string.Join(", ", columnDepthValues);
            if (columnDiameterValues.Count > 0) ColumnDiameterTextBox.Text = string.Join(", ", columnDiameterValues);
            if (foundationSlabThicknessValues.Count > 0) FoundationSlabThicknessTextBox.Text = string.Join(", ", foundationSlabThicknessValues);
            if (roofThicknessValues.Count > 0) RoofThicknessTextBox.Text = string.Join(", ", roofThicknessValues);
            if (floorThicknessValues.Count > 0) FloorThicknessTextBox.Text = string.Join(", ", floorThicknessValues);
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            WallThicknessValue = GetDoubleFromTextBox(WallThicknessTextBox);
            ColumnWidthValue = GetDoubleFromTextBox(ColumnWidthTextBox);
            ColumnDepthValue = GetDoubleFromTextBox(ColumnDepthTextBox);
            ColumnDiameterValue = GetDoubleFromTextBox(ColumnDiameterTextBox);
            FoundationSlabThicknessValue = GetDoubleFromTextBox(FoundationSlabThicknessTextBox);
            RoofThicknessValue = GetDoubleFromTextBox(RoofThicknessTextBox);
            FloorThicknessValue = GetDoubleFromTextBox(FloorThicknessTextBox);

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private double? GetDoubleFromTextBox(TextBox textBox)
        {
            if (double.TryParse(textBox.Text, out double value))
            {
                return value;
            }
            return null;
        }
    }
}
