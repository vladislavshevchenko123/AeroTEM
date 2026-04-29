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
    /// Логика взаимодействия для SurveyLinesPage.xaml
    /// </summary>
    public partial class SurveyLinesPage : Page
    {
        public void Filter_Click(object sender, RoutedEventArgs e)
        {

        }
        public void OpenLine_Click(object sender, RoutedEventArgs e)
        {
            Services.NavigationService.NavigateTo<SurveyLineDetailsPage>();
        }

        public SurveyLinesPage()
        {
            InitializeComponent();
        }
    }
}
