using System.Net.Sockets;
using System.Text;

const string program = @"
def main():
  textmsg(""START -> A -> C (LEVEL 10)"")

  # Startposition (arm oppe)
  q_home_up = [0, -1.57, -1.57, -1.57, 1.57, 1.57]
  movej(q_home_up, a=0.6, v=0.4)

  # --- Punkt A (venstre), base-z niveauer ---
  xA = 0.25
  yA = -0.30
  rx = 0
  ry = 3.14
  rz = 0

  p_A_10 = p[xA, yA, 0.10, rx, ry, rz]
  p_A_0  = p[xA, yA, 0.00, rx, ry, rz]

  # --- Punkt C (foran), base-z niveauer ---
  xC = 0.35
  yC = 0.00

  p_C_10 = p[xC, yC, 0.10, rx, ry, rz]
  # p_C_0 kommer i næste step

  # --- Sekvens ---
  textmsg(""GO A10"")
  movel(p_A_10, a=0.4, v=0.2)

  textmsg(""GO A0"")
  movel(p_A_0,  a=0.2, v=0.1)

  textmsg(""BACK TO A10"")
  movel(p_A_10, a=0.2, v=0.1)

  textmsg(""GO C10"")
  movel(p_C_10, a=0.4, v=0.2)

  textmsg(""AT C10"")
end
main()
";




const int urscriptPort = 30002, dashboardPort = 29999;
const string IpAddress = "127.0.0.1"; // URSim i Docker på din PC

void SendString(string host, int port, string message)
{
   using var client = new TcpClient(host, port);
   using var stream = client.GetStream();
   stream.Write(Encoding.ASCII.GetBytes(message));
}

// (valgfrit) prøv at frigive bremser via dashboard:
SendString(IpAddress, dashboardPort, "brake release\n");

// send URScript til secondary interface:
SendString(IpAddress, urscriptPort, program);

// (valgfrit) stop programmet:
// SendString(IpAddress, dashboardPort, "stop\n");
