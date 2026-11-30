namespace Paterns.Chat.Abstractions;

public interface IChatMediator
{
    void Register(IChatMember member);
    void Send(string message, IChatMember sender);
}
