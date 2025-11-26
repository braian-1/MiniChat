using ChatBotDDD.Domain.Entities;
using ChatBotDDD.Domain.Interface;

namespace ChatBotDDD.Application.Services;

public class ChatBotApplicationService
{
    private readonly IAIProvider _aiProvider;

    public ChatBotApplicationService(IAIProvider aiProvider)
    {
        _aiProvider = aiProvider;
    }

    public async Task<ChatMessage> ProcessMessageAsync(string userInput)
    {
        var message = new ChatMessage(userInput);
        
        string response = await _aiProvider.GenerateResponseAsync(userInput);
        
        message.SetResponse(response);
        return message;
    }
}