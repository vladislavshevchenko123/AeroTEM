using AeroTEM.Models.Interfaces;
using AeroTEM.Models.Repositories;
using AeroTEM.Models.Tables;
using AeroTEM.Services;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace AeroTEM.Windows.MainPages;

public partial class ProjectCardPage : Page, INotifyPropertyChanged
{
    private readonly IProjectRepository _projectRepository;
    private readonly IUserRepository _userRepository;
    private int? _projectId;

    // Это свойство будет биндиться из XAML
    private Project? _currentProject = null;
    public Project? CurrentProject
    {
        get => _currentProject;
        set
        {
            _currentProject = value;
            OnPropertyChanged(); // Можно без имени, само подхватится
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "")
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    public ProjectCardPage()
    {
        InitializeComponent();
        _projectRepository = new ProjectRepository();
        _userRepository = new UserRepository();

        // Устанавливаем DataContext один раз в конструкторе
        DataContext = this;

        Debug.WriteLine("Конструктор без параметра");
    }

    public ProjectCardPage(object? parameter) : this()
    {
        Debug.WriteLine("Конструктор с параметром");
        Debug.WriteLine(parameter?.ToString() ?? "parameter is null");

        if (parameter is int projectId)
        {
            _projectId = projectId;
            LoadProject();
        }
        else
        {
            Debug.WriteLine("Параметр не является int");
        }
    }

    private async void LoadProject()
    {
        try
        {
            if (_projectId == null)
            {
                Debug.WriteLine("_projectId = null");
                return;
            }

            Debug.WriteLine($"Загружаем проект с ID: {_projectId}");

            var project = await _projectRepository.GetProjectByIdAsync(_projectId.Value);
            CurrentProject = project;

            Debug.WriteLine($"Проект загружен: {CurrentProject?.ProjectName ?? "null"}");

            await LoadLeaders();

            if (CurrentProject != null)
            {
                cmbLeader.SelectedValue = CurrentProject.ProjectLeaderId;
            }
        }
        catch (Exception ex)
        {
            Debug.WriteLine($"Ошибка: {ex.Message}");
            MessageBox.Show($"Ошибка: {ex.Message}");
        }
    }

    private async Task LoadLeaders()
    {
        try
        {
            var leaders = await _userRepository.GetProjectLeadersAsync();
            cmbLeader.ItemsSource = leaders;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки руководителей: {ex.Message}");
        }
    }

    private async void Save_Click(object sender, RoutedEventArgs e)
    {
        if (CurrentProject == null) return;

        try
        {
            await _projectRepository.UpdateAsync(CurrentProject);
            MessageBox.Show("Сохранено успешно!", "Успех");
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка сохранения: {ex.Message}");
        }
    }

    private void BackToList_Click(object sender, RoutedEventArgs e)
    {
        Services.NavigationService.NavigateTo<ProjectsListPage>();
    }

    private void AddMember_Click(object sender, RoutedEventArgs e) { }
    private void RemoveMember_Click(object sender, RoutedEventArgs e) { }
    private void AddArea_Click(object sender, RoutedEventArgs e) { }
    private void OpenArea_Click(object sender, RoutedEventArgs e) { }
    private void GoToLines_Click(object sender, RoutedEventArgs e) { }
    private void RefreshLines_Click(object sender, RoutedEventArgs e) => LoadProject();

    public List<string> WorkTypes { get; } = new List<string>
    {
        "Exploration",
        "Appraisal",
        "Detailed",
        "Regional"
    };

    public List<string> Statuses { get; } = new List<string>
    {
        "Planned",
        "In progress",
        "Completed"
    };
}