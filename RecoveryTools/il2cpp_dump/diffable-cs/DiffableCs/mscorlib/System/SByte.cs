namespace System;

[CLSCompliant(False)]
[IsReadOnly]
[Token(Token = "0x2000102")]
public struct sbyte : IComparable, IConvertible, IFormattable, IComparable<SByte>, IEquatable<SByte>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000399")]
	private readonly sbyte m_value; //Field offset: 0x0

	[Address(RVA = "0x12A930C", Offset = "0x12A930C", Length = "0x8C")]
	[Token(Token = "0x6000939")]
	public override int CompareTo(object obj) { }

	[Address(RVA = "0x12A9398", Offset = "0x12A9398", Length = "0xC")]
	[Token(Token = "0x600093A")]
	public override int CompareTo(sbyte value) { }

	[Address(RVA = "0x12A93A4", Offset = "0x12A93A4", Length = "0x48")]
	[Token(Token = "0x600093B")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12A93EC", Offset = "0x12A93EC", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x600093C")]
	public override bool Equals(sbyte obj) { }

	[Address(RVA = "0x12A93FC", Offset = "0x12A93FC", Length = "0xC")]
	[Token(Token = "0x600093D")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12A9C88", Offset = "0x12A9C88", Length = "0x8")]
	[Token(Token = "0x6000948")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12A97D4", Offset = "0x12A97D4", Length = "0x78")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000942")]
	public static sbyte Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x12A9A08", Offset = "0x12A9A08", Length = "0x90")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000943")]
	public static sbyte Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x12A9870", Offset = "0x12A9870", Length = "0x198")]
	[Token(Token = "0x6000944")]
	private static sbyte Parse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info) { }

	[Address(RVA = "0x12A9C90", Offset = "0x12A9C90", Length = "0x5C")]
	[Token(Token = "0x6000949")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x12A9D50", Offset = "0x12A9D50", Length = "0x5C")]
	[Token(Token = "0x600094C")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12A9CEC", Offset = "0x12A9CEC", Length = "0x5C")]
	[Token(Token = "0x600094A")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12AA094", Offset = "0x12AA094", Length = "0x84")]
	[Token(Token = "0x6000956")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12AA038", Offset = "0x12AA038", Length = "0x5C")]
	[Token(Token = "0x6000955")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12A9FDC", Offset = "0x12A9FDC", Length = "0x5C")]
	[Token(Token = "0x6000954")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12A9DAC", Offset = "0x12A9DAC", Length = "0x5C")]
	[Token(Token = "0x600094D")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12A9E64", Offset = "0x12A9E64", Length = "0x8")]
	[Token(Token = "0x600094F")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12A9EC8", Offset = "0x12A9EC8", Length = "0x5C")]
	[Token(Token = "0x6000951")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12A9D48", Offset = "0x12A9D48", Length = "0x8")]
	[Token(Token = "0x600094B")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12A9F80", Offset = "0x12A9F80", Length = "0x5C")]
	[Token(Token = "0x6000953")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x12AA118", Offset = "0x12AA118", Length = "0xA0")]
	[Token(Token = "0x6000957")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12A9E08", Offset = "0x12A9E08", Length = "0x5C")]
	[Token(Token = "0x600094E")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12A9E6C", Offset = "0x12A9E6C", Length = "0x5C")]
	[Token(Token = "0x6000950")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12A9F24", Offset = "0x12A9F24", Length = "0x5C")]
	[Token(Token = "0x6000952")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12A953C", Offset = "0x12A953C", Length = "0x17C")]
	[Token(Token = "0x6000940")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x12A9408", Offset = "0x12A9408", Length = "0x98")]
	[Token(Token = "0x600093E")]
	public virtual string ToString() { }

	[Address(RVA = "0x12A94A0", Offset = "0x12A94A0", Length = "0x9C")]
	[Token(Token = "0x600093F")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12A96B8", Offset = "0x12A96B8", Length = "0x11C")]
	[Token(Token = "0x6000941")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x12A9B18", Offset = "0x12A9B18", Length = "0xC8")]
	[Token(Token = "0x6000947")]
	private static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info, out sbyte result) { }

	[Address(RVA = "0x12A9BE0", Offset = "0x12A9BE0", Length = "0xA8")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000946")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out sbyte result) { }

	[Address(RVA = "0x12A9A98", Offset = "0x12A9A98", Length = "0x80")]
	[CLSCompliant(False)]
	[Token(Token = "0x6000945")]
	public static bool TryParse(string s, out sbyte result) { }

}

