using System.Windows;

namespace BIM2Print
{
    public partial class PopupWindow : Window
    {
        public bool DoNotShowAgain { get; private set; }

        public PopupWindow()
        {
            InitializeComponent();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            DoNotShowAgain = DoNotShowCheckBox.IsChecked == true;
            this.DialogResult = true;
            this.Close();
        }
    }
}
