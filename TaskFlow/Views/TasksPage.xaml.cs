using TaskFlow.ViewModels;

namespace TaskFlow.Views
{
    public partial class TasksPage : ContentPage
    {
        private readonly TasksViewModel _viewModel;

        public TasksPage(TasksViewModel viewModel)
        {
            InitializeComponent();

            BindingContext = viewModel;
            _viewModel = viewModel;

            System.Diagnostics.Debug.WriteLine("TasksPage Constructor");
        }

        protected override async void OnAppearing()

        {
            base.OnAppearing();
            System.Diagnostics.Debug.WriteLine("TasksPage OnAppearing - Cargando tareas...");
            await _viewModel.InitializeAsync();
        }
    }
}