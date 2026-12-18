namespace System.ComponentModel;

[AttributeUsage(AttributeTargets::All (32767))]
[Token(Token = "0x200011D")]
public class ToolboxItemAttribute : Attribute
{
	[Token(Token = "0x40004D5")]
	public static readonly ToolboxItemAttribute Default; //Field offset: 0x0
	[Token(Token = "0x40004D6")]
	public static readonly ToolboxItemAttribute None; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40004D4")]
	private string _toolboxItemTypeName; //Field offset: 0x10

	[Token(Token = "0x17000153")]
	public string ToolboxItemTypeName
	{
		[Address(RVA = "0x171CB20", Offset = "0x171CB20", Length = "0x24")]
		[Token(Token = "0x60006B2")]
		 get { } //Length: 36
	}

	[Address(RVA = "0x171CC38", Offset = "0x171CC38", Length = "0xB4")]
	[Token(Token = "0x60006B5")]
	private static ToolboxItemAttribute() { }

	[Address(RVA = "0x171CA38", Offset = "0x171CA38", Length = "0x5C")]
	[Token(Token = "0x60006B0")]
	public ToolboxItemAttribute(bool defaultType) { }

	[Address(RVA = "0x171CA94", Offset = "0x171CA94", Length = "0x8C")]
	[Token(Token = "0x60006B1")]
	public ToolboxItemAttribute(string toolboxItemTypeName) { }

	[Address(RVA = "0x171CB44", Offset = "0x171CB44", Length = "0xD0")]
	[Token(Token = "0x60006B3")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x171CB20", Offset = "0x171CB20", Length = "0x24")]
	[Token(Token = "0x60006B2")]
	public string get_ToolboxItemTypeName() { }

	[Address(RVA = "0x171CC14", Offset = "0x171CC14", Length = "0x24")]
	[Token(Token = "0x60006B4")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x171C9D0", Offset = "0x171C9D0", Length = "0x68")]
	[Token(Token = "0x60006AF")]
	public virtual bool IsDefaultAttribute() { }

}

