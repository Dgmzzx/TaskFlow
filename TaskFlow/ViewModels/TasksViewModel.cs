using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.ViewModels
{
    public partial class TasksViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;
        private int _currentUserId;

        [ObservableProperty]
        private ObservableCollection<TaskItem> allTasks;

        [ObservableProperty]
        private ObservableCollection<TaskItem> displayedTasks;

        [ObservableProperty]
        private string searchText = string.Empty;

        [ObservableProperty]
        private string selectedFilter = "Todas";

        [ObservableProperty]
        private bool isLoading;

        [ObservableProperty]
        private int completedCount;

        [ObservableProperty]
        private int pendingCount;

        [ObservableProperty]
        private int totalCount;

        public TasksViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            AllTasks = new ObservableCollection<TaskItem>();
            DisplayedTasks = new ObservableCollection<TaskItem>();
        }

        public async Task InitializeAsync()
        {
            _currentUserId = Preferences.Default.Get("current_user_id", 0);
            System.Diagnostics.Debug.WriteLine($"🔑 Usuario ID: {_currentUserId}");
            await LoadTasksAsync();
        }

        [RelayCommand]
        private async Task LoadTasksAsync()
        {
            try
            {
                IsLoading = true;
                System.Diagnostics.Debug.WriteLine("📥 Iniciando carga de tareas...");

                var tasks = await _databaseService.GetTasksByUserAsync(_currentUserId);

                System.Diagnostics.Debug.WriteLine($"📊 Tareas obtenidas de BD: {tasks.Count}");

                AllTasks.Clear();
                foreach (var task in tasks)
                {
                    System.Diagnostics.Debug.WriteLine($"  ✅ {task.Title} - Completada: {task.IsCompleted}");
                    AllTasks.Add(task);
                }

                UpdateStatistics();
                ApplyFilters();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error: {ex.Message}");
                await Shell.Current.DisplayAlert("Error", $"No se pudieron cargar las tareas: {ex.Message}", "OK");
            }
            finally
            {
                IsLoading = false;
            }
        }

        [RelayCommand]
        private async Task AddTaskAsync()
        {
            try
            {
                var title = await Shell.Current.DisplayPromptAsync(
                    "Nueva Tarea",
                    "¿Qué necesitas hacer?",
                    accept: "Crear",
                    cancel: "Cancelar",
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
                    System.Diagnostics.Debug.WriteLine($"✨ Tarea creada: {newTask.Title}");

                    await LoadTasksAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al crear tarea: {ex.Message}");
                await Shell.Current.DisplayAlert("Error", "No se pudo crear la tarea", "OK");
            }
        }

        [RelayCommand]
        private async Task ToggleTaskAsync(TaskItem task)
        {
            if (task == null) return;

            try
            {
                task.IsCompleted = !task.IsCompleted;
                task.CompletedAt = task.IsCompleted ? DateTime.Now : null;

                await _databaseService.SaveTaskAsync(task);
                System.Diagnostics.Debug.WriteLine($"🔄 Tarea actualizada: {task.Title} - Completada: {task.IsCompleted}");

                await LoadTasksAsync();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al actualizar tarea: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task EditTaskAsync(TaskItem task)
        {
            if (task == null) return;

            try
            {
                var newTitle = await Shell.Current.DisplayPromptAsync(
                    "Editar Tarea",
                    "Modifica el título:",
                    accept: "Guardar",
                    cancel: "Cancelar",
                    initialValue: task.Title,
                    maxLength: 200);

                if (!string.IsNullOrWhiteSpace(newTitle) && newTitle != task.Title)
                {
                    task.Title = newTitle.Trim();
                    await _databaseService.SaveTaskAsync(task);
                    System.Diagnostics.Debug.WriteLine($"✏️ Tarea editada: {task.Title}");

                    await LoadTasksAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al editar tarea: {ex.Message}");
            }
        }

        [RelayCommand]
        private async Task DeleteTaskAsync(TaskItem task)
        {
            if (task == null) return;

            try
            {
                var confirm = await Shell.Current.DisplayAlert(
                    "Eliminar Tarea",
                    $"¿Seguro que deseas eliminar '{task.Title}'?",
                    "Eliminar",
                    "Cancelar");

                if (confirm)
                {
                    await _databaseService.DeleteTaskAsync(task);
                    System.Diagnostics.Debug.WriteLine($"🗑️ Tarea eliminada: {task.Title}");

                    await LoadTasksAsync();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"❌ Error al eliminar tarea: {ex.Message}");
            }
        }

        [RelayCommand]
        private void ChangeFilter(string filter)
        {
            SelectedFilter = filter;
            System.Diagnostics.Debug.WriteLine($"🔍 Filtro cambiado a: {filter}");
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            DisplayedTasks.Clear();

            var filteredList = SelectedFilter switch
            {
                "Pendientes" => AllTasks.Where(t => !t.IsCompleted),
                "Completadas" => AllTasks.Where(t => t.IsCompleted),
                _ => AllTasks.AsEnumerable()
            };

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                filteredList = filteredList.Where(t =>
                    t.Title.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
            }

            var orderedList = filteredList.OrderByDescending(t => t.CreatedAt);

            System.Diagnostics.Debug.WriteLine($"🔎 Aplicando filtro '{SelectedFilter}':");
            foreach (var task in orderedList)
            {
                System.Diagnostics.Debug.WriteLine($"  ➜ {task.Title}");
                DisplayedTasks.Add(task);
            }

            System.Diagnostics.Debug.WriteLine($"📝 Total mostradas: {DisplayedTasks.Count}");
        }

        private void UpdateStatistics()
        {
            TotalCount = AllTasks.Count;
            CompletedCount = AllTasks.Count(t => t.IsCompleted);
            PendingCount = AllTasks.Count(t => !t.IsCompleted);

            System.Diagnostics.Debug.WriteLine($"📊 Estadísticas - Total: {TotalCount}, Completadas: {CompletedCount}, Pendientes: {PendingCount}");
        }

        [RelayCommand]
        private async Task GoBackAsync()
        {
            await Shell.Current.GoToAsync("//HomePage");
        }

        partial void OnSearchTextChanged(string value)
        {
            System.Diagnostics.Debug.WriteLine($"🔤 Búsqueda: {value}");
            ApplyFilters();
        }
    }
}