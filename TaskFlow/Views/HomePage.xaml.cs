using TaskFlow.ViewModels;

namespace TaskFlow.Views
{
    public partial class HomePage : ContentPage
    {
        private readonly HomeViewModel _viewModel;

        public HomePage(HomeViewModel viewModel)
        {
            InitializeComponent();
            BindingContext = viewModel;
            _viewModel = viewModel;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await _viewModel.InitializeAsync();
        }

        protected override async void OnDisappearing()
        {
            base.OnDisappearing();

            // Apagar linterna al salir de la página
            if (_viewModel.IsFlashlightOn)
            {
                await _viewModel.ToggleFlashlightCommand.ExecuteAsync(null);
            }
        }
    }
}