using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WPFPopup
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public Window1()
        {
            InitializeComponent();
        }

        private void DisplayPopup(object sender, RoutedEventArgs e)
        {
            //Popup1.IsOpen = true;
            var newForm = new NavWindow(); //create your new form.
            newForm.Show();
            this.Close();
        }
        private void ClosePopup(object sender, RoutedEventArgs e)
        {
            //Popup1.IsOpen = false;
        }
    }
}
