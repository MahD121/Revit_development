using System.Windows;
using System.Windows.Controls;

namespace BIM2Print
{
    public partial class ExportOptionsControl : UserControl
    {
        public string ExportFormat { get; private set; }
        public string Resolution { get; private set; }
        public string Units { get; private set; }

        public ExportOptionsControl()
        {
            InitializeComponent();
        }

        private void BinaryRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            ExportFormat = "Binary";
        }

        private void AsciiRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            ExportFormat = "ASCII";
        }

        private void CoarseRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            Resolution = "Coarse";
        }

        private void MediumRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            Resolution = "Medium";
        }

        private void FineRadioButton_Checked(object sender, RoutedEventArgs e)
        {
            Resolution = "Fine";
        }

        private void UnitsComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            Units = ((ComboBoxItem)((ComboBox)sender).SelectedItem).Content.ToString();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).DialogResult = true;
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            Window.GetWindow(this).DialogResult = false;
        }
    }
}
