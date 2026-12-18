namespace System.Linq.Expressions;

[Token(Token = "0x200008E")]
public sealed class LabelTarget
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000181")]
	private readonly string <Name>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000182")]
	private readonly Type <Type>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x1700009A")]
	public string Name
	{
		[Address(RVA = "0x13D6610", Offset = "0x13D6610", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600040B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700009B")]
	public Type Type
	{
		[Address(RVA = "0x13D6618", Offset = "0x13D6618", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600040C")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13D65E4", Offset = "0x13D65E4", Length = "0x2C")]
	[Token(Token = "0x600040A")]
	internal LabelTarget(Type type, string name) { }

	[Address(RVA = "0x13D6610", Offset = "0x13D6610", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600040B")]
	public string get_Name() { }

	[Address(RVA = "0x13D6618", Offset = "0x13D6618", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600040C")]
	public Type get_Type() { }

	[Address(RVA = "0x13D6620", Offset = "0x13D6620", Length = "0x58")]
	[Token(Token = "0x600040D")]
	public virtual string ToString() { }

}

