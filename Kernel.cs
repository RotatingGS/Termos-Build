using System;
using Sys = Cosmos.Kernel.System;
using Cosmos.Kernel.HAL;
using Cosmos.System.FileSystem;
using Cosmos.System.FileSystem.VFS;
using System.IO;
using System.Net.Security;


namespace Termos;

/// <summary>
/// Main kernel class - inherits from Cosmos.Kernel.System.Kernel.
/// </summary>
public class Kernel : Sys.Kernel
{
    private CosmosVFS fs;

    protected override void BeforeRun()
    {
        fs = new CosmosVFS();
        VFSManager.RegisterVFS(fs);

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Logo();
    }

    protected override void Run()
    {
        string read = "#READ";
        string make = "#CREATE";
        string InputS = Console.ReadLine();
        String InputS2 = InputS.ToUpper();
        if (InputS2 == "#INFO")
        {
            Logo();
        }
        if (InputS2 == "#TIME")
        {
            Time();
        }
        if (InputS2 == "#MISSINGNO")
        {
            MN();
        }
        if (InputS2 == "#POWEROFF")
        {
            Sys.Power.Shutdown();
        }
        if (InputS2 == "#CLOCK")
        {
            Clock();
        }
        if (InputS2 == "#COMMANDS")
        {
            Coms();
        }
        if (InputS2 == "#SKADO")
        {
            Skado();
        }
        if (InputS2.Contains(make))
        {
            string NameF = InputS2.Replace(make, "");
            Makethefile(NameF);
        }
        if (InputS2.Contains(read))
        {
            string NameR = InputS2.Replace(read, "");
            Read(NameR);
        }
    }
    public static void Logo()
    {
        Console.WriteLine(@" _____   ___   ___   __  __    ___    ___
|_   _| | __| | _ \ |  \/  |  / _ \  / __|
  | |   | _|  |   / | |\/| | | (_) | \__ \
  |_|   |___| |_|_\ |_|  |_|  \___/  |___/
");
        Console.WriteLine("\nTermos: Os Build 1C");
    }
    public static void Time()
    {
        string H = DateTime.Now.Hour.ToString();
        string M = DateTime.Now.Minute.ToString();

        string Time = H + ":" + M;

        Console.WriteLine(Time);
    }
    public static void MN()
    {
        Console.WriteLine(@"
           ┌───┐
           |#  |
           |   |
       ┌───┘   |
       | #     |
       └───────┘
");
    }
    public static void Clock()
    {
        Console.Clear();
        string HC = DateTime.Now.Hour.ToString();
        string MC = DateTime.Now.Minute.ToString();
        string SC = DateTime.Now.Second.ToString();

        string Time = HC + ":" + MC;

        Console.WriteLine(Time);
        while (true)
        {
            string SC2 = DateTime.Now.Second.ToString();
            if (SC != SC2)
            {
                Console.Clear();
                HC = DateTime.Now.Hour.ToString();
                MC = DateTime.Now.Minute.ToString();
                SC = DateTime.Now.Second.ToString();
                Time = HC + ":" + MC;
                Console.WriteLine(Time);
            }
        }
    }
    public static void Coms()
    {
        Console.WriteLine("\n#Info: Os Info");

        Console.WriteLine("\n#Time: Says Time");
        Console.WriteLine("\n#Clock: Clock");

        Console.WriteLine("\n#PowerOff: Turns off");
    }
    public static void Skado()
    {
        Console.WriteLine("\n#Skado\n");
    }
    public static void Makethefile(string fm)
    {
        File.Create(@"0:\" + fm).Close();
    }
    public static void Read(string mf)
    {
        string fileR = @"0:\" + mf;
        string rtxt = fileR.ReadAllText();
        Console.WriteLine(rtxt);
    }

}
