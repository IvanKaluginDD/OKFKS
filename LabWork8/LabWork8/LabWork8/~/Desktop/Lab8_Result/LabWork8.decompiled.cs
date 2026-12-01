using System;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;

[assembly: CompilationRelaxations(8)]
[assembly: RuntimeCompatibility(WrapNonExceptionThrows = true)]
[assembly: Debuggable(DebuggableAttribute.DebuggingModes.IgnoreSymbolStoreSequencePoints)]
[assembly: TargetFramework(".NETCoreApp,Version=v9.0", FrameworkDisplayName = ".NET 9.0")]
[assembly: AssemblyCompany("LabWork8")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyFileVersion("1.0.0.0")]
[assembly: AssemblyInformationalVersion("1.0.0")]
[assembly: AssemblyProduct("LabWork8")]
[assembly: AssemblyTitle("LabWork8")]
[assembly: AssemblyVersion("1.0.0.0")]
[module: RefSafetyRules(11)]
namespace A;

internal class A
{
	private static readonly string m_A = "MySuperSecretPassword123";

	private static void A(string[] P_0)
	{
		Console.Write("Введите пароль: ");
		if (Console.ReadLine() == global::A.A.m_A)
		{
			Console.WriteLine("ACCESS_GRANTED");
		}
		else
		{
			Console.WriteLine("ACCESS_DENIED");
		}
		a.A();
	}
}
public class a
{
	public static void A()
	{
		Console.WriteLine("Hidden Data");
	}
}
