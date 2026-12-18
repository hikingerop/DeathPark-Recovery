namespace System;

[IsReadOnly]
[Token(Token = "0x20000D7")]
public struct int : IComparable, IConvertible, IFormattable, IComparable<Int32>, IEquatable<Int32>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000351")]
	private readonly int m_value; //Field offset: 0x0

	[Address(RVA = "0x1294DD8", Offset = "0x1294DD8", Length = "0x9C")]
	[Token(Token = "0x6000788")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x1294E74", Offset = "0x1294E74", Length = "0x14")]
	[Token(Token = "0x6000789")]
	public override int CompareTo(int value) { }

	[Address(RVA = "0x1294E88", Offset = "0x1294E88", Length = "0x48")]
	[Token(Token = "0x600078A")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1294ED0", Offset = "0x1294ED0", Length = "0x10")]
	[NonVersionable]
	[Token(Token = "0x600078B")]
	public override bool Equals(int obj) { }

	[Address(RVA = "0x1294EE0", Offset = "0x1294EE0", Length = "0x8")]
	[Token(Token = "0x600078C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12958E8", Offset = "0x12958E8", Length = "0x8")]
	[Token(Token = "0x600079B")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x1295560", Offset = "0x1295560", Length = "0x9C")]
	[Token(Token = "0x6000796")]
	public static int Parse(ReadOnlySpan<Char> s, NumberStyles style = 7, IFormatProvider provider = null) { }

	[Address(RVA = "0x1295480", Offset = "0x1295480", Length = "0xE0")]
	[Token(Token = "0x6000795")]
	public static int Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x12953B0", Offset = "0x12953B0", Length = "0xD0")]
	[Token(Token = "0x6000794")]
	public static int Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x12952D8", Offset = "0x12952D8", Length = "0xD8")]
	[Token(Token = "0x6000793")]
	public static int Parse(string s, NumberStyles style) { }

	[Address(RVA = "0x1295218", Offset = "0x1295218", Length = "0xC0")]
	[Token(Token = "0x6000792")]
	public static int Parse(string s) { }

	[Address(RVA = "0x12958F0", Offset = "0x12958F0", Length = "0x5C")]
	[Token(Token = "0x600079C")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1295A04", Offset = "0x1295A04", Length = "0x5C")]
	[Token(Token = "0x600079F")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x129594C", Offset = "0x129594C", Length = "0x5C")]
	[Token(Token = "0x600079D")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x1295D48", Offset = "0x1295D48", Length = "0x80")]
	[Token(Token = "0x60007A9")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x1295CEC", Offset = "0x1295CEC", Length = "0x5C")]
	[Token(Token = "0x60007A8")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x1295C90", Offset = "0x1295C90", Length = "0x5C")]
	[Token(Token = "0x60007A7")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x1295A60", Offset = "0x1295A60", Length = "0x5C")]
	[Token(Token = "0x60007A0")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1295B18", Offset = "0x1295B18", Length = "0x8")]
	[Token(Token = "0x60007A2")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1295B7C", Offset = "0x1295B7C", Length = "0x5C")]
	[Token(Token = "0x60007A4")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12959A8", Offset = "0x12959A8", Length = "0x5C")]
	[Token(Token = "0x600079E")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x1295C34", Offset = "0x1295C34", Length = "0x5C")]
	[Token(Token = "0x60007A6")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x1295DC8", Offset = "0x1295DC8", Length = "0xA0")]
	[Token(Token = "0x60007AA")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x1295ABC", Offset = "0x1295ABC", Length = "0x5C")]
	[Token(Token = "0x60007A1")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x1295B20", Offset = "0x1295B20", Length = "0x5C")]
	[Token(Token = "0x60007A3")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1295BD8", Offset = "0x1295BD8", Length = "0x5C")]
	[Token(Token = "0x60007A5")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12950C4", Offset = "0x12950C4", Length = "0xB4")]
	[Token(Token = "0x6000790")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x129502C", Offset = "0x129502C", Length = "0x98")]
	[Token(Token = "0x600078F")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x1294F7C", Offset = "0x1294F7C", Length = "0xB0")]
	[Token(Token = "0x600078E")]
	public string ToString(string format) { }

	[Address(RVA = "0x1294EE8", Offset = "0x1294EE8", Length = "0x94")]
	[Token(Token = "0x600078D")]
	public virtual string ToString() { }

	[Address(RVA = "0x1295178", Offset = "0x1295178", Length = "0xA0")]
	[Token(Token = "0x6000791")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x12956CC", Offset = "0x12956CC", Length = "0x84")]
	[Token(Token = "0x6000798")]
	public static bool TryParse(ReadOnlySpan<Char> s, out int result) { }

	[Address(RVA = "0x12955FC", Offset = "0x12955FC", Length = "0xD0")]
	[Token(Token = "0x6000797")]
	public static bool TryParse(string s, out int result) { }

	[Address(RVA = "0x1295844", Offset = "0x1295844", Length = "0xA4")]
	[Token(Token = "0x600079A")]
	public static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, IFormatProvider provider, out int result) { }

	[Address(RVA = "0x1295750", Offset = "0x1295750", Length = "0xF4")]
	[Token(Token = "0x6000799")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out int result) { }

}

