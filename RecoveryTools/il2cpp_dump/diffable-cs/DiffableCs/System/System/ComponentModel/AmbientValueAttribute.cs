namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x2000107")]
public sealed class AmbientValueAttribute : Attribute
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004B7")]
	private readonly object <Value>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700013F")]
	public object Value
	{
		[Address(RVA = "0x17138AC", Offset = "0x17138AC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000646")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17138AC", Offset = "0x17138AC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000646")]
	public object get_Value() { }

}

