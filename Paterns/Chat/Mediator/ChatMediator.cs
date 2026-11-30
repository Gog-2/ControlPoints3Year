using Paterns.Chat.Abstractions;

namespace Paterns.Chat.Mediator;

public class ChatMediator : IChatMediator
{
    private readonly List<IChatMember> _members = new List<IChatMember>();

    public void Register(IChatMember member)
    {
        if (!_members.Contains(member))
        {
            _members.Add(member);
        }
    }

    public void Send(string message, IChatMember sender)
    {
        foreach (IChatMember member in _members)
        {
            if (member != sender)
            {
                member.Receive(message);
            }
        }
    }
}
