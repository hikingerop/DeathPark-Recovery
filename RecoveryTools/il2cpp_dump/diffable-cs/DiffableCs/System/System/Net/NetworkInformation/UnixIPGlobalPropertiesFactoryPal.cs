namespace System.Net.NetworkInformation;

[Token(Token = "0x2000290")]
internal static class UnixIPGlobalPropertiesFactoryPal
{
	[CompilerGenerated]
	[Token(Token = "0x4000B0D")]
	private static readonly bool <PlatformNeedsLibCWorkaround>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x170003C1")]
	private static bool PlatformNeedsLibCWorkaround
	{
		[Address(RVA = "0x16C2308", Offset = "0x16C2308", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x60010D5")]
		private get { } //Length: 72
	}

	[Address(RVA = "0x16C1E24", Offset = "0x16C1E24", Length = "0xA0")]
	[Token(Token = "0x60010D6")]
	public static IPGlobalProperties Create() { }

	[Address(RVA = "0x16C2308", Offset = "0x16C2308", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x60010D5")]
	private static bool get_PlatformNeedsLibCWorkaround() { }

}

