using System.Windows;

namespace ReBIM121
{
    public partial class DimensionInputDialog : Window
    {
        public double WidthValue    { get; private set; }
        public double DepthValue    { get; private set; }
        public double DiameterValue { get; private set; }
        public bool   IsCircular    { get; private set; }

        public DimensionInputDialog()
        {
            InitializeComponent();
            ColumnTypeComboBox.SelectedIndex = 0;
        }

        private void ColumnTypeComboBox_SelectionChanged(object sender,
            System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (ColumnTypeComboBox.SelectedIndex == 0)
            {
                RectangularPanel.Visibility = Visibility.Visible;
                CircularPanel.Visibility    = Visibility.Collapsed;
                IsCircular = false;
            }
            else
            {
                RectangularPanel.Visibility = Visibility.Collapsed;
                CircularPanel.Visibility    = Visibility.Visible;
                IsCircular = true;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (IsCircular)
            {
                if (double.TryParse(DiameterTextBox.Text, out double d))
                {
                    DiameterValue = d;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Please enter a valid diameter value.",
                                    "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
            else
            {
                if (double.TryParse(WidthTextBox.Text,  out double w) &&
                    double.TryParse(DepthTextBox.Text,  out double d))
                {
                    WidthValue = w;
                    DepthValue = d;
                    DialogResult = true;
                    Close();
                }
                else
                {
                    MessageBox.Show("Please enter valid width and depth values.",
                                    "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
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
