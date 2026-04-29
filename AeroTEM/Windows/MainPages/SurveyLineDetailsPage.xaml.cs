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
    /// Логика взаимодействия для SurveyLineDetailsPage.xaml
    /// </summary>
    public partial class SurveyLineDetailsPage : Page
    {
        // Двойной щелчок по точке замера
        private void DgPoints_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            // TODO: Добавить логику открытия карточки точки замера
        }

        // Кнопка добавления точки замера
        private void AddPoint_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику добавления новой точки измерения
        }

        // Кнопка сохранения
        private void Save_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику сохранения деталей линии
        }

        // Кнопка закрытия
        private void Close_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику закрытия страницы или возврата назад
        }
        public SurveyLineDetailsPage()
        {
            InitializeComponent();
        }
    }
}
