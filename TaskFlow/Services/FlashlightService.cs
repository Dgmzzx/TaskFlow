namespace TaskFlow.Services
{
    public class FlashlightService
    {
        private bool _isOn = false;

        public bool IsOn => _isOn;

        public async Task ToggleFlashlightAsync()
        {
            try
            {
                if (_isOn)
                {
                    await Flashlight.Default.TurnOffAsync();
                    _isOn = false;
                }
                else
                {
                    await Flashlight.Default.TurnOnAsync();
                    _isOn = true;
                }
            }
            catch (FeatureNotSupportedException)
            {
                await Shell.Current.DisplayAlert("Error", "La linterna no está disponible en este dispositivo", "OK");
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Error", $"No se pudo activar la linterna: {ex.Message}", "OK");
            }
        }

        public async Task TurnOffAsync()
        {
            try
            {
                if (_isOn)
                {
                    await Flashlight.Default.TurnOffAsync();
                    _isOn = false;
                }
            }
            catch { }
        }
    }
}