namespace System.Resources;

[AttributeUsage(AttributeTargets::Assembly (1), AllowMultiple = False)]
[Token(Token = "0x200048D")]
public sealed class SatelliteContractVersionAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4001211")]
	private readonly string <Version>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x11DEAEC", Offset = "0x11DEAEC", Length = "0x74")]
	[Token(Token = "0x60020D9")]
	public SatelliteContractVersionAttribute(string version) { }

}

