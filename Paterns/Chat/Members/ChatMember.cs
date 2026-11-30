using Paterns.Chat.Abstractions;

namespace Paterns.Chat.Members;

public class ChatMember : IChatMember
{
    private readonly IChatMediator _mediator;
    private readonly string _name;

    public string Name => _name;

    public ChatMember(string name, IChatMediator mediator)
    {
        _name = name;
        _mediator = mediator;
    }

    public void Send(string message)
    {
        Console.WriteLine($"{Name} → {message}");
        _mediator.Send(message, this);
    }

    public void Receive(string message)
    {
        Console.WriteLine($"[{Name}] получил: {message}");
    }
}
