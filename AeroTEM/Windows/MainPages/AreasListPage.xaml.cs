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
using AeroTEM.Services;

namespace AeroTEM.Windows.MainPages
{
    /// <summary>
    /// Логика взаимодействия для AreasListPage.xaml
    /// </summary>
    public partial class AreasListPage : Page
    {
        private void Create_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику создания нового элемента
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            Services.NavigationService.NavigateTo<AreaCardPage>();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику удаления выбранного элемента
        }
        public AreasListPage()
        {
            InitializeComponent();
        }
    }
}
