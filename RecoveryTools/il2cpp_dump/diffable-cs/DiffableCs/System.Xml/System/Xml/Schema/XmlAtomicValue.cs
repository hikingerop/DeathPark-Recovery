namespace System.Xml.Schema;

[Token(Token = "0x20001F4")]
public sealed class XmlAtomicValue : XPathItem, ICloneable
{
	[Token(Token = "0x20001F6")]
	private class NamespacePrefixForQName : IXmlNamespaceResolver
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000AC7")]
		public string prefix; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000AC8")]
		public string ns; //Field offset: 0x18

		[Address(RVA = "0x15B28EC", Offset = "0x15B28EC", Length = "0x2C")]
		[Token(Token = "0x60013FD")]
		public NamespacePrefixForQName(string prefix, string ns) { }

		[Address(RVA = "0x15B3578", Offset = "0x15B3578", Length = "0xA4")]
		[Token(Token = "0x6001400")]
		public override IDictionary<String, String> GetNamespacesInScope(XmlNamespaceScope scope) { }

		[Address(RVA = "0x15B3518", Offset = "0x15B3518", Length = "0x34")]
		[Token(Token = "0x60013FE")]
		public override string LookupNamespace(string prefix) { }

		[Address(RVA = "0x15B354C", Offset = "0x15B354C", Length = "0x2C")]
		[Token(Token = "0x60013FF")]
		public override string LookupPrefix(string namespaceName) { }

	}

	[Token(Token = "0x20001F5")]
	private struct Union
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AC2")]
		public bool boolVal; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AC3")]
		public double dblVal; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AC4")]
		public long i64Val; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AC5")]
		public int i32Val; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000AC6")]
		public DateTime dtVal; //Field offset: 0x0

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000ABD")]
	private XmlSchemaType xmlType; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000ABE")]
	private object objVal; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000ABF")]
	private TypeCode clrType; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000AC0")]
	private Union unionVal; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000AC1")]
	private NamespacePrefixForQName nsPrefix; //Field offset: 0x30

	[Token(Token = "0x1700053C")]
	public virtual object TypedValue
	{
		[Address(RVA = "0x15B2BD4", Offset = "0x15B2BD4", Length = "0x1C8")]
		[Token(Token = "0x60013F3")]
		 get { } //Length: 456
	}

	[Token(Token = "0x17000542")]
	public virtual string Value
	{
		[Address(RVA = "0x15B3414", Offset = "0x15B3414", Length = "0xF8")]
		[Token(Token = "0x60013FA")]
		 get { } //Length: 248
	}

	[Token(Token = "0x1700053D")]
	public virtual bool ValueAsBoolean
	{
		[Address(RVA = "0x15B2D9C", Offset = "0x15B2D9C", Length = "0xD0")]
		[Token(Token = "0x60013F4")]
		 get { } //Length: 208
	}

	[Token(Token = "0x1700053E")]
	public virtual DateTime ValueAsDateTime
	{
		[Address(RVA = "0x15B2E6C", Offset = "0x15B2E6C", Length = "0xE4")]
		[Token(Token = "0x60013F5")]
		 get { } //Length: 228
	}

	[Token(Token = "0x1700053F")]
	public virtual double ValueAsDouble
	{
		[Address(RVA = "0x15B2F50", Offset = "0x15B2F50", Length = "0xE0")]
		[Token(Token = "0x60013F6")]
		 get { } //Length: 224
	}

	[Token(Token = "0x17000540")]
	public virtual int ValueAsInt
	{
		[Address(RVA = "0x15B3030", Offset = "0x15B3030", Length = "0xD8")]
		[Token(Token = "0x60013F7")]
		 get { } //Length: 216
	}

	[Token(Token = "0x17000541")]
	public virtual long ValueAsLong
	{
		[Address(RVA = "0x15B3108", Offset = "0x15B3108", Length = "0xE4")]
		[Token(Token = "0x60013F8")]
		 get { } //Length: 228
	}

	[Token(Token = "0x1700053B")]
	public virtual Type ValueType
	{
		[Address(RVA = "0x15B2BAC", Offset = "0x15B2BAC", Length = "0x28")]
		[Token(Token = "0x60013F2")]
		 get { } //Length: 40
	}

	[Token(Token = "0x1700053A")]
	public virtual XmlSchemaType XmlType
	{
		[Address(RVA = "0x15B2BA4", Offset = "0x15B2BA4", Length = "0x8")]
		[Token(Token = "0x60013F1")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x15B2344", Offset = "0x15B2344", Length = "0x88")]
	[Token(Token = "0x60013E7")]
	internal XmlAtomicValue(XmlSchemaType xmlType, bool value) { }

	[Address(RVA = "0x15B2918", Offset = "0x15B2918", Length = "0x9C")]
	[Token(Token = "0x60013EE")]
	internal XmlAtomicValue(XmlSchemaType xmlType, object value) { }

	[Address(RVA = "0x15B2680", Offset = "0x15B2680", Length = "0x1AC")]
	[Token(Token = "0x60013ED")]
	internal XmlAtomicValue(XmlSchemaType xmlType, string value, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15B25E4", Offset = "0x15B25E4", Length = "0x9C")]
	[Token(Token = "0x60013EC")]
	internal XmlAtomicValue(XmlSchemaType xmlType, string value) { }

	[Address(RVA = "0x15B29B4", Offset = "0x15B29B4", Length = "0x1EC")]
	[Token(Token = "0x60013EF")]
	internal XmlAtomicValue(XmlSchemaType xmlType, object value, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15B24DC", Offset = "0x15B24DC", Length = "0x84")]
	[Token(Token = "0x60013EA")]
	internal XmlAtomicValue(XmlSchemaType xmlType, int value) { }

	[Address(RVA = "0x15B2450", Offset = "0x15B2450", Length = "0x8C")]
	[Token(Token = "0x60013E9")]
	internal XmlAtomicValue(XmlSchemaType xmlType, double value) { }

	[Address(RVA = "0x15B23CC", Offset = "0x15B23CC", Length = "0x84")]
	[Token(Token = "0x60013E8")]
	internal XmlAtomicValue(XmlSchemaType xmlType, DateTime value) { }

	[Address(RVA = "0x15B2560", Offset = "0x15B2560", Length = "0x84")]
	[Token(Token = "0x60013EB")]
	internal XmlAtomicValue(XmlSchemaType xmlType, long value) { }

	[Address(RVA = "0x15B2BD4", Offset = "0x15B2BD4", Length = "0x1C8")]
	[Token(Token = "0x60013F3")]
	public virtual object get_TypedValue() { }

	[Address(RVA = "0x15B3414", Offset = "0x15B3414", Length = "0xF8")]
	[Token(Token = "0x60013FA")]
	public virtual string get_Value() { }

	[Address(RVA = "0x15B2D9C", Offset = "0x15B2D9C", Length = "0xD0")]
	[Token(Token = "0x60013F4")]
	public virtual bool get_ValueAsBoolean() { }

	[Address(RVA = "0x15B2E6C", Offset = "0x15B2E6C", Length = "0xE4")]
	[Token(Token = "0x60013F5")]
	public virtual DateTime get_ValueAsDateTime() { }

	[Address(RVA = "0x15B2F50", Offset = "0x15B2F50", Length = "0xE0")]
	[Token(Token = "0x60013F6")]
	public virtual double get_ValueAsDouble() { }

	[Address(RVA = "0x15B3030", Offset = "0x15B3030", Length = "0xD8")]
	[Token(Token = "0x60013F7")]
	public virtual int get_ValueAsInt() { }

	[Address(RVA = "0x15B3108", Offset = "0x15B3108", Length = "0xE4")]
	[Token(Token = "0x60013F8")]
	public virtual long get_ValueAsLong() { }

	[Address(RVA = "0x15B2BAC", Offset = "0x15B2BAC", Length = "0x28")]
	[Token(Token = "0x60013F2")]
	public virtual Type get_ValueType() { }

	[Address(RVA = "0x15B2BA4", Offset = "0x15B2BA4", Length = "0x8")]
	[Token(Token = "0x60013F1")]
	public virtual XmlSchemaType get_XmlType() { }

	[Address(RVA = "0x15B282C", Offset = "0x15B282C", Length = "0xC0")]
	[Token(Token = "0x60013FC")]
	private string GetPrefixFromQName(string value) { }

	[Address(RVA = "0x15B2BA0", Offset = "0x15B2BA0", Length = "0x4")]
	[Token(Token = "0x60013F0")]
	private override object System.ICloneable.Clone() { }

	[Address(RVA = "0x15B350C", Offset = "0x15B350C", Length = "0xC")]
	[Token(Token = "0x60013FB")]
	public virtual string ToString() { }

	[Address(RVA = "0x15B31EC", Offset = "0x15B31EC", Length = "0x228")]
	[Token(Token = "0x60013F9")]
	public virtual object ValueAs(Type type, IXmlNamespaceResolver nsResolver) { }

}

