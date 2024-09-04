using System.Windows;

namespace BIM2Print
{
    public partial class FoundationSlabDimensionInputDialog : Window
    {
        public double ThicknessValue { get; private set; }

        public FoundationSlabDimensionInputDialog()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(ThicknessTextBox.Text, out double value))
            {
                ThicknessValue = value;
                DialogResult = true;
                Close();
            }
            else
            {
                MessageBox.Show("Invalid thickness value entered.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
