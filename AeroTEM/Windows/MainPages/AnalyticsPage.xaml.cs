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
    /// Логика взаимодействия для AnalyticsPage.xaml
    /// </summary>
    public partial class AnalyticsPage : Page
    {
        // Кнопка "Экспорт отчёта (PDF)" на вкладке "Отчёты по проекту"
        private void ExportReport_Click(object sender, RoutedEventArgs e)
        {
            // TODO: Добавить логику экспорта отчёта в PDF
        }

        // События выбора проекта для сравнения (опционально)
        private void CmbProjectA_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // TODO: Добавить логику обновления данных для Проекта А при выборе
        }

        private void CmbProjectB_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // TODO: Добавить логику обновления данных для Проекта Б при выборе
        }
        public AnalyticsPage()
        {
            InitializeComponent();
        }
    }
}
