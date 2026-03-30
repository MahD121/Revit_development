using System.Windows;

namespace ReBIM121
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
                MessageBox.Show("Please enter a valid numeric thickness value.",
                                "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
