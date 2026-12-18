namespace Unity.Burst;

[Token(Token = "0x2000006")]
public static class BurstRuntime
{
	[Token(Token = "0x2000007")]
	public class PreserveAttribute : Attribute
	{

		[Address(RVA = "0x17A4908", Offset = "0x17A4908", Length = "0x8")]
		[Token(Token = "0x6000011")]
		public PreserveAttribute() { }

	}


	[Address(RVA = "0x17A48F0", Offset = "0x17A48F0", Length = "0x18")]
	[Preserve]
	[Token(Token = "0x6000010")]
	internal static void Log(Byte* message, int logType, Byte* fileName, int lineNumber) { }

	[Address(RVA = "0x17A47F8", Offset = "0x17A47F8", Length = "0xF8")]
	[Preserve]
	[Token(Token = "0x600000F")]
	internal static void PreventRequiredAttributeStrip() { }

	[Address(RVA = "0x17A47E0", Offset = "0x17A47E0", Length = "0x18")]
	[Preserve]
	[Token(Token = "0x600000E")]
	internal static void RuntimeLog(Byte* message, int logType, Byte* fileName, int lineNumber) { }

}

