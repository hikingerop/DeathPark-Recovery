namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000002")]
internal class Diagnostics : IDiagnostics
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000001")]
	private readonly IDictionary<String, String> <PackageTags>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x19A4538", Offset = "0x19A4538", Length = "0x7C")]
	[Token(Token = "0x6000002")]
	public Diagnostics() { }

	[Address(RVA = "0x19A4534", Offset = "0x19A4534", Length = "0x4")]
	[Token(Token = "0x6000001")]
	public override void SendDiagnostic(string name, string message, IDictionary<String, String> tags = null) { }

}

