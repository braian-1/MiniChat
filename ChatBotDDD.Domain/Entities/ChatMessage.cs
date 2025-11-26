namespace ChatBotDDD.Domain.Entities;

public class ChatMessage
{
    public string UserInput { get; private set; }
    public string Response { get; private set; }

    public ChatMessage(string userInput)
    {
        UserInput = userInput;
    }

    public void SetResponse(string response)
    {
        Response = response;
    }
}