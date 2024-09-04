using System.Windows;

namespace BIM2Print
{
    public partial class DimensionInputDialog : Window
    {
        public double WidthValue { get; private set; }
        public double DepthValue { get; private set; }
        public double DiameterValue { get; private set; }
        public bool IsCircular { get; private set; }

        public DimensionInputDialog()
        {
            InitializeComponent();
            // Ensure default selection
            ColumnTypeComboBox.SelectedIndex = 0;
        }

        private void ColumnTypeComboBox_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ColumnTypeComboBox.SelectedIndex == 0) // Rectangular
            {
                RectangularPanel.Visibility = Visibility.Visible;
                CircularPanel.Visibility = Visibility.Collapsed;
                IsCircular = false;
            }
            else if (ColumnTypeComboBox.SelectedIndex == 1) // Circular
            {
                RectangularPanel.Visibility = Visibility.Collapsed;
                CircularPanel.Visibility = Visibility.Visible;
                IsCircular = true;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsCircular)
            {
                if (double.TryParse(DiameterTextBox.Text, out double diameter))
                {
                    DiameterValue = diameter;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Invalid diameter value entered.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                if (double.TryParse(WidthTextBox.Text, out double width) &&
                    double.TryParse(DepthTextBox.Text, out double depth))
                {
                    WidthValue = width;
                    DepthValue = depth;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Invalid dimension values entered.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
