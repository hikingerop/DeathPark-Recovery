namespace System.Xml.Schema;

[Token(Token = "0x200025C")]
internal class XmlUntypedConverter : XmlListConverter
{
	[Token(Token = "0x4000CA2")]
	public static readonly XmlValueConverter Untyped; //Field offset: 0x0
	[Token(Token = "0x4000CA3")]
	public static readonly XmlValueConverter UntypedList; //Field offset: 0x8
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000CA1")]
	private bool allowListToList; //Field offset: 0x30

	[Address(RVA = "0x15E7170", Offset = "0x15E7170", Length = "0xA4")]
	[Token(Token = "0x6001853")]
	private static XmlUntypedConverter() { }

	[Address(RVA = "0x15E0BC4", Offset = "0x15E0BC4", Length = "0x90")]
	[Token(Token = "0x600182C")]
	protected XmlUntypedConverter() { }

	[Address(RVA = "0x15E0CBC", Offset = "0x15E0CBC", Length = "0xA0")]
	[Token(Token = "0x600182D")]
	protected XmlUntypedConverter(XmlUntypedConverter atomicConverter, bool allowListToList) { }

	[Address(RVA = "0x15E5DC4", Offset = "0x15E5DC4", Length = "0x2E4")]
	[Token(Token = "0x6001851")]
	protected virtual object ChangeListType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E372C", Offset = "0x15E372C", Length = "0x1BC")]
	[Token(Token = "0x600184A")]
	public virtual object ChangeType(double value, Type destinationType) { }

	[Address(RVA = "0x15E3340", Offset = "0x15E3340", Length = "0x1BC")]
	[Token(Token = "0x6001848")]
	public virtual object ChangeType(DateTime value, Type destinationType) { }

	[Address(RVA = "0x15E2FFC", Offset = "0x15E2FFC", Length = "0x1C0")]
	[Token(Token = "0x6001847")]
	public virtual object ChangeType(bool value, Type destinationType) { }

	[Address(RVA = "0x15E38E8", Offset = "0x15E38E8", Length = "0x1BC")]
	[Token(Token = "0x600184B")]
	public virtual object ChangeType(int value, Type destinationType) { }

	[Address(RVA = "0x15E3AA4", Offset = "0x15E3AA4", Length = "0x1BC")]
	[Token(Token = "0x600184C")]
	public virtual object ChangeType(long value, Type destinationType) { }

	[Address(RVA = "0x15E3C60", Offset = "0x15E3C60", Length = "0xC30")]
	[Token(Token = "0x600184D")]
	public virtual object ChangeType(string value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E4890", Offset = "0x15E4890", Length = "0x1534")]
	[Token(Token = "0x600184E")]
	public virtual object ChangeType(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E34FC", Offset = "0x15E34FC", Length = "0x230")]
	[Token(Token = "0x6001849")]
	public virtual object ChangeType(decimal value, Type destinationType) { }

	[Address(RVA = "0x15E101C", Offset = "0x15E101C", Length = "0x130")]
	[Token(Token = "0x600184F")]
	private object ChangeTypeWildcardDestination(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E31BC", Offset = "0x15E31BC", Length = "0x184")]
	[Token(Token = "0x6001850")]
	private object ChangeTypeWildcardSource(object value, Type destinationType, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E60A8", Offset = "0x15E60A8", Length = "0x524")]
	[Token(Token = "0x6001852")]
	private bool SupportsType(Type clrType) { }

	[Address(RVA = "0x15E0DD4", Offset = "0x15E0DD4", Length = "0xA4")]
	[Token(Token = "0x600182E")]
	public virtual bool ToBoolean(string value) { }

	[Address(RVA = "0x15E0E78", Offset = "0x15E0E78", Length = "0x1A4")]
	[Token(Token = "0x600182F")]
	public virtual bool ToBoolean(object value) { }

	[Address(RVA = "0x15E11F0", Offset = "0x15E11F0", Length = "0x1A0")]
	[Token(Token = "0x6001831")]
	public virtual DateTime ToDateTime(object value) { }

	[Address(RVA = "0x15E114C", Offset = "0x15E114C", Length = "0xA4")]
	[Token(Token = "0x6001830")]
	public virtual DateTime ToDateTime(string value) { }

	[Address(RVA = "0x15E1434", Offset = "0x15E1434", Length = "0x19C")]
	[Token(Token = "0x6001833")]
	public virtual DateTimeOffset ToDateTimeOffset(object value) { }

	[Address(RVA = "0x15E1390", Offset = "0x15E1390", Length = "0xA4")]
	[Token(Token = "0x6001832")]
	public virtual DateTimeOffset ToDateTimeOffset(string value) { }

	[Address(RVA = "0x15E1674", Offset = "0x15E1674", Length = "0x1B4")]
	[Token(Token = "0x6001835")]
	public virtual decimal ToDecimal(object value) { }

	[Address(RVA = "0x15E15D0", Offset = "0x15E15D0", Length = "0xA4")]
	[Token(Token = "0x6001834")]
	public virtual decimal ToDecimal(string value) { }

	[Address(RVA = "0x15E18CC", Offset = "0x15E18CC", Length = "0x1A4")]
	[Token(Token = "0x6001837")]
	public virtual double ToDouble(object value) { }

	[Address(RVA = "0x15E1828", Offset = "0x15E1828", Length = "0xA4")]
	[Token(Token = "0x6001836")]
	public virtual double ToDouble(string value) { }

	[Address(RVA = "0x15E1B14", Offset = "0x15E1B14", Length = "0x1A4")]
	[Token(Token = "0x6001839")]
	public virtual int ToInt32(object value) { }

	[Address(RVA = "0x15E1A70", Offset = "0x15E1A70", Length = "0xA4")]
	[Token(Token = "0x6001838")]
	public virtual int ToInt32(string value) { }

	[Address(RVA = "0x15E1CB8", Offset = "0x15E1CB8", Length = "0xA4")]
	[Token(Token = "0x600183A")]
	public virtual long ToInt64(string value) { }

	[Address(RVA = "0x15E1D5C", Offset = "0x15E1D5C", Length = "0x1A4")]
	[Token(Token = "0x600183B")]
	public virtual long ToInt64(object value) { }

	[Address(RVA = "0x15E1FA4", Offset = "0x15E1FA4", Length = "0x1A4")]
	[Token(Token = "0x600183D")]
	public virtual float ToSingle(object value) { }

	[Address(RVA = "0x15E1F00", Offset = "0x15E1F00", Length = "0xA4")]
	[Token(Token = "0x600183C")]
	public virtual float ToSingle(string value) { }

	[Address(RVA = "0x15E21F8", Offset = "0x15E21F8", Length = "0x68")]
	[Token(Token = "0x6001840")]
	public virtual string ToString(DateTimeOffset value) { }

	[Address(RVA = "0x15E23D8", Offset = "0x15E23D8", Length = "0x60")]
	[Token(Token = "0x6001845")]
	public virtual string ToString(float value) { }

	[Address(RVA = "0x15E2380", Offset = "0x15E2380", Length = "0x58")]
	[Token(Token = "0x6001844")]
	public virtual string ToString(long value) { }

	[Address(RVA = "0x15E2328", Offset = "0x15E2328", Length = "0x58")]
	[Token(Token = "0x6001843")]
	public virtual string ToString(int value) { }

	[Address(RVA = "0x15E22C8", Offset = "0x15E22C8", Length = "0x60")]
	[Token(Token = "0x6001842")]
	public virtual string ToString(double value) { }

	[Address(RVA = "0x15E2260", Offset = "0x15E2260", Length = "0x68")]
	[Token(Token = "0x6001841")]
	public virtual string ToString(decimal value) { }

	[Address(RVA = "0x15E2148", Offset = "0x15E2148", Length = "0x58")]
	[Token(Token = "0x600183E")]
	public virtual string ToString(bool value) { }

	[Address(RVA = "0x15E2438", Offset = "0x15E2438", Length = "0xBC4")]
	[Token(Token = "0x6001846")]
	public virtual string ToString(object value, IXmlNamespaceResolver nsResolver) { }

	[Address(RVA = "0x15E21A0", Offset = "0x15E21A0", Length = "0x58")]
	[Token(Token = "0x600183F")]
	public virtual string ToString(DateTime value) { }

}

