namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x200016C")]
public sealed class RefreshPropertiesAttribute : Attribute
{
	[Token(Token = "0x400058F")]
	public static readonly RefreshPropertiesAttribute All; //Field offset: 0x0
	[Token(Token = "0x4000590")]
	public static readonly RefreshPropertiesAttribute Repaint; //Field offset: 0x8
	[Token(Token = "0x4000591")]
	public static readonly RefreshPropertiesAttribute Default; //Field offset: 0x10
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000592")]
	private RefreshProperties refresh; //Field offset: 0x10

	[Token(Token = "0x170001BC")]
	public RefreshProperties RefreshProperties
	{
		[Address(RVA = "0x17413FC", Offset = "0x17413FC", Length = "0x8")]
		[Token(Token = "0x60008EC")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x17414E4", Offset = "0x17414E4", Length = "0xAC")]
	[Token(Token = "0x60008F0")]
	private static RefreshPropertiesAttribute() { }

	[Address(RVA = "0x17413D4", Offset = "0x17413D4", Length = "0x28")]
	[Token(Token = "0x60008EB")]
	public RefreshPropertiesAttribute(RefreshProperties refresh) { }

	[Address(RVA = "0x1741404", Offset = "0x1741404", Length = "0x70")]
	[Token(Token = "0x60008ED")]
	public virtual bool Equals(object value) { }

	[Address(RVA = "0x17413FC", Offset = "0x17413FC", Length = "0x8")]
	[Token(Token = "0x60008EC")]
	public RefreshProperties get_RefreshProperties() { }

	[Address(RVA = "0x1741474", Offset = "0x1741474", Length = "0x8")]
	[Token(Token = "0x60008EE")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x174147C", Offset = "0x174147C", Length = "0x68")]
	[Token(Token = "0x60008EF")]
	public virtual bool IsDefaultAttribute() { }

}

