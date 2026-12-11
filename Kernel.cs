using System;
using Sys = Cosmos.Kernel.System;
using Cosmos.Kernel.HAL;
using Cosmos.System.FileSystem;
using Cosmos.System.FileSystem.VFS;
using System.IO;

namespace Termos;

/// <summary>
/// Main kernel class - inherits from Cosmos.Kernel.System.Kernel.
/// </summary>
public class Kernel : Sys.Kernel
{
    private CosmosVFS fs;

    protected override void BeforeRun()
    {
        audioStart();
        fs = new CosmosVFS();
        VFSManager.RegisterVFS(fs);

        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Logo();
    }

    protected override void Run()
    {
        Console.WriteLine("Type a Command. #Commands for Command List.");
        string read = "#READ";
        string make = "#CREATE";
        string Col = "#TC";
        string ColB = "#BC";
        string delete = "#DEL";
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
        if (InputS2.Contains(ColB))
        {
            string NameB = InputS2.Replace(Colb, "");
            ChangeBC(colourb);
        }
        if (InputS2.Contains(delete))
        {
            string NameD = InputS2.Replace(delete, "");
            Del(NameD);
        }
    }
    public static void Logo()
    {
        Console.WriteLine(@" _____   ___   ___   __  __    ___    ___
|_   _| | __| | _ \ |  \/  |  / _ \  / __|
  | |   | _|  |   / | |\/| | | (_) | \__ \
  |_|   |___| |_|_\ |_|  |_|  \___/  |___/
        ");
        Console.WriteLine("\nTermos: Os Build 2");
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
           ⌐---¬
           |#  |
           |   |
       ┌---┘   |
       | #     |
       └───────┘
");
        Cosmos.System.PCSpeaker.Beep(0x80, 0x80);
    }
    public static void Clock()
    {
        Console.Clear();
        string HC = DateTime.Now.Hour.ToString();
        string MC = DateTime.Now.Minute.ToString();
        string SC = DateTime.Now.Second.ToString();

        string Time = HC + ":" + MC;

        Console.WriteLine(Time);

        bool run = true;
        while (run)
        {
            string SC2 = DateTime.Now.Second.ToString();
            if (SC != SC2)
            {
                Cosmos.System.PCSpeaker.Beep(0xA1, 0xA4);
                Console.Clear();
                HC = DateTime.Now.Hour.ToString();
                MC = DateTime.Now.Minute.ToString();
                SC = DateTime.Now.Second.ToString();
                Time = HC + ":" + MC;
                Console.WriteLine(Time);
            }
            if (System.Console.KeyAvailable)
            {
                var But = System.Console.ReadKey(intercept: true);
                if (But.Key == System.ConsoleKey.Escape)
                {
                    run = false;
                }
            }
        }
    }
    public static void Coms()
    {
        Console.WriteLine("\n#Info: Os Info");

        Console.WriteLine("\n#Time: Says Time");
        Console.WriteLine("\n#Clock: Clock");

        Console.WriteLine("\n\n#Create [File Name]: Makes a new file");
        Console.WriteLine("\n#Read [File Name]: Reads File");
        Console.WriteLine("\n#Del [File Name]: Deletes a File");

        Console.WriteLine("\n\n#TC [Colour]: Changes colour of text");
        Console.WriteLine("\n#BC [Colour]: Changes colour of background");

        Console.WriteLine("\n\n#PowerOff: Turns off");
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
        string rtxt = File.ReadAllText(fileR);
        Console.WriteLine(rtxt);
    }
    public static void audioStart()
    {
        Cosmos.System.PCSpeaker.Beep(0xA2, 0xA1);
        Cosmos.System.PCSpeaker.Beep(0xA9, 0xA1);
        Cosmos.System.PCSpeaker.Beep(0xA1, 0xA1);
    }
    public static void ChangeTC(string colour)
    {
        Console.ForegroundColor = ConsoleColor.colour;
    }
    public static void ChangeBC(string colourb)
    {
        Console.BackgroundColor = ConsoleColor.colourb;
    }
    public static void Del(string Df)
    {
        string fileD = @"0:\" + df;
        File.Delete(fileD);
        Cosmos.System.PCSpeaker.Beep(0xA5, 0xA5);
        Cosmos.System.PCSpeaker.Beep(0xA4, 0xA4);
        Cosmos.System.PCSpeaker.Beep(0xA3, 0xA3);
        Cosmos.System.PCSpeaker.Beep(0xA2, 0xA2);
        Cosmos.System.PCSpeaker.Beep(0xA1, 0xA1);
    }

}
