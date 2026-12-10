using System;
using Sys = Cosmos.Kernel.System;
using Cosmos.HAL;

namespace Termos;

/// <summary>
/// Main kernel class - inherits from Cosmos.Kernel.System.Kernel.
/// </summary>
public class Kernel : Sys.Kernel
{
    protected override void BeforeRun()
    {
        Logo();
    }

    protected override void Run()
    {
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
			Environment.Exit(0);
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
        string H = RTC.Hour.ToString();
        string M = RTC.Minute.ToString();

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

}
