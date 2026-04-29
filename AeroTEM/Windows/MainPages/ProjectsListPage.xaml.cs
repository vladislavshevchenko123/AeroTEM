using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using AeroTEM.Models.Interfaces;
using AeroTEM.Models.Repositories;
using AeroTEM.Models.Tables;
using AeroTEM.Models.Commands;
using AeroTEM.Services;

namespace AeroTEM.Windows.MainPages
{
    public partial class ProjectsListPage : Page
    {
        public ObservableCollection<Project> Projects { get; set; }
        public ICommand LoadProjectsCommand { get; }

        private IProjectRepository _projectRepository;
        private Project? _selectedProject;

        public Project? SelectedProject
        {
            get => _selectedProject;
            set
            {
                _selectedProject = value;
                // Можно обновить доступность команд редактирования/удаления
            }
        }

        public ProjectsListPage()
        {
            InitializeComponent();

            // Инициализация коллекции
            Projects = new ObservableCollection<Project>();

            // Устанавливаем DataContext в СЕБЯ (это важно!)
            DataContext = this;

            // Инициализация репозитория
            _projectRepository = new ProjectRepository();

            // Инициализация команды
            LoadProjectsCommand = new RelayCommand(async _ => await LoadProjects());

            // Загружаем данные
            LoadProjects();
        }

        private async Task LoadProjects()
        {
            try
            {
                // Показываем индикатор загрузки (опционально)
                Mouse.OverrideCursor = Cursors.Wait;

                var projects = await _projectRepository.GetProjectsAsync();

                // Очищаем и заполняем коллекцию заново
                Projects.Clear();
                foreach (var project in projects)
                {
                    Projects.Add(project);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки проектов: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }
        }

        public void BtnCreate_Click(object sender, RoutedEventArgs e)
        {
            // Открыть окно создания проекта
            // Services.NavigationService.NavigateTo<ProjectCardPage>();
        }

        public void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProject == null)
            {
                MessageBox.Show("Выберите проект для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Services.NavigationService.NavigateTo<ProjectCardPage>(SelectedProject.ProjectId);
        }

        public async void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedProject == null)
            {
                MessageBox.Show("Выберите проект для удаления", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить проект \"{SelectedProject.ProjectName}\"?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    await _projectRepository.DeleteAsync(SelectedProject);
                    await LoadProjects();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка удаления: {ex.Message}", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        public void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadProjects();
        }
    }
}