namespace System.Diagnostics.CodeAnalysis;

[AttributeUsage(AttributeTargets::Parameter (2048), AllowMultiple = False)]
[Token(Token = "0x2000007")]
internal sealed class NotNullWhenAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000003")]
	private readonly bool <ReturnValue>k__BackingField; //Field offset: 0x10

	[Address(RVA = "0x131B654", Offset = "0x131B654", Length = "0x28")]
	[Token(Token = "0x6000007")]
	public NotNullWhenAttribute(bool returnValue) { }

}

