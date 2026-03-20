using Sandbox;
using System.Diagnostics;

namespace DiagnosticsDebug
{
	public class Logging
	{
		[System.Diagnostics.Conditional( "DEBUG" )]
		public static void Test()
		{
			Log.Info( "Debug log in debug mode" );
		}

		public static void Test2()
		{
			Log.Info( "Debug log in debug mode 2" );
		}
	}
}
