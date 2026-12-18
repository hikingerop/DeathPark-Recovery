namespace System;

[IsReadOnly]
[Token(Token = "0x20000D8")]
public struct long : IComparable, IConvertible, IFormattable, IComparable<Int64>, IEquatable<Int64>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000352")]
	private readonly long m_value; //Field offset: 0x0

	[Address(RVA = "0x1295E68", Offset = "0x1295E68", Length = "0x9C")]
	[Token(Token = "0x60007AB")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x1295F04", Offset = "0x1295F04", Length = "0x14")]
	[Token(Token = "0x60007AC")]
	public override int CompareTo(long value) { }

	[Address(RVA = "0x1295F18", Offset = "0x1295F18", Length = "0x48")]
	[Token(Token = "0x60007AD")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1295F60", Offset = "0x1295F60", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x60007AE")]
	public override bool Equals(long obj) { }

	[Address(RVA = "0x1295F70", Offset = "0x1295F70", Length = "0xC")]
	[Token(Token = "0x60007AF")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1297164", Offset = "0x1297164", Length = "0x8")]
	[Token(Token = "0x60007B9")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x1296A50", Offset = "0x1296A50", Length = "0xD0")]
	[Token(Token = "0x60007B5")]
	public static long Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x1296D38", Offset = "0x1296D38", Length = "0xE0")]
	[Token(Token = "0x60007B6")]
	public static long Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x129716C", Offset = "0x129716C", Length = "0x5C")]
	[Token(Token = "0x60007BA")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1297280", Offset = "0x1297280", Length = "0x5C")]
	[Token(Token = "0x60007BD")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12971C8", Offset = "0x12971C8", Length = "0x5C")]
	[Token(Token = "0x60007BB")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12975C4", Offset = "0x12975C4", Length = "0x80")]
	[Token(Token = "0x60007C7")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x1297568", Offset = "0x1297568", Length = "0x5C")]
	[Token(Token = "0x60007C6")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x129750C", Offset = "0x129750C", Length = "0x5C")]
	[Token(Token = "0x60007C5")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12972DC", Offset = "0x12972DC", Length = "0x5C")]
	[Token(Token = "0x60007BE")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1297394", Offset = "0x1297394", Length = "0x5C")]
	[Token(Token = "0x60007C0")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x129744C", Offset = "0x129744C", Length = "0x8")]
	[Token(Token = "0x60007C2")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1297224", Offset = "0x1297224", Length = "0x5C")]
	[Token(Token = "0x60007BC")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12974B0", Offset = "0x12974B0", Length = "0x5C")]
	[Token(Token = "0x60007C4")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x1297644", Offset = "0x1297644", Length = "0xA0")]
	[Token(Token = "0x60007C8")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x1297338", Offset = "0x1297338", Length = "0x5C")]
	[Token(Token = "0x60007BF")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12973F0", Offset = "0x12973F0", Length = "0x5C")]
	[Token(Token = "0x60007C1")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1297454", Offset = "0x1297454", Length = "0x5C")]
	[Token(Token = "0x60007C3")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1296500", Offset = "0x1296500", Length = "0xB4")]
	[Token(Token = "0x60007B3")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x1296450", Offset = "0x1296450", Length = "0xB0")]
	[Token(Token = "0x60007B2")]
	public string ToString(string format) { }

	[Address(RVA = "0x1295F7C", Offset = "0x1295F7C", Length = "0x94")]
	[Token(Token = "0x60007B0")]
	public virtual string ToString() { }

	[Address(RVA = "0x12963B8", Offset = "0x12963B8", Length = "0x98")]
	[Token(Token = "0x60007B1")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12965B4", Offset = "0x12965B4", Length = "0xA0")]
	[Token(Token = "0x60007B4")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x1297070", Offset = "0x1297070", Length = "0xF4")]
	[Token(Token = "0x60007B8")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out long result) { }

	[Address(RVA = "0x1296E18", Offset = "0x1296E18", Length = "0xD0")]
	[Token(Token = "0x60007B7")]
	public static bool TryParse(string s, out long result) { }

}

