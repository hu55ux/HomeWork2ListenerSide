using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text.Json;
using ListenerSide;

var ip = IPAddress.Parse("127.0.0.1");
var port = 27001;
var listener = new TcpListener(ip, port);
listener.Start();
while (true)
{
    var client = listener.AcceptTcpClient();
    var stream = client.GetStream();
    var br = new BinaryReader(stream);
    var bw = new BinaryWriter(stream);

    while (true)
    {
        var input = br.ReadString();
        Console.WriteLine(input);
        var command = JsonSerializer.Deserialize<Command>(input)!;
        switch (command.Text)
        {
            case Command.ProcessList:
                var processes = Process.GetProcesses();
                var procNames = JsonSerializer.Serialize(processes.Select(p => p.ProcessName));
                Console.WriteLine(procNames);
                break;
            case Command.Run:
                var process = Process.Start(command.Param!);
                bw.Write($"{process.ProcessName} started...");
                break;
            case Command.Kill:
                var procNams = Process.GetProcessesByName(command.Param);
                foreach (var p in procNams)
                {
                    if (!p.HasExited)
                    {
                        p.Kill();
                        Console.WriteLine($"{p.ProcessName} killed successfully!!");
                    }
                    else
                    {
                        Console.WriteLine($"{p.ProcessName} not started!!");
                    }
                }
                break;
            default:
                break;
        }
    }
}
