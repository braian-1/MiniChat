namespace ChatBotDDD.Domain.Interface;

public interface IAIProvider
{
    Task<string> GenerateResponseAsync(string prompt);
}