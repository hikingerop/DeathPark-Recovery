namespace System.Runtime.ConstrainedExecution;

[AttributeUsage(1133, Inherited = False)]
[Token(Token = "0x2000441")]
public sealed class ReliabilityContractAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40011A2")]
	private readonly Consistency <ConsistencyGuarantee>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x40011A3")]
	private readonly Cer <Cer>k__BackingField; //Field offset: 0x14

	[Address(RVA = "0x11DA2B8", Offset = "0x11DA2B8", Length = "0x2C")]
	[Token(Token = "0x6001FF4")]
	public ReliabilityContractAttribute(Consistency consistencyGuarantee, Cer cer) { }

}

