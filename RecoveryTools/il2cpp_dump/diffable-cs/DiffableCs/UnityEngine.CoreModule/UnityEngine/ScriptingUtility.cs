namespace UnityEngine;

[Token(Token = "0x2000188")]
internal class ScriptingUtility
{
	[Token(Token = "0x2000189")]
	private struct TestClass
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005F0")]
		public int value; //Field offset: 0x0

	}


	[Address(RVA = "0x1A34F50", Offset = "0x1A34F50", Length = "0x8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000AC9")]
	private static bool IsManagedCodeWorking() { }

	[Address(RVA = "0x1A34F58", Offset = "0x1A34F58", Length = "0x4")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000ACA")]
	private static void SetupCallbacks(IntPtr p) { }

}

