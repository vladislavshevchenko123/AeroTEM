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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace AeroTEM.Windows.MainPages
{
    /// <summary>
    /// Логика взаимодействия для UsersPage.xaml
    /// </summary>
    public partial class UsersPage : Page
    {
        public void AddUser_Click(object sender, RoutedEventArgs e)
        {

        }
        public void EditUser_Click(object sender, RoutedEventArgs e)
        {
            UserEditWindow userEditWindow = new UserEditWindow();
            userEditWindow.ShowDialog();
        }
        public void BlockUser_Click(object sender, RoutedEventArgs e)
        {

        }
        public void ResetPassword_Click(object sender, RoutedEventArgs e)
        {

        }
        public UsersPage()
        {
            InitializeComponent();
        }
    }
}
