using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TaskFlow.Models;
using TaskFlow.Services;

namespace TaskFlow.ViewModels
{
    public partial class LoginViewModel : ObservableObject
    {
        private readonly DatabaseService _databaseService;

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private bool isBusy;

        public LoginViewModel(DatabaseService databaseService)
        {
            _databaseService = databaseService;

            // Crear usuario de prueba si no existe
            CreateDefaultUserAsync();
        }

        private async void CreateDefaultUserAsync()
        {
            var existingUser = await _databaseService.GetUserByEmailAsync("demo@taskflow.com");
            if (existingUser == null)
            {
                var defaultUser = new User
                {
                    Email = "demo@taskflow.com",
                    Password = "12345",
                    Name = "Usuario Demo"
                };
                await _databaseService.SaveUserAsync(defaultUser);
            }
        }

        [RelayCommand]
        private async Task LoginAsync()
        {
            if (IsBusy) return;

            // Validaciones
            if (string.IsNullOrWhiteSpace(Email))
            {
                await Shell.Current.DisplayAlert("Error", "Por favor ingresa tu email", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(Password))
            {
                await Shell.Current.DisplayAlert("Error", "Por favor ingresa tu contraseña", "OK");
                return;
            }

            try
            {
                IsBusy = true;

                // Validar credenciales
                var isValid = await _databaseService.ValidateUserAsync(Email, Password);

                if (isValid)
                {
                    var user = await _databaseService.GetUserByEmailAsync(Email);

                    // Guardar ID del usuario en preferencias
                    Preferences.Default.Set("current_user_id", user.Id);
                    Preferences.Default.Set("current_user_name", user.Name);

                    // Navegar a la página principal
                    await Shell.Current.GoToAsync("//HomePage");
                }
                else
                {
                    await Shell.Current.DisplayAlert("Error", "Email o contraseña incorrectos", "OK");
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"Error al iniciar sesión: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        [RelayCommand]
        private async Task GoToRegisterAsync()
        {
            await Shell.Current.GoToAsync("//RegisterPage");
        }
    }
}