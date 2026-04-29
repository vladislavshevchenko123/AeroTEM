using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace AeroTEM.Windows
{
    /// <summary>
    /// Логика взаимодействия для UserEditWindow.xaml
    /// </summary>
    public partial class UserEditWindow : Window
    {
        public void AddAreaAccess_Click(object sender, RoutedEventArgs e)
        {

        }
        public void RemoveAreaAccess_Click(object sender, RoutedEventArgs e)
        {

        }
        public void AddProjectAccess_Click(object sender, RoutedEventArgs e)
        {

        }
        public void RemoveProjectAccess_Click(object sender, RoutedEventArgs e)
        {

        }
        public void ChangePassword_Click(object sender, RoutedEventArgs e)
        {

        }
        public void Save_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        public void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        public UserEditWindow()
        {
            InitializeComponent();
        }
    }
}
