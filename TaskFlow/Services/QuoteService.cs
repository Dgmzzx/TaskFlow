using System.Text.Json;

namespace TaskFlow.Services
{
    public class QuoteService
    {
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://api.quotable.io/random?tags=inspirational";

        public QuoteService()
        {
            _httpClient = new HttpClient();
        }

        public async Task<Quote> GetRandomQuoteAsync()
        {
            try
            {
                var response = await _httpClient.GetStringAsync(API_URL);
                var quoteResponse = JsonSerializer.Deserialize<QuoteResponse>(response);

                return new Quote
                {
                    Text = quoteResponse?.content ?? "Cada día es una nueva oportunidad para crecer.",
                    Author = quoteResponse?.author ?? "Anónimo"
                };
            }
            catch (Exception ex)
            {
                // Si falla la API, devolver frase por defecto
                return new Quote
                {
                    Text = "El éxito es la suma de pequeños esfuerzos repetidos día tras día.",
                    Author = "Robert Collier"
                };
            }
        }

        // Clase para deserializar la respuesta de la API
        private class QuoteResponse
        {
            public string content { get; set; }
            public string author { get; set; }
        }
    }

    // Modelo para las frases
    public class Quote
    {
        public string Text { get; set; }
        public string Author { get; set; }
    }
}
