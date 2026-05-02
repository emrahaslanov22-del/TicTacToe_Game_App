using TicTacToe_Game_App.Game;
using TicTacToe_Game_App.Network;

namespace TicTacToe_Game_App
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("X or O: ");
            string symbol = Console.ReadLine().ToUpper();

            Console.Write("Your Password: ");
            int myPort = int.Parse(Console.ReadLine());

            string ip = "192.168.1.11";

            Console.Write("Player Password: ");
            int remotePort = int.Parse(Console.ReadLine());

            GameEngine game = new GameEngine();

            UdpServer Agent = new UdpServer(game, myPort, ip, remotePort);

            Agent.StartListening();

            Console.WriteLine("Game Player");

            while (true)
            {
                Console.Write("\nMove (1-9): ");

                if (!int.TryParse(Console.ReadLine(), out int pos))
                    continue;

                Agent.Send(symbol, pos);
            }
        }
    }
}
