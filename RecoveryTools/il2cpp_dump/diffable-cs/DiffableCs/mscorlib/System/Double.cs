namespace System;

[IsReadOnly]
[Token(Token = "0x20000A7")]
public struct double : IComparable, IConvertible, IFormattable, IComparable<Double>, IEquatable<Double>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000257")]
	private readonly double m_value; //Field offset: 0x0

	[Address(RVA = "0x127E92C", Offset = "0x127E92C", Length = "0xD8")]
	[Token(Token = "0x600062C")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x127EA04", Offset = "0x127EA04", Length = "0x5C")]
	[Token(Token = "0x600062D")]
	public override int CompareTo(double value) { }

	[Address(RVA = "0x127EA60", Offset = "0x127EA60", Length = "0x80")]
	[Token(Token = "0x600062E")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x127EAE0", Offset = "0x127EAE0", Length = "0x44")]
	[Token(Token = "0x600062F")]
	public override bool Equals(double obj) { }

	[Address(RVA = "0x127EB24", Offset = "0x127EB24", Length = "0x20")]
	[Token(Token = "0x6000630")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x127F484", Offset = "0x127F484", Length = "0x8")]
	[Token(Token = "0x600063C")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x127E8B4", Offset = "0x127E8B4", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x6000626")]
	public static bool IsFinite(double d) { }

	[Address(RVA = "0x127E8C8", Offset = "0x127E8C8", Length = "0x18")]
	[NonVersionable]
	[Token(Token = "0x6000627")]
	public static bool IsInfinity(double d) { }

	[Address(RVA = "0x127E8E0", Offset = "0x127E8E0", Length = "0x18")]
	[NonVersionable]
	[Token(Token = "0x6000628")]
	public static bool IsNaN(double d) { }

	[Address(RVA = "0x127E8F8", Offset = "0x127E8F8", Length = "0xC")]
	[NonVersionable]
	[Token(Token = "0x6000629")]
	public static bool IsNegative(double d) { }

	[Address(RVA = "0x127E904", Offset = "0x127E904", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x600062A")]
	public static bool IsNegativeInfinity(double d) { }

	[Address(RVA = "0x127E918", Offset = "0x127E918", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x600062B")]
	public static bool IsPositiveInfinity(double d) { }

	[Address(RVA = "0x127EEE8", Offset = "0x127EEE8", Length = "0xD4")]
	[Token(Token = "0x6000637")]
	public static double Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x127EE24", Offset = "0x127EE24", Length = "0xC4")]
	[Token(Token = "0x6000636")]
	public static double Parse(string s) { }

	[Address(RVA = "0x127EFBC", Offset = "0x127EFBC", Length = "0xE4")]
	[Token(Token = "0x6000638")]
	public static double Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x127F48C", Offset = "0x127F48C", Length = "0x64")]
	[Token(Token = "0x600063D")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x127F5D8", Offset = "0x127F5D8", Length = "0x64")]
	[Token(Token = "0x6000640")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x127F4F0", Offset = "0x127F4F0", Length = "0x84")]
	[Token(Token = "0x600063E")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x127F964", Offset = "0x127F964", Length = "0x84")]
	[Token(Token = "0x600064A")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x127F900", Offset = "0x127F900", Length = "0x64")]
	[Token(Token = "0x6000649")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x127F8F8", Offset = "0x127F8F8", Length = "0x8")]
	[Token(Token = "0x6000648")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x127F63C", Offset = "0x127F63C", Length = "0x64")]
	[Token(Token = "0x6000641")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x127F704", Offset = "0x127F704", Length = "0x64")]
	[Token(Token = "0x6000643")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x127F7CC", Offset = "0x127F7CC", Length = "0x64")]
	[Token(Token = "0x6000645")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x127F574", Offset = "0x127F574", Length = "0x64")]
	[Token(Token = "0x600063F")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x127F894", Offset = "0x127F894", Length = "0x64")]
	[Token(Token = "0x6000647")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x127F9E8", Offset = "0x127F9E8", Length = "0xA0")]
	[Token(Token = "0x600064B")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x127F6A0", Offset = "0x127F6A0", Length = "0x64")]
	[Token(Token = "0x6000642")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x127F768", Offset = "0x127F768", Length = "0x64")]
	[Token(Token = "0x6000644")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x127F830", Offset = "0x127F830", Length = "0x64")]
	[Token(Token = "0x6000646")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x127EB44", Offset = "0x127EB44", Length = "0x7C")]
	[Token(Token = "0x6000631")]
	public virtual string ToString() { }

	[Address(RVA = "0x127EBC0", Offset = "0x127EBC0", Length = "0x88")]
	[Token(Token = "0x6000632")]
	public string ToString(string format) { }

	[Address(RVA = "0x127EC48", Offset = "0x127EC48", Length = "0x8C")]
	[Token(Token = "0x6000633")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x127ECD4", Offset = "0x127ECD4", Length = "0x90")]
	[Token(Token = "0x6000634")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x127ED64", Offset = "0x127ED64", Length = "0xC0")]
	[Token(Token = "0x6000635")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x127F120", Offset = "0x127F120", Length = "0x2BC")]
	[Token(Token = "0x600063B")]
	private static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info, out double result) { }

	[Address(RVA = "0x127F3DC", Offset = "0x127F3DC", Length = "0xA8")]
	[Token(Token = "0x600063A")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out double result) { }

	[Address(RVA = "0x127F0A0", Offset = "0x127F0A0", Length = "0x80")]
	[Token(Token = "0x6000639")]
	public static bool TryParse(string s, out double result) { }

}

