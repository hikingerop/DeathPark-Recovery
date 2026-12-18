namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x2000151")]
public class CategoryAttribute : Attribute
{
	[Token(Token = "0x4000527")]
	private static CategoryAttribute defAttr; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000528")]
	private bool localized; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000529")]
	private string categoryValue; //Field offset: 0x18

	[Token(Token = "0x17000197")]
	public string Category
	{
		[Address(RVA = "0x1727C7C", Offset = "0x1727C7C", Length = "0x40")]
		[Token(Token = "0x60007F1")]
		 get { } //Length: 64
	}

	[Token(Token = "0x17000196")]
	public static CategoryAttribute Default
	{
		[Address(RVA = "0x1727B74", Offset = "0x1727B74", Length = "0x84")]
		[Token(Token = "0x60007EE")]
		 get { } //Length: 132
	}

	[Address(RVA = "0x1727BF8", Offset = "0x1727BF8", Length = "0x58")]
	[Token(Token = "0x60007EF")]
	public CategoryAttribute() { }

	[Address(RVA = "0x1727C50", Offset = "0x1727C50", Length = "0x2C")]
	[Token(Token = "0x60007F0")]
	public CategoryAttribute(string category) { }

	[Address(RVA = "0x1727CBC", Offset = "0x1727CBC", Length = "0x134")]
	[Token(Token = "0x60007F2")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1727C7C", Offset = "0x1727C7C", Length = "0x40")]
	[Token(Token = "0x60007F1")]
	public string get_Category() { }

	[Address(RVA = "0x1727B74", Offset = "0x1727B74", Length = "0x84")]
	[Token(Token = "0x60007EE")]
	public static CategoryAttribute get_Default() { }

	[Address(RVA = "0x1727DF0", Offset = "0x1727DF0", Length = "0x50")]
	[Token(Token = "0x60007F3")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1727E40", Offset = "0x1727E40", Length = "0x350")]
	[Token(Token = "0x60007F4")]
	protected override string GetLocalizedString(string value) { }

	[Address(RVA = "0x1728190", Offset = "0x1728190", Length = "0x94")]
	[Token(Token = "0x60007F5")]
	public virtual bool IsDefaultAttribute() { }

}

