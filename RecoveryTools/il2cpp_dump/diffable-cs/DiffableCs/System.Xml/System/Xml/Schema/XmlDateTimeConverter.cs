namespace System.Xml.Schema;

[Token(Token = "0x2000258")]
internal class XmlDateTimeConverter : XmlBaseConverter
{

	[Address(RVA = "0x15DB678", Offset = "0x15DB678", Length = "0x68")]
	[Token(Token = "0x6001809")]
	protected XmlDateTimeConverter(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15DC830", Offset = "0x15DC830", Length = "0x37C")]
	[Token(Token = "0x6001814")]
	public virtual object ChangeType(DateTime value, Type destinationType) { }

	[Address(RVA = "0x15DCBAC", Offset = "0x15DCBAC", Length = "0x384")]
	[Token(Token = "0x6001815")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DCF30", Offset = "0x15DCF30", Length = "0x708")]
	[Token(Token = "0x6001816")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15DB6E0", Offset = "0x15DB6E0", Length = "0x58")]
	[Token(Token = "0x600180A")]
	public static XmlValueConverter Create(XmlSchemaType schemaType) { }

	[Address(RVA = "0x15DB738", Offset = "0x15DB738", Length = "0x68")]
	[Token(Token = "0x600180B")]
	public virtual DateTime ToDateTime(DateTimeOffset value) { }

	[Address(RVA = "0x15DB7A0", Offset = "0x15DB7A0", Length = "0x1B8")]
	[Token(Token = "0x600180C")]
	public virtual DateTime ToDateTime(string value) { }

	[Address(RVA = "0x15DB958", Offset = "0x15DB958", Length = "0x344")]
	[Token(Token = "0x600180D")]
	public virtual DateTime ToDateTime(object value) { }

	[Address(RVA = "0x15DBC9C", Offset = "0x15DBC9C", Length = "0x28")]
	[Token(Token = "0x600180E")]
	public virtual DateTimeOffset ToDateTimeOffset(DateTime value) { }

	[Address(RVA = "0x15DBCC4", Offset = "0x15DBCC4", Length = "0x1B8")]
	[Token(Token = "0x600180F")]
	public virtual DateTimeOffset ToDateTimeOffset(string value) { }

	[Address(RVA = "0x15DBE7C", Offset = "0x15DBE7C", Length = "0x34C")]
	[Token(Token = "0x6001810")]
	public virtual DateTimeOffset ToDateTimeOffset(object value) { }

	[Address(RVA = "0x15DC1C8", Offset = "0x15DC1C8", Length = "0x190")]
	[Token(Token = "0x6001811")]
	public virtual string ToString(DateTime value) { }

	[Address(RVA = "0x15DC358", Offset = "0x15DC358", Length = "0x1B4")]
	[Token(Token = "0x6001812")]
	public virtual string ToString(DateTimeOffset value) { }

	[Address(RVA = "0x15DC50C", Offset = "0x15DC50C", Length = "0x324")]
	[Token(Token = "0x6001813")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

}

