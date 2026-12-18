namespace Unity.Services.Core.Internal;

[Token(Token = "0x2000033")]
internal class CoreDiagnostics
{
	[CompilerGenerated]
	[Token(Token = "0x400003C")]
	private static CoreDiagnostics <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400003D")]
	private readonly IDictionary<String, String> <CoreTags>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400003E")]
	private IDiagnosticsComponentProvider <DiagnosticsComponentProvider>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000016")]
	internal IDiagnosticsComponentProvider DiagnosticsComponentProvider
	{
		[Address(RVA = "0x199FDDC", Offset = "0x199FDDC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600007D")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x17000015")]
	public internal static CoreDiagnostics Instance
	{
		[Address(RVA = "0x199FD48", Offset = "0x199FD48", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x600007B")]
		 get { } //Length: 72
		[Address(RVA = "0x199FD90", Offset = "0x199FD90", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x600007C")]
		internal set { } //Length: 76
	}

	[Address(RVA = "0x199FDE4", Offset = "0x199FDE4", Length = "0x7C")]
	[Token(Token = "0x600007E")]
	public CoreDiagnostics() { }

	[Address(RVA = "0x199FD48", Offset = "0x199FD48", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x600007B")]
	public static CoreDiagnostics get_Instance() { }

	[Address(RVA = "0x199FDDC", Offset = "0x199FDDC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600007D")]
	internal void set_DiagnosticsComponentProvider(IDiagnosticsComponentProvider value) { }

	[Address(RVA = "0x199FD90", Offset = "0x199FD90", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x600007C")]
	internal static void set_Instance(CoreDiagnostics value) { }

}

