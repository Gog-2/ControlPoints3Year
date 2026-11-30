using Paterns.Chat.Mediator;
using Paterns.Chat.Members;

namespace Paterns.Chat.Demo;

public class RunChat
{
    public void Run()
    {
        Console.WriteLine("=== Chat: Mediator ===");

        ChatMediator mediator = new ChatMediator();

        ChatMember alice = new ChatMember("Алиса", mediator);
        ChatMember bob = new ChatMember("Боб", mediator);
        ChatMember charlie = new ChatMember("Чарли", mediator);

        mediator.Register(alice);
        mediator.Register(bob);
        mediator.Register(charlie);

        alice.Send("Привет всем!");
        bob.Send("Привет, Алиса!");
        charlie.Send("Всем хорошего дня!");

        Console.WriteLine();
    }
}
