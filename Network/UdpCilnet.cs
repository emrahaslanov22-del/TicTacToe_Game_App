using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using TicTacToe_Game_App.Models;

namespace TicTacToe_Game_App.Network
{
    public class UdpCilnet
    {
        private UdpClient client;
        private IPEndPoint ep;

        public UdpCilnet(string ip, int port)
        {
            client = new UdpClient();
            ep = new IPEndPoint(IPAddress.Parse(ip), port);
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

            client.Send(bytes, bytes.Length, ep);
        }
    }
}
