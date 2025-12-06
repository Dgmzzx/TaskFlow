using System.Text.Json;

namespace TaskFlow.Services
{
    public class QuoteService
    {
        private readonly HttpClient _httpClient;
        private readonly Random _random;
        private const string API_URL = "https://api.quotable.io/random?tags=inspirational";

        public QuoteService()
        {
            _httpClient = new HttpClient();
            _random = new Random();
        }

        public async Task<Quote> GetRandomQuoteAsync()
        {
            try
            {
                var response = await _httpClient.GetStringAsync(API_URL);
                var quoteResponse = JsonSerializer.Deserialize<QuoteResponse>(response);

                return new Quote
                {
                    Text = quoteResponse?.content ?? GetFallbackQuote().Text,
                    Author = quoteResponse?.author ?? GetFallbackQuote().Author
                };
            }
            catch (Exception ex)
            {
                // Si falla la API, devolver frase aleatoria de la lista
                System.Diagnostics.Debug.WriteLine($"⚠️ API falló, usando frase local: {ex.Message}");
                return GetFallbackQuote();
            }
        }

        private Quote GetFallbackQuote()
        {
            var fallbackQuotes = new List<Quote>
            {
                new Quote { Text = "El éxito es la suma de pequeños esfuerzos repetidos día tras día.", Author = "Robert Collier" },
                new Quote { Text = "La única forma de hacer un gran trabajo es amar lo que haces.", Author = "Steve Jobs" },
                new Quote { Text = "No cuentes los días, haz que los días cuenten.", Author = "Muhammad Ali" },
                new Quote { Text = "El futuro pertenece a quienes creen en la belleza de sus sueños.", Author = "Eleanor Roosevelt" },
                new Quote { Text = "La motivación es lo que te pone en marcha, el hábito es lo que hace que sigas.", Author = "Jim Ryun" },
                new Quote { Text = "Cree que puedes y ya estás a medio camino.", Author = "Theodore Roosevelt" },
                new Quote { Text = "La mejor manera de predecir el futuro es crearlo.", Author = "Peter Drucker" },
                new Quote { Text = "El único modo de hacer un gran trabajo es amar lo que haces.", Author = "Steve Jobs" },
                new Quote { Text = "La vida es 10% lo que te sucede y 90% cómo reaccionas ante ello.", Author = "Charles R. Swindoll" },
                new Quote { Text = "Tu tiempo es limitado, no lo desperdicies viviendo la vida de alguien más.", Author = "Steve Jobs" },
                new Quote { Text = "Los obstáculos son esas cosas espantosas que ves cuando apartas los ojos de tu objetivo.", Author = "Henry Ford" },
                new Quote { Text = "No esperes el momento perfecto, toma el momento y hazlo perfecto.", Author = "Anónimo" },
                new Quote { Text = "La persistencia es el camino del éxito.", Author = "Charles Chaplin" },
                new Quote { Text = "El éxito no es la clave de la felicidad. La felicidad es la clave del éxito.", Author = "Albert Schweitzer" },
                new Quote { Text = "Haz hoy lo que otros no quieren, haz mañana lo que otros no pueden.", Author = "Jerry Rice" },
                new Quote { Text = "La diferencia entre lo ordinario y lo extraordinario es ese pequeño extra.", Author = "Jimmy Johnson" },
                new Quote { Text = "No te rindas. El comienzo es siempre el más difícil.", Author = "Anónimo" },
                new Quote { Text = "Cada día es una nueva oportunidad para cambiar tu vida.", Author = "Anónimo" },
                new Quote { Text = "El fracaso es la oportunidad de empezar de nuevo de forma más inteligente.", Author = "Henry Ford" },
                new Quote { Text = "La disciplina es el puente entre metas y logros.", Author = "Jim Rohn" },
                new Quote { Text = "No busques el momento perfecto, toma el momento y hazlo perfecto.", Author = "Anónimo" },
                new Quote { Text = "El talento gana juegos, pero el trabajo en equipo y la inteligencia ganan campeonatos.", Author = "Michael Jordan" },
                new Quote { Text = "La acción es la clave fundamental de todo éxito.", Author = "Pablo Picasso" },
                new Quote { Text = "El éxito es ir de fracaso en fracaso sin perder el entusiasmo.", Author = "Winston Churchill" },
                new Quote { Text = "La educación es el arma más poderosa que puedes usar para cambiar el mundo.", Author = "Nelson Mandela" },
                new Quote { Text = "Nunca es demasiado tarde para ser lo que podrías haber sido.", Author = "George Eliot" },
                new Quote { Text = "La creatividad es la inteligencia divirtiéndose.", Author = "Albert Einstein" },
                new Quote { Text = "No midas el progreso por lo que has logrado, sino por lo que deberías haber logrado con tu capacidad.", Author = "Dr. J.H. Jowett" },
                new Quote { Text = "El secreto de salir adelante es comenzar.", Author = "Mark Twain" },
                new Quote { Text = "Si puedes soñarlo, puedes hacerlo.", Author = "Walt Disney" },
                new Quote { Text = "La oportunidad no sucede, la creas tú.", Author = "Chris Grosser" },
                new Quote { Text = "No dejes que lo que no puedes hacer interfiera con lo que puedes hacer.", Author = "John Wooden" },
                new Quote { Text = "El éxito usualmente viene a aquellos que están demasiado ocupados para estar buscándolo.", Author = "Henry David Thoreau" },
                new Quote { Text = "Sólo aquellos que se arriesgan a ir demasiado lejos pueden descubrir lo lejos que pueden llegar.", Author = "T.S. Eliot" },
                new Quote { Text = "La motivación es lo que te pone en marcha, el hábito es lo que hace que sigas.", Author = "Jim Ryun" },
                new Quote { Text = "Todo lo que siempre has querido está al otro lado del miedo.", Author = "George Addair" },
                new Quote { Text = "Los sueños no tienen fecha de caducidad, respira hondo y vuelve a intentarlo.", Author = "Anónimo" },
                new Quote { Text = "El éxito no es definitivo, el fracaso no es fatal: es el coraje para continuar lo que cuenta.", Author = "Winston Churchill" },
                new Quote { Text = "Haz de cada día tu obra maestra.", Author = "John Wooden" },
                new Quote { Text = "La única manera de hacer un gran trabajo es amar lo que haces.", Author = "Steve Jobs" },
                new Quote { Text = "Cada logro comienza con la decisión de intentarlo.", Author = "Anónimo" },
                new Quote { Text = "Tu actitud, no tu aptitud, determinará tu altitud.", Author = "Zig Ziglar" },
                new Quote { Text = "El camino hacia el éxito está siempre en construcción.", Author = "Lily Tomlin" },
                new Quote { Text = "No esperes. El tiempo nunca será el adecuado.", Author = "Napoleon Hill" },
                new Quote { Text = "La única limitación es la que te pones a ti mismo.", Author = "Anónimo" },
                new Quote { Text = "El éxito es la capacidad de ir de fracaso en fracaso sin perder el entusiasmo.", Author = "Winston Churchill" },
                new Quote { Text = "Haz lo que puedas, con lo que tienes, donde estés.", Author = "Theodore Roosevelt" },
                new Quote { Text = "Los ganadores encuentran formas, los perdedores encuentran excusas.", Author = "Anónimo" },
                new Quote { Text = "La mejor venganza es el éxito masivo.", Author = "Frank Sinatra" },
                new Quote { Text = "Si no construyes tus sueños, alguien te contratará para construir los suyos.", Author = "Tony Gaskins" }
            };

            return fallbackQuotes[_random.Next(fallbackQuotes.Count)];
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