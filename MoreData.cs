//Extract this into the ShowMyNet(). They are compatible!
//Better below the Console.WriteLine("\nUDP statistics:") block;
Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("\nUDP listening ports:");
Console.ResetColor();
foreach (IPEndPoint endpoint in udpListeners)
        {
            Console.WriteLine("{0,-20}", endpoint.ToString());
        }

Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.WriteLine("\nTCP listening ports:");
Console.ResetColor();
IPEndPoint[] tcpListeners = tcp_properties.GetActiveTcpListeners();  
        foreach (IPEndPoint endpoint in tcpListeners)  
        {

            Console.WriteLine("{0,-20}", endpoint.ToString());

        }
