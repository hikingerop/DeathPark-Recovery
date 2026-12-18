namespace Unity.Services.Core.Telemetry.Internal;

[Token(Token = "0x2000003")]
internal class DiagnosticsFactory : IDiagnosticsFactory, IServiceComponent
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000002")]
	private readonly IReadOnlyDictionary<String, String> <CommonTags>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x19A4604", Offset = "0x19A4604", Length = "0x7C")]
	[Token(Token = "0x6000004")]
	public DiagnosticsFactory() { }

	[Address(RVA = "0x19A45B4", Offset = "0x19A45B4", Length = "0x50")]
	[Token(Token = "0x6000003")]
	public override IDiagnostics Create(string packageName) { }

}

