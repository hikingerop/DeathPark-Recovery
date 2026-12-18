namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000034")]
internal class CoreMetrics
{
	[CompilerGenerated]
	[Token(Token = "0x400003F")]
	private static CoreMetrics <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000040")]
	private readonly IDictionary<Type, IMetrics> <AllPackageMetrics>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000017")]
	public internal static CoreMetrics Instance
	{
		[Address(RVA = "0x199FE60", Offset = "0x199FE60", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600007F")]
		 get { } //Length: 72
		[Address(RVA = "0x199FEA8", Offset = "0x199FEA8", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000080")]
		internal set { } //Length: 76
	}

	[Address(RVA = "0x199FEF4", Offset = "0x199FEF4", Length = "0x7C")]
	[Token(Token = "0x6000081")]
	public CoreMetrics() { }

	[Address(RVA = "0x199FE60", Offset = "0x199FE60", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600007F")]
	public static CoreMetrics get_Instance() { }

	[Address(RVA = "0x199FEA8", Offset = "0x199FEA8", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000080")]
	internal static void set_Instance(CoreMetrics value) { }

}

