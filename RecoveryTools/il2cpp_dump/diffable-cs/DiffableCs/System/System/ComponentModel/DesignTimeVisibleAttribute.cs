namespace System.ComponentModel;

[AttributeUsage(1028)]
[Token(Token = "0x200011E")]
public sealed class DesignTimeVisibleAttribute : Attribute
{
	[Token(Token = "0x40004D8")]
	public static readonly DesignTimeVisibleAttribute Yes; //Field offset: 0x0
	[Token(Token = "0x40004D9")]
	public static readonly DesignTimeVisibleAttribute No; //Field offset: 0x8
	[Token(Token = "0x40004DA")]
	public static readonly DesignTimeVisibleAttribute Default; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004D7")]
	private readonly bool <Visible>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000154")]
	public bool Visible
	{
		[Address(RVA = "0x171CD14", Offset = "0x171CD14", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60006B7")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x171CEB0", Offset = "0x171CEB0", Length = "0x8C")]
	[Token(Token = "0x60006BB")]
	private static DesignTimeVisibleAttribute() { }

	[Address(RVA = "0x171CCEC", Offset = "0x171CCEC", Length = "0x28")]
	[Token(Token = "0x60006B6")]
	public DesignTimeVisibleAttribute(bool visible) { }

	[Address(RVA = "0x171CD1C", Offset = "0x171CD1C", Length = "0x8C")]
	[Token(Token = "0x60006B8")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x171CD14", Offset = "0x171CD14", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60006B7")]
	public bool get_Visible() { }

	[Address(RVA = "0x171CDA8", Offset = "0x171CDA8", Length = "0x88")]
	[Token(Token = "0x60006B9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x171CE30", Offset = "0x171CE30", Length = "0x80")]
	[Token(Token = "0x60006BA")]
	public virtual bool IsDefaultAttribute() { }

}

