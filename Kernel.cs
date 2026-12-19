using System;
using Sys = Cosmos.Kernel.System;
using Cosmos.Kernel.HAL;
using System.IO;
using System.Drawing;
using System.Threading;
//using Cosmos.System.Graphics;
using Cosmos.System.ScanMaps;

namespace Termos;

/// <summary>
/// Main kernel class - inherits from Cosmos.Kernel.System.Kernel.
/// </summary>
public class Kernel : Sys.Kernel
{

    protected override void BeforeRun()
    {
        SetKeyLayout(new GB_Standard());
        Console.Clear();
        Console.ForegroundColor = ConsoleColor.Green;
        Logo();
        StartBoot();
    }

    protected override void Run()
    {
        bool But;
        if (!But)
        {
            Console.WriteLine("Type a Command. #Commands for Command List.");
            string read = "#READ ";
            string make = "#CREATE ";
            string Col = "#TC ";
            string Colb = "#BC ";
            string delete = "#DEL ";
            string write = "#AW ";
			string dis = "#SHOW ";
            string InputS = Console.ReadLine();
            String InputS2 = InputS.ToUpper();
            log(InputS);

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
            if (InputS2.Contains(Col))
            {
                string NameT = InputS2.Replace(Col, "");
                ChangeTC(NameT);
            }
            //if (InputS2.Contains(Colb))
            //{
            //    string NameB = InputS2.Replace(Colb, "");
            //    ChangeBC(NameB);
            //}

            if (InputS2.Contains(delete))
            {
                string NameD = InputS2.Replace(delete, "");
                Del(NameD);
            }

            if (InputS2 == "#INTHISOSISUMMONFF")
            {
                CallGData();
            }
            if (InputS2 == "#HISTORY")
            {
                HiLog();
            }
            if (InputS2 == "#CLEAR")
            {
                Clears();
            }
            if (InputS2 == "#REM-HIS")
            {
                ClearHistory();
            }
            if (InputS2 == "#DAY")
            {
                Date();
            }
            if (InputS2.Contains(write))
            {
                string NameWs = InputS2.Replace(write, "");
                Del(NameWs);
            }
            if (InputS2 == "#OPENDATA-KEYTEST")
            {
                But = true;
                Cln();
                DEFU();
            }
			if (InputS2.Contains(dis))
            {
                string img = InputS2.Replace(dis, "");
                Rphot(img);
            }
        }
        else
        {
            Console.WriteLine("Use Buttons.");

            var Buts = System.Console.ReadKey(intercept: true);
            int[] Keys = { Escape, T, C, S };
            if (Keys.Contains(Buts))
            {
                if (Buts.Key == System.ConsoleKey.Escape)
                {
                    //NotIm();
                    Sys.Power.Shutdown();
                }
                if (Buts.Key == System.ConsoleKey.T)
                {
                    //NotIm();
                    Time();
                }
                if (Buts.Key == System.ConsoleKey.C)
                {
                    //NotIm();
                    Clock();
                }
                if (Buts.Key == System.ConsoleKey.S)
                {
                    //NotIm();
                    Skado();
                }
            }
            else
            {
                NotIm();
            }
        }
    }
    public static void Logo()
    {
        Console.WriteLine(@" _____   ___   ___   __  __    ___    ___
|_   _| | __| | _ \ |  \/  |  / _ \  / __|
  | |   | _|  |   / | |\/| | | (_) | \__ \
  |_|   |___| |_|_\ |_|  |_|  \___/  |___/
        ");
        Console.WriteLine("\nTermos: Os Build 2.1");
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
           .---.
           |#  |
           |   |
       .---'   |
       | #     |
       '-------'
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

        bool run = true;
        while (run)
        {
            string SC2 = DateTime.Now.Second.ToString();
            if (SC != SC2)
            {
                Console.Clear();
                HC = DateTime.Now.Hour.ToString();
                MC = DateTime.Now.Minute.ToString().PadLeft(2);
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
        Console.WriteLine("\n#Clear: Removes current Output");

        Console.WriteLine("\n\n#Time: Says Time");
        Console.WriteLine("\n#Clock: Clock");
        Console.WriteLine("\n#Day: The Date.");

        Console.WriteLine("\n\n#Create [File Name]: Makes a new file");
        Console.WriteLine("\n#Read [File Name]: Reads File");
        Console.WriteLine("\n#Del [File Name]: Deletes a File");

        Console.WriteLine("\n\n#History: Shows Command History");
        Console.WriteLine("\n#Rem-His: Removes Command History");

        //Console.WriteLine("\n\n#Reboot: Reboots");
        Console.WriteLine("\n#PowerOff: Turns off");
    }
    public static void Skado()
    {
        Console.WriteLine("\n#Skado\n");
    }
    public static void Makethefile(string fm)
    {
        if (Directory.Exists(@"0:\"))
        {
            File.Create(@"0:\" + fm).Close();
        }
        else
        {
            Console.WriteLine("Invalid File.");
        }
    }
    public static void Read(string mf)
    {
        if (Directory.Exists(@"0:\"))
        {
            if (File.Exists(mf))
            {
                string fileR = @"0:\" + mf;
                string rtxt = File.ReadAllText(fileR);
                Console.WriteLine(rtxt);
            }
            else
            {
                Console.WriteLine(@"Invalid File Address.");
            }
        }
        else
        {
            Console.WriteLine(@"Invalid File Address. Are you using 0:\");
        }
    }
    public static void ChangeTC(string colourT)
    {
        string ColTT = Color.FromName(colourT);
        Console.ForegroundColor = ConsoleColor.ColTTT;
    }
    /*
    public static void ChangeBC(string colourb)
    {
        Console.BackgroundColor = ConsoleColor.colourb;
    }*/
    public static void Del(string df)
    {
        string fileD = @"0:\" + df;
        if (Directory.Exists(@"0:\"))
        {
            if (File.Exists(fileD))
            {
                File.Delete(fileD);
            }
        }
        else
        {
            Console.WriteLine("Invaild File.");
        }
    }
    public static void CallGData()
    {
        var numtims = 0;
        Console.Clear();
        bool StartG = true;
        while (StartG)
        {
            numtims = numtims + 1;
            Console.WriteLine("\n────────────────────────────────────────");
            if (numtims >= 256)
            {
                Console.Clear();
                StartG = false;
                break;
                //Console.WriteLine(@"
                //  - ()-
                // /  |  \
                //    /\");
            }
        }
        while (!StartG)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"Termos will now do nothing at all. :)");
            Console.WriteLine("\n\nTermos Crashed Error Code 1");
        }
    }
    public static void log(string loP)
    {
        if (Directory.Exists(@"0:\"))
        {
            string AddLog = "\n" + loP;
            string LogFile = @"0:\" + "Log.RSave";

            if (File.Exists(LogFile))
            {
                File.AppendAllText(LogFile, AddLog);
            }

            else
            {
                File.Create(@"0:\" + "Log.RSave").Close();
                File.WriteAllText(LogFile, AddLog);
            }
        }
    }
    public static void HiLog()
    {
        if (Directory.Exists(@"0:\"))
        {
            string LogFilea = @"0:\" + "Log.RSave";
            if (File.Exists(LogFilea))
            {
                string rsave = File.ReadAllText(LogFilea);
                Console.WriteLine(rsave);
            }
            else
            {
                Console.WriteLine(@"Invalid file Address.");
            }
        }
        else
        {
            Console.WriteLine(@"Invalid History(idk) Address. Are you using 0:\");
        }
    }
    public static void Clears()
    {
        Console.Clear();
        Logo();
    }
    public static void ClearHistory()
    {
        if (Directory.Exists(@"0:\"))
        {
            string LogFileC = @"0:\" + "Log.RSave";
            File.WriteAllText(LogFileC, "");
        }
    }
    public static void Date()
    {
        string D = DateTime.Now.Day.ToString();
        string Ms = DateTime.Now.Month.ToString();
        string Y = DateTime.Now.Year.ToString();

        string Dates = D + "." + Ms + "." + Y;

        Console.WriteLine(Dates);
    }
    public static void Add(string Fils)
    {
        if (Directory.Exists(@"0:\"))
        {
            string fileW = @"0:\" + Fils;
            if (File.Exists(fileW))
            {
                File.Delete(fileW);
            }
        }
        else
        {
            Console.WriteLine("Invaild File.");
        }
    }
    public static void StartBoot()
    {
        int[] BoN = { 245, 345, 280, 245 };
        foreach (int note in BoN)
        {
            PCSpeaker.Beep(note, 250);
        }
    }
    public static void DEFU()
    {
        int[] DEFUS = { 100, 280 };
        foreach (int note in DEFUS)
        {
            PCSpeaker.Beep(note, 250);
        }
    }
    public enum WiiRB
    {
        None,
        Plus //Logo stuff 
    }
    public static void NotIm()
    {
        while (true)
        {
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(@"Termos will now do nothing at all. :)");
            Console.WriteLine("\n\nTermos Crashed Error Code 2");
        }
    }
    public static void Cln()
    {
        Console.Clear();
    }
	public static void Rphot(string im)
    {
        if (Directory.Exists(@"0:\"))
        {
            string fileRR = @"0:\" + im;
            if (File.Exists(fileRR))
            {
               foreach(string line in File.ReadLines(fileRR))
			   {
				   string ClA = line.Replace("-", "▐▌");
				   string CLAA = ClA.Replace("|", "[]");
				   Console.WriteLine(CLAA);
			   }

            }
        }
        else
        {
            Console.WriteLine("Invaild File.");
        }
    }
}
////Up arrow
//Writing Files How am I ment to do it #Write [Filename] "[Text]" I don'think that will wotk
//Scrolling Up

//Kodanjf1313
