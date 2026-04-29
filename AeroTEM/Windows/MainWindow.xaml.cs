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
using AeroTEM.Windows.MainPages;

namespace AeroTEM.Windows
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public void Exit_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
        public void Navigate_Dashboard(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnDashboard);
            NavigationService.NavigateTo<DashboardPage>();
        }
        public void Navigate_Projects(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnProjects);
            NavigationService.NavigateTo<ProjectsListPage>();
        }
        public void Navigate_Equipment(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnEquipment);
            NavigationService.NavigateTo<TransmittersPage>();
        }
        public void Navigate_Analytics(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnAnalytics);
            NavigationService.NavigateTo<AnalyticsPage>();
        }
        public void Navigate_Areas(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnAreas);
            NavigationService.NavigateTo<AreasListPage>();
        }
        public void Navigate_Survey(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnSurvey);
            NavigationService.NavigateTo<SurveyLinesPage>();
        }
        public void Navigate_Admin(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnAdmin);
            NavigationService.NavigateTo<AdminAccessPage>();
        }
        public void Navigate_Users(object sender, RoutedEventArgs e)
        {
            SetActiveButton(btnUsers);
            NavigationService.NavigateTo<UsersPage>();
        }

        void ResetAllNavButtons()
        {
            var defaultBg = new SolidColorBrush(Color.FromRgb(0xF0, 0xF0, 0xF0));
            var defaultBorder = new SolidColorBrush(Color.FromRgb(0xAB, 0xAD, 0xB3));

            btnDashboard.Background = defaultBg;
            btnDashboard.BorderBrush = defaultBorder;
            btnProjects.Background = defaultBg;
            btnProjects.BorderBrush = defaultBorder;
            btnAreas.Background = defaultBg;
            btnAreas.BorderBrush = defaultBorder;
            btnEquipment.Background = defaultBg;
            btnEquipment.BorderBrush = defaultBorder;
            btnSurvey.Background = defaultBg;
            btnSurvey.BorderBrush = defaultBorder;
            btnAnalytics.Background = defaultBg;
            btnAnalytics.BorderBrush = defaultBorder;
            btnAdmin.Background = defaultBg;
            btnAdmin.BorderBrush = defaultBorder;
            btnUsers.Background = defaultBg;
            btnUsers.BorderBrush = defaultBorder;
        }

        void SetActiveButton(Button btn)
        {
            ResetAllNavButtons();
            btn.Background = new SolidColorBrush(Color.FromRgb(0xCC, 0xE4, 0xF7));
            btn.BorderBrush = new SolidColorBrush(Color.FromRgb(0x7D, 0xA8, 0xCE));
        }

        public MainWindow()
        {
            InitializeComponent();
            NavigationService.Initialize(MainFrame);
            Navigate_Dashboard(null, null);
        }
    }
}