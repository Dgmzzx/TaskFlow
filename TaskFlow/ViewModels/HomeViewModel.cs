using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskFlow.Services;

namespace TaskFlow.ViewModels
{
    public partial class HomeViewModel : ObservableObject
    {
        private readonly QuoteService _quoteService;
        private readonly FlashlightService _flashlightService;

        [ObservableProperty]
        private string userName;

        [ObservableProperty]
        private string quoteText;

        [ObservableProperty]
        private string quoteAuthor;

        [ObservableProperty]
        private bool isFlashlightOn;

        [ObservableProperty]
        private bool isLoadingQuote;

        public HomeViewModel(QuoteService quoteService, FlashlightService flashlightService)
        {
            _quoteService = quoteService;
            _flashlightService = flashlightService;
        }

        public async Task InitializeAsync()
        {
            // Obtener nombre del usuario
            UserName = Preferences.Default.Get("current_user_name", "Usuario");

            // Cargar frase motivacional
            await LoadQuoteAsync();
        }

        [RelayCommand]
        private async Task LoadQuoteAsync()
        {
            try
            {
                IsLoadingQuote = true;
                var quote = await _quoteService.GetRandomQuoteAsync();
                QuoteText = quote.Text;
                QuoteAuthor = quote.Author;
            }
            catch (Exception ex)
            {
                QuoteText = "Cada día es una nueva oportunidad para crecer.";
                QuoteAuthor = "Anónimo";
            }
            finally
            {
                IsLoadingQuote = false;
            }
        }

        [RelayCommand]
        private async Task ToggleFlashlightAsync()
        {
            try
            {
                await _flashlightService.ToggleFlashlightAsync();
                IsFlashlightOn = _flashlightService.IsOn;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"No se pudo activar la linterna: {ex.Message}", "OK");
            }
        }

        [RelayCommand]
        private async Task GoToTasksAsync()
        {
            await Shell.Current.GoToAsync("//TasksPage");
        }

        [RelayCommand]
        private async Task LogoutAsync()
        {
            var confirm = await Shell.Current.DisplayAlert(
                "Cerrar Sesión",
                "¿Estás seguro que deseas salir?",
                "Sí",
                "No");

            if (confirm)
            {
                // Apagar linterna si está encendida
                if (IsFlashlightOn)
                {
                    await _flashlightService.TurnOffAsync();
                }

                // Limpiar preferencias
                Preferences.Default.Remove("current_user_id");
                Preferences.Default.Remove("current_user_name");

                // Navegar al login
                await Shell.Current.GoToAsync("//LoginPage");
            }
        }
    }
}