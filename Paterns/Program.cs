using Paterns._3D.Demo;
using Paterns.Chat.Demo;
using Paterns.Coffe.Demo;
using Paterns.Order.Demo;
using Paterns.Shop.Demo;

namespace Paterns;

class Program
{
    static void Main(string[] args)
    {
        RunTreeD runTreeD = new RunTreeD();
        runTreeD.Run();

        RunCoffe runCoffe = new RunCoffe();
        runCoffe.Run();

        RunChat runChat = new RunChat();
        runChat.Run();

        RunOrder runOrder = new RunOrder();
        runOrder.Run();

        RunShop runShop = new RunShop();
        runShop.Run();
    }
}
