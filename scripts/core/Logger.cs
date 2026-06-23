using Godot;
using System;

namespace Game.Core{

	public static class GameLogger
	{
		public static void Log(LogLevel level, params object[] message)
		{
			var dateTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
			var callingMethod = new System.Diagnostics.StackTrace().GetFrame(2).GetMethod();
			string logMessage = $"[{dateTime}] [{level}] [{callingMethod.DeclaringType.FullName}.{callingMethod.Name}]";

			string color = "CYAN";

			switch(level){
				case LogLevel.DEBUG:
					color = "WHITE";
					break;
				case LogLevel.INFO:
					color = "CYAN";
					break;
				case LogLevel.WARNING:
					color = "YELLOW";
					break;
				case LogLevel.ERROR:
					color = "RED";
					break;
			}

			GD.PrintRich([$"[color={color}]{logMessage} [/color]", string.Join(" ", message)]);

		}

		public static void Debug(params object[] message)
		{
			Log(LogLevel.DEBUG, message);
		}

		public static void Info(params object[] message)
		{
		   Log(LogLevel.INFO, message);
		}

		public static void Warning(params object[] message)
		{
			Log(LogLevel.WARNING, message);
		}

		public static void Error(params object[] message)
		{
			Log(LogLevel.ERROR, message);
		}
	}
	
}
