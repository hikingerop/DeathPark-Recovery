namespace System;

[IsReadOnly]
[Token(Token = "0x2000104")]
public struct float : IComparable, IConvertible, IFormattable, IComparable<Single>, IEquatable<Single>, ISpanFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400039A")]
	private readonly float m_value; //Field offset: 0x0

	[Address(RVA = "0x12AA22C", Offset = "0x12AA22C", Length = "0xD8")]
	[Token(Token = "0x600095E")]
	public override int CompareTo(object value) { }

	[Address(RVA = "0x12AA304", Offset = "0x12AA304", Length = "0x5C")]
	[Token(Token = "0x600095F")]
	public override int CompareTo(float value) { }

	[Address(RVA = "0x12AA360", Offset = "0x12AA360", Length = "0x80")]
	[Token(Token = "0x6000960")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12AA3E0", Offset = "0x12AA3E0", Length = "0x44")]
	[Token(Token = "0x6000961")]
	public override bool Equals(float obj) { }

	[Address(RVA = "0x12AA424", Offset = "0x12AA424", Length = "0x18")]
	[Token(Token = "0x6000962")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x12AAD4C", Offset = "0x12AAD4C", Length = "0x8")]
	[Token(Token = "0x600096E")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x12AA1C0", Offset = "0x12AA1C0", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x6000959")]
	public static bool IsFinite(float f) { }

	[Address(RVA = "0x12AA1D4", Offset = "0x12AA1D4", Length = "0x18")]
	[NonVersionable]
	[Token(Token = "0x600095A")]
	public static bool IsInfinity(float f) { }

	[Address(RVA = "0x12AA1EC", Offset = "0x12AA1EC", Length = "0x18")]
	[NonVersionable]
	[Token(Token = "0x600095B")]
	public static bool IsNaN(float f) { }

	[Address(RVA = "0x12AA204", Offset = "0x12AA204", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x600095C")]
	public static bool IsNegativeInfinity(float f) { }

	[Address(RVA = "0x12AA218", Offset = "0x12AA218", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x600095D")]
	public static bool IsPositiveInfinity(float f) { }

	[Address(RVA = "0x12AA894", Offset = "0x12AA894", Length = "0xD4")]
	[Token(Token = "0x600096A")]
	public static float Parse(string s, NumberStyles style, IFormatProvider provider) { }

	[Address(RVA = "0x12AA7D0", Offset = "0x12AA7D0", Length = "0xC4")]
	[Token(Token = "0x6000969")]
	public static float Parse(string s, IFormatProvider provider) { }

	[Address(RVA = "0x12AA71C", Offset = "0x12AA71C", Length = "0xB4")]
	[Token(Token = "0x6000968")]
	public static float Parse(string s) { }

	[Address(RVA = "0x12AAD54", Offset = "0x12AAD54", Length = "0x64")]
	[Token(Token = "0x600096F")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x12AAEA0", Offset = "0x12AAEA0", Length = "0x64")]
	[Token(Token = "0x6000972")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x12AADB8", Offset = "0x12AADB8", Length = "0x84")]
	[Token(Token = "0x6000970")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12AB22C", Offset = "0x12AB22C", Length = "0x84")]
	[Token(Token = "0x600097C")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x12AB1C8", Offset = "0x12AB1C8", Length = "0x64")]
	[Token(Token = "0x600097B")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x12AB164", Offset = "0x12AB164", Length = "0x64")]
	[Token(Token = "0x600097A")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12AAF04", Offset = "0x12AAF04", Length = "0x64")]
	[Token(Token = "0x6000973")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12AAFCC", Offset = "0x12AAFCC", Length = "0x64")]
	[Token(Token = "0x6000975")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12AB094", Offset = "0x12AB094", Length = "0x64")]
	[Token(Token = "0x6000977")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12AAE3C", Offset = "0x12AAE3C", Length = "0x64")]
	[Token(Token = "0x6000971")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x12AB15C", Offset = "0x12AB15C", Length = "0x8")]
	[Token(Token = "0x6000979")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x12AB2B0", Offset = "0x12AB2B0", Length = "0xA0")]
	[Token(Token = "0x600097D")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x12AAF68", Offset = "0x12AAF68", Length = "0x64")]
	[Token(Token = "0x6000974")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12AB030", Offset = "0x12AB030", Length = "0x64")]
	[Token(Token = "0x6000976")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12AB0F8", Offset = "0x12AB0F8", Length = "0x64")]
	[Token(Token = "0x6000978")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x12AA5CC", Offset = "0x12AA5CC", Length = "0x90")]
	[Token(Token = "0x6000966")]
	public override string ToString(string format, IFormatProvider provider) { }

	[Address(RVA = "0x12AA544", Offset = "0x12AA544", Length = "0x88")]
	[Token(Token = "0x6000965")]
	public string ToString(string format) { }

	[Address(RVA = "0x12AA4B8", Offset = "0x12AA4B8", Length = "0x8C")]
	[Token(Token = "0x6000964")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12AA43C", Offset = "0x12AA43C", Length = "0x7C")]
	[Token(Token = "0x6000963")]
	public virtual string ToString() { }

	[Address(RVA = "0x12AA65C", Offset = "0x12AA65C", Length = "0xC0")]
	[Token(Token = "0x6000967")]
	public override bool TryFormat(Span<Char> destination, out int charsWritten, ReadOnlySpan<Char> format = null, IFormatProvider provider = null) { }

	[Address(RVA = "0x12AACA4", Offset = "0x12AACA4", Length = "0xA8")]
	[Token(Token = "0x600096C")]
	public static bool TryParse(string s, NumberStyles style, IFormatProvider provider, out float result) { }

	[Address(RVA = "0x12AA9E8", Offset = "0x12AA9E8", Length = "0x2BC")]
	[Token(Token = "0x600096D")]
	private static bool TryParse(ReadOnlySpan<Char> s, NumberStyles style, NumberFormatInfo info, out float result) { }

	[Address(RVA = "0x12AA968", Offset = "0x12AA968", Length = "0x80")]
	[Token(Token = "0x600096B")]
	public static bool TryParse(string s, out float result) { }

}

