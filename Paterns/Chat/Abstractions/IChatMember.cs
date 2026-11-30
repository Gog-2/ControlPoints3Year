namespace Paterns.Chat.Abstractions;

public interface IChatMember
{
    string Name { get; }
    void Send(string message);
    void Receive(string message);
}
