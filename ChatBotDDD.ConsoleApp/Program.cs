using ChatBotDDD.Application.Services;
using ChatBotDDD.Infrastructure.AI;

class Program
{
    static async Task Main(string[] args)
    {
        Console.WriteLine("Ingresa su API Key de Gemini:");
        string apiKey = Console.ReadLine();
        
        var aiProvider = new GeminiAIProvider(apiKey);
        var appService = new ChatBotApplicationService(aiProvider);
        
        Console.WriteLine("Chat IA con Gemini iniciado. Escribe 'salir' para terminar.");

        while (true)
        {
            Console.Write("\nTú: ");
            string input = Console.ReadLine();

            if (input.Equals("salir", StringComparison.OrdinalIgnoreCase))
                break;
            
            var message = await appService.ProcessMessageAsync(input);
            Console.WriteLine($"Gemini: {message.Response}");
        }
    }
}