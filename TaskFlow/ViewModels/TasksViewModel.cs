using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.ViewModels
{
    public partial class TasksViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private int _currentUserId;

        [ObservableProperty]
        private ObservableCollection<TaskItem> tasks;

        [ObservableProperty]
        private ObservableCollection<TaskItem> filteredTasks;

        [ObservableProperty]
        private string searchText;

        [ObservableProperty]
        private string filterType = "Todas";

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private bool hasNoTasks;

        [ObservableProperty]
        private int completedCount;

        [ObservableProperty]
        private int pendingCount;

        public TasksViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;
            Tasks = new ObservableCollection<TaskItem>();
            FilteredTasks = new ObservableCollection<TaskItem>();
        }

      public async Task InitializeAsync()
{
    _currentUserId = Preferences.Default.Get("current_user_id", 0);
    System.Diagnostics.Debug.WriteLine($"🔑 Usuario actual ID: {_currentUserId}");
    await LoadTasksAsync();
}

        [RelayCommand]
        private async Task LoadTasksAsync()
        {
            try
            {
                IsLoading = true;

                var tasksList = await _databaseService.GetTasksByUserAsync(_currentUserId);

                // DEBUG: Ver cuántas tareas se cargaron
                System.Diagnostics.Debug.WriteLine($"Tareas cargadas: {tasksList.Count}");

                Tasks.Clear();
                foreach (var task in tasksList)
                {
                    System.Diagnostics.Debug.WriteLine($"Agregando: {task.Title}");
                    Tasks.Add(task);
                }

                ApplyFilter();
                UpdateStatistics();

                // DEBUG: Ver cuántas tareas filtradas hay
                System.Diagnostics.Debug.WriteLine($"Tareas filtradas: {FilteredTasks.Count}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                await Shell.Current.DisplayAlert("Error", $"Error al cargar tareas: {ex.Message}", "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task AddTaskAsync()
        {
            var title = await Shell.Current.DisplayPromptAsync(
                "Nueva Tarea",
                "¿Qué necesitas hacer?",
                placeholder: "Ej: Comprar despensa",
                maxLength: 200);

            if (!string.IsNullOrWhiteSpace(title))
            {
                var newTask = new TaskItem
                {
                    Title = title.Trim(),
                    IsCompleted = false,
                    UserId = _currentUserId,
                    CreatedAt = DateTime.Now
                };

                await _databaseService.SaveTaskAsync(newTask);
                await LoadTasksAsync();
            }
        }

        [RelayCommand]
        private async Task ToggleTaskAsync(TaskItem task)
        {
            if (task == null) return;

            await _databaseService.ToggleTaskCompletedAsync(task.Id);
            await LoadTasksAsync();
        }

        [RelayCommand]
        private async Task EditTaskAsync(TaskItem task)
        {
            if (task == null) return;

            var newTitle = await Shell.Current.DisplayPromptAsync(
                "Editar Tarea",
                "Nuevo título:",
                initialValue: task.Title,
                maxLength: 200);

            if (!string.IsNullOrWhiteSpace(newTitle) && newTitle != task.Title)
            {
                task.Title = newTitle.Trim();
                await _databaseService.SaveTaskAsync(task);
                await LoadTasksAsync();
            }
        }

        [RelayCommand]
        private async Task DeleteTaskAsync(TaskItem task)
        {
            if (task == null) return;

            var confirm = await Shell.Current.DisplayAlert(
                "Eliminar Tarea",
                $"¿Estás seguro de eliminar '{task.Title}'?",
                "Eliminar",
                "Cancelar");

            if (confirm)
            {
                await _databaseService.DeleteTaskAsync(task);
                await LoadTasksAsync();
            }
        }

        [RelayCommand]
        private void FilterTasks(string filter)
        {
            FilterType = filter;
            ApplyFilter();
        }

private void ApplyFilter()
{
    FilteredTasks.Clear();

    IEnumerable<TaskItem> filtered = FilterType switch
    {
        "Pendientes" => Tasks.Where(t => !t.IsCompleted),
        "Completadas" => Tasks.Where(t => t.IsCompleted),
        _ => Tasks
    };

    // Aplicar búsqueda si hay texto
    if (!string.IsNullOrWhiteSpace(SearchText))
    {
        filtered = filtered.Where(t => 
            t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
    }

    // DEBUG
    System.Diagnostics.Debug.WriteLine($"Filtro aplicado: {FilterType}, Resultados: {filtered.Count()}");

    foreach (var task in filtered)
    {
        FilteredTasks.Add(task);
    }

    HasNoTasks = !FilteredTasks.Any();
    
    // Forzar actualización de la UI
    OnPropertyChanged(nameof(FilteredTasks));
}

        private void UpdateStatistics()
        {
            CompletedCount = Tasks.Count(t => t.IsCompleted);
            PendingCount = Tasks.Count(t => !t.IsCompleted);
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("//HomePage");
        }

        partial void OnSearchTextChanged(string value)
        {
            ApplyFilter();
        }
    }
}