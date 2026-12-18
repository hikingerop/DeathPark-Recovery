namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x2000106")]
public sealed class ReadOnlyAttribute : Attribute
{
	[Token(Token = "0x40004B3")]
	public static readonly ReadOnlyAttribute Yes; //Field offset: 0x0
	[Token(Token = "0x40004B4")]
	public static readonly ReadOnlyAttribute No; //Field offset: 0x8
	[Token(Token = "0x40004B5")]
	public static readonly ReadOnlyAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004B6")]
	private readonly bool <IsReadOnly>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x1700013E")]
	public bool IsReadOnly
	{
		[Address(RVA = "0x17135F0", Offset = "0x17135F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000641")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1713824", Offset = "0x1713824", Length = "0x88")]
	[Token(Token = "0x6000645")]
	private static ReadOnlyAttribute() { }

	[Address(RVA = "0x17135C8", Offset = "0x17135C8", Length = "0x28")]
	[Token(Token = "0x6000640")]
	public ReadOnlyAttribute(bool isReadOnly) { }

	[Address(RVA = "0x17135F8", Offset = "0x17135F8", Length = "0x1A4")]
	[Token(Token = "0x6000642")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x17135F0", Offset = "0x17135F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000641")]
	public bool get_IsReadOnly() { }

	[Address(RVA = "0x171379C", Offset = "0x171379C", Length = "0x8")]
	[Token(Token = "0x6000643")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x17137A4", Offset = "0x17137A4", Length = "0x80")]
	[Token(Token = "0x6000644")]
	public virtual bool IsDefaultAttribute() { }

}

