using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Runtime.InteropServices;

namespace netstatExtended
{
    internal class Program
    {
        //MY DUDE I HAVE NO IDEA WHAT THE 16-72 THING DOES. COPIED IT FROM FORUM AND IT WORKS. DO NOT TOUCH IT
        [DllImport("kernel32.dll", SetLastError = true)]
        static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        static extern bool GetCurrentConsoleFontEx(
            IntPtr hConsoleOutput,
            bool bMaximumWindow,
            ref CONSOLE_FONT_INFOEX lpConsoleCurrentFontEx);

        [DllImport("kernel32.dll", SetLastError = true)]
        static extern bool SetCurrentConsoleFontEx(
            IntPtr hConsoleOutput,
            bool bMaximumWindow,
            ref CONSOLE_FONT_INFOEX lpConsoleCurrentFontEx);

        private const int STD_OUTPUT_HANDLE = -11;
        private const int TMPF_TRUETYPE = 4;
        private const int LF_FACESIZE = 32;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct CONSOLE_FONT_INFOEX
        {
            public uint cbSize;
            public uint nFont;
            public COORD dwFontSize;
            public int FontFamily;
            public int FontWeight;

            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = LF_FACESIZE)]
            public string FaceName;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct COORD
        {
            public short X;
            public short Y;
        }

        public static void SetConsoleFontSize(short sizeX, short sizeY)
        {
            IntPtr hnd = GetStdHandle(STD_OUTPUT_HANDLE);

            CONSOLE_FONT_INFOEX fontInfo = new CONSOLE_FONT_INFOEX();
            fontInfo.cbSize = (uint)Marshal.SizeOf(fontInfo);

            GetCurrentConsoleFontEx(hnd, false, ref fontInfo);

            //Setting a new font size
            fontInfo.dwFontSize.X = sizeX;  //width
            fontInfo.dwFontSize.Y = sizeY;  //height

            //You can choose your own font
            // fontInfo.FaceName = "Consolas"; // Or "Lucida Console"

            SetCurrentConsoleFontEx(hnd, false, ref fontInfo);
        }






        private static int counter = 0;
        private static bool isRunning = true;

        static Dictionary<int, string> knownPorts = new Dictionary<int, string>
{
    // Windows system ports
    { 135, "RPC (Remote Procedure Call)" },
    { 137, "NetBIOS Name Service" },
    { 138, "NetBIOS Datagram Service" },
    { 139, "NetBIOS Session Service (SMB over NetBIOS)" },
    { 445, "Microsoft-DS (SMB over TCP)" },
    { 593, "RPC over HTTP" },
    { 3389, "RDP (Remote Desktop Protocol)" },
    
    // DB's
    { 1433, "Microsoft SQL Server" },
    { 1434, "Microsoft SQL Monitor" },
    { 1521, "Oracle Database" },
    { 1522, "Oracle Database" },
    { 1525, "Oracle Database" },
    { 3306, "MySQL Database" },
    { 5432, "PostgreSQL" },
    { 27017, "MongoDB" },
    { 27018, "MongoDB Sharding" },
    { 27019, "MongoDB" },
    { 5984, "CouchDB" },
    { 6379, "Redis" },
    { 9200, "Elasticsearch" },
    { 9300, "Elasticsearch Cluster" },
    
    // Web-servers
    { 80, "HTTP" },
    { 443, "HTTPS" },
    { 8080, "HTTP Alternative/Proxy" },
    { 8443, "HTTPS Alternative" },
    { 8888, "HTTP Alternative" },
    { 8000, "HTTP Alternative/Django/Development" },
    { 3000, "Node.js/React/Grafana" },
    { 5000, "Flask/Development/Synology DSM" },
    
    // File protocols
    { 21, "FTP" },
    { 22, "SSH" },
    { 23, "Telnet [unsafe]" },
    { 69, "TFTP" },
    { 2049, "NFS" },
    { 873, "rsync" },
    
    // Mail protocols
    { 25, "SMTP" },
    { 110, "POP3" },
    { 143, "IMAP" },
    { 465, "SMTPS" },
    { 587, "SMTP Submission" },
    { 993, "IMAPS" },
    { 995, "POP3S" },
    
    // Remote access
    { 5900, "VNC" },
    { 5901, "VNC" },
    { 5800, "VNC over HTTP" },
    { 5801, "VNC over HTTP" },
    { 5190, "AOL/ICQ" },
    
    // Game servers
    { 27015, "Steam/CS:GO" },
    { 25565, "Minecraft" },
    { 7777, "Unreal Tournament" },
    { 28960, "Call of Duty" },
    
    // Virtualization
    { 902, "VMware ESXi" },
    { 903, "VMware ESXi" },
    { 2375, "Docker [unsafe]" },
    { 2376, "Docker TLS" },
    
    // Net protocols
    { 53, "DNS" },
    { 67, "DHCP Server" },
    { 68, "DHCP Client" },
    { 161, "SNMP" },
    { 162, "SNMP Trap" },
    { 389, "LDAP" },
    { 636, "LDAPS" },
    { 1812, "RADIUS Authentication" },
    { 1813, "RADIUS Accounting" },
    
    // Dangerous ports
    { 4444, "Meterpreter" },
    { 31337, "Back Orifice" },
    { 666, "Doom/IRC" },
    { 1337, "Backdoor" },
    { 12345, "NetBus" },
    { 12346, "NetBus" },
    { 20034, "NetBus Pro" },
    { 27374, "SubSeven" },
    { 54320, "Back Orifice 2000" },
    { 54321, "Back Orifice 2000" },
    
    // Media-servers
    { 32400, "Plex Media Server" },
    { 1900, "UPnP/SSDP" },
    { 5001, "Synology DSM" },
    
    // IoT
    { 1883, "MQTT" },
    { 8883, "MQTTS" },
    { 5683, "CoAP" },
    { 5684, "CoAPS" },
    
    // Monitoring
    { 9090, "Prometheus" },
    { 9093, "Alertmanager" },
    { 9100, "Node Exporter" },
    
    // Containers and orchestration
    { 6443, "Kubernetes API" },
    { 10250, "Kubelet API" },
    { 10255, "Kubelet Read-Only" },
    { 10256, "kube-proxy" },
    { 2379, "etcd Client" },
    { 2380, "etcd Peer" },
    
    // Other
    { 514, "Syslog" },
    { 1194, "OpenVPN" },
    { 1723, "PPTP" },
    { 1701, "L2TP" },
    { 5060, "SIP" },
    { 5061, "SIPS" },
    { 5222, "XMPP/Jabber" },
    { 5269, "XMPP Server-to-Server" },
    { 6667, "IRC" },
    { 6697, "IRC over SSL" },
    { 10000, "Webmin" }
};

        public static bool IsDangerousPort(int port)
        {
            // Dangerous ports list
            int[] dangerousPorts = {
        135, 137, 138, 139, 445,  // Windows vulnerabilities (SMB, RPC)
        1433, 1434,               // SQL Server
        22, 23, 3389, 5900,       // Remote access (SSH, Telnet, RDP, VNC)
        4444, 31337, 12345, 27374 // Known backdoor ports
    };

            return dangerousPorts.Contains(port);
        }

        public static void ShowKnownPorts()
        {

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("\nAll known and POTENTIALLY dangerous ports");
            Console.WriteLine("{0,-10} {1,-25} {2,-25} {3,-30} | {4,-15}  |",
                "Port", "Local address", "External address", "Service", "Status");
            Console.ResetColor();
            var properties = IPGlobalProperties.GetIPGlobalProperties();

            // Checking TCPs
            var tcpConnections = properties.GetActiveTcpConnections();



            foreach (var c in tcpConnections)
            {
                switch (c.State)
                {
                    case TcpState.Established:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    case TcpState.CloseWait:
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    case TcpState.TimeWait:
                    case TcpState.FinWait1:
                    case TcpState.FinWait2:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case TcpState.Listen:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case TcpState.Closed:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                    case TcpState.Closing:
                    case TcpState.LastAck:
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                }

                bool localIsKnown = knownPorts.TryGetValue(c.LocalEndPoint.Port, out string localService);
                bool remoteIsKnown = knownPorts.TryGetValue(c.RemoteEndPoint.Port, out string remoteService);

                if (localIsKnown || remoteIsKnown)
                {
                    int foundPort = localIsKnown ? c.LocalEndPoint.Port : c.RemoteEndPoint.Port;
                    string service = localIsKnown ? localService : remoteService;

                    // Is dangerous?
                    bool isDangerous = IsDangerousPort(c.LocalEndPoint.Port) || IsDangerousPort(c.RemoteEndPoint.Port);

                    if (isDangerous)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }

                    Console.WriteLine("{0,-10} {1,-25} {2,-25} {3,-30} | {4,-15} *|",
                        foundPort,
                        c.LocalEndPoint.ToString(),
                        c.RemoteEndPoint.ToString(),
                        service,
                        c.State.ToString());

                    if (isDangerous)
                    {
                        Console.ResetColor();
                    }
                }
            }
            Console.ResetColor();
            // Checking TCP listeners
            Console.WriteLine("\nKnown TCP [dangerous are red]");
            var tcpListeners = properties.GetActiveTcpListeners();
            foreach (var endpoint in tcpListeners)
            {
                if (knownPorts.TryGetValue(endpoint.Port, out string service))
                {
                    bool isDangerous = IsDangerousPort(endpoint.Port);

                    if (isDangerous)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }

                    Console.WriteLine("{0,-10} {1,-25} {2,-30}",
                        endpoint.Port,
                        endpoint.Address.ToString(),
                        service);

                    if (isDangerous)
                    {
                        Console.ResetColor();
                    }
                }
            }

            // Checking UDP listeners
            Console.WriteLine("\nKnown UDP [dangerous are red]");
            var udpListeners = properties.GetActiveUdpListeners();
            foreach (var endpoint in udpListeners)
            {
                if (knownPorts.TryGetValue(endpoint.Port, out string service))
                {
                    bool isDangerous = IsDangerousPort(endpoint.Port);

                    if (isDangerous)
                    {
                        Console.ForegroundColor = ConsoleColor.Red;
                    }

                    Console.WriteLine("{0,-10} {1,-25} {2,-30}",
                        endpoint.Port,
                        endpoint.Address.ToString(),
                        service);

                    if (isDangerous)
                    {
                        Console.ResetColor();
                    }
                }
            }

            Console.ResetColor(); 
        }

        public static void ShowMyNet()
        {
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("Active TCP:");
            Console.WriteLine("{0,-20} {1,-20}  | {2,-15}  |",
                 "Local address", "External address", "Status");
            Console.ResetColor();
            // Getting all active TCP connections
            IPGlobalProperties tcp_properties = IPGlobalProperties.GetIPGlobalProperties();
            TcpConnectionInformation[] tcp_connections = tcp_properties.GetActiveTcpConnections();

            foreach (TcpConnectionInformation c in tcp_connections)
            {
                //Set the color depending on the status
                //Each case has its own color, but I combined some of them because they are similar in essence, like TimeWait FinWait1 FinWait2
                switch (c.State)
                {
                    case TcpState.Established:
                        Console.ForegroundColor = ConsoleColor.Green;
                        break;
                    case TcpState.CloseWait:
                        Console.ForegroundColor = ConsoleColor.DarkYellow;
                        break;
                    case TcpState.TimeWait:
                    case TcpState.FinWait1:
                    case TcpState.FinWait2:
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        break;
                    case TcpState.Listen:
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        break;
                    case TcpState.Closed:
                        Console.ForegroundColor = ConsoleColor.Gray;
                        break;
                    case TcpState.Closing:
                    case TcpState.LastAck:
                        Console.ForegroundColor = ConsoleColor.DarkMagenta;
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        break;
                }

                Console.WriteLine("{0,-20} {1,-20}  | {2,-15} *|",
                    c.LocalEndPoint.ToString(),
                    c.RemoteEndPoint.ToString(),
                    c.State.ToString());
            }
            Console.ResetColor();
            // All active UDP connections
            IPGlobalProperties udp_properties = IPGlobalProperties.GetIPGlobalProperties();
            IPEndPoint[] udpListeners = udp_properties.GetActiveUdpListeners();
            UdpStatistics udpStats = udp_properties.GetUdpIPv4Statistics();

            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("\nUDP statistics:");
            Console.WriteLine("---------------------------");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.DarkGreen;
            Console.WriteLine($"Packets received: {udpStats.DatagramsReceived}");
            Console.WriteLine($"Packages sent: {udpStats.DatagramsSent}");
            Console.ForegroundColor = ConsoleColor.DarkCyan;
            Console.WriteLine("---------------------------");
            Console.ResetColor();
            Console.ResetColor();

        }

        public static void CountTime()
        {
            int secondsCount = 0;
            while (true)
            {
                Thread.Sleep(1000); //Waits for 1 sec
                secondsCount++;

                if (secondsCount >= 3) //Counts till 3 and reloading
                {
                    Console.Clear(); 
                    ShowMyNet();
                    ShowKnownPorts();
                    secondsCount = 0; 
                }
            }
        }

        static void Main(string[] args)
        {
            Console.Title = "NetStatExtended - НИИ БАЛОВСТВА";
            SetConsoleFontSize(9, 13);
            // We run it in a separate thread so as not to block execution.
            Thread countThread = new Thread(CountTime);
            countThread.Start();

            
            Console.ReadLine();
        }

    }
    
}
