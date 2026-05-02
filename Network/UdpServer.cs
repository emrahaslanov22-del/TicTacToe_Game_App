using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TicTacToe_Game_App.Game;
using TicTacToe_Game_App.Models;

namespace TicTacToe_Game_App.Network
{
    public class UdpServer
    {
        private UdpClient client;
        private IPEndPoint remoteEp;
        private GameEngine _game;

        public UdpServer(GameEngine game, int myPort, string remoteIp, int remotePort)
        {
            _game = game;

            client = new UdpClient(myPort);

            remoteEp = new IPEndPoint(IPAddress.Parse(remoteIp), remotePort);
        }

        public void StartListening()
        {
            Task.Run(() =>
            {
                IPEndPoint ep = new IPEndPoint(IPAddress.Any, 0);

                while (true)
                {
                    var data = client.Receive(ref ep);
                    var json = Encoding.UTF8.GetString(data);

                    var move = JsonSerializer.Deserialize<Move>(json);

                    _game.ApplyMove(move.Player, move.Position);
                    _game.Show();
                }
            });
        }
        public void Send(string player, int pos)
        {
            var move = new Move
            {
                Player = player,
                Position = pos
            };

            var json = JsonSerializer.Serialize(move);
            var bytes = Encoding.UTF8.GetBytes(json);

            client.Send(bytes, bytes.Length, remoteEp);
        }
    }
}
