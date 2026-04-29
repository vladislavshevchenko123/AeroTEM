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
    /// Логика взаимодействия для AdminAccessPage.xaml
    /// </summary>
    public partial class AdminAccessPage : Page
    {
        // Кнопка "Назначить выбранные"
        private void AssignSelected_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику назначения доступа к выбранным элементам в дереве
        }

        // Кнопка "Снять доступ"
        private void RevokeAccess_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику снятия доступа с выбранных элементов
        }

        // Событие выбора пользователя (опционально)
        private void CmbUser_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // TODO: Добавить логику загрузки прав доступа для выбранного пользователя
        }
        public AdminAccessPage()
        {
            InitializeComponent();
        }
    }
}
