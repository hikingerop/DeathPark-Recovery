namespace System;

[IsReadOnly]
[Token(Token = "0x2000098")]
public struct bool : IComparable, IConvertible, IComparable<Boolean>, IEquatable<Boolean>
{
	[Token(Token = "0x4000201")]
	public static readonly string TrueString; //Field offset: 0x0
	[Token(Token = "0x4000202")]
	public static readonly string FalseString; //Field offset: 0x8
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000200")]
	private readonly bool m_value; //Field offset: 0x0

	[Address(RVA = "0x1229098", Offset = "0x1229098", Length = "0x70")]
	[Token(Token = "0x600041E")]
	private static Boolean() { }

	[Address(RVA = "0x1227878", Offset = "0x1227878", Length = "0x20")]
	[Token(Token = "0x6000408")]
	public override int CompareTo(bool value) { }

	[Address(RVA = "0x12277C8", Offset = "0x12277C8", Length = "0xB0")]
	[Token(Token = "0x6000407")]
	public override int CompareTo(object obj) { }

	[Address(RVA = "0x122776C", Offset = "0x122776C", Length = "0x48")]
	[Token(Token = "0x6000405")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x12277B4", Offset = "0x12277B4", Length = "0x14")]
	[NonVersionable]
	[Token(Token = "0x6000406")]
	public override bool Equals(bool obj) { }

	[Address(RVA = "0x12276C0", Offset = "0x12276C0", Length = "0x10")]
	[Token(Token = "0x6000402")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1227F60", Offset = "0x1227F60", Length = "0x8")]
	[Token(Token = "0x600040E")]
	public override TypeCode GetTypeCode() { }

	[Address(RVA = "0x1227898", Offset = "0x1227898", Length = "0xB8")]
	[Token(Token = "0x6000409")]
	public static bool Parse(string value) { }

	[Address(RVA = "0x1227950", Offset = "0x1227950", Length = "0x98")]
	[Token(Token = "0x600040A")]
	public static bool Parse(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x1227F68", Offset = "0x1227F68", Length = "0x10")]
	[Token(Token = "0x600040F")]
	private override bool System.IConvertible.ToBoolean(IFormatProvider provider) { }

	[Address(RVA = "0x1228060", Offset = "0x1228060", Length = "0x5C")]
	[Token(Token = "0x6000412")]
	private override byte System.IConvertible.ToByte(IFormatProvider provider) { }

	[Address(RVA = "0x1227F78", Offset = "0x1227F78", Length = "0x84")]
	[Token(Token = "0x6000410")]
	private override char System.IConvertible.ToChar(IFormatProvider provider) { }

	[Address(RVA = "0x12284C0", Offset = "0x12284C0", Length = "0x84")]
	[Token(Token = "0x600041C")]
	private override DateTime System.IConvertible.ToDateTime(IFormatProvider provider) { }

	[Address(RVA = "0x122840C", Offset = "0x122840C", Length = "0x5C")]
	[Token(Token = "0x600041B")]
	private override decimal System.IConvertible.ToDecimal(IFormatProvider provider) { }

	[Address(RVA = "0x1228394", Offset = "0x1228394", Length = "0x64")]
	[Token(Token = "0x600041A")]
	private override double System.IConvertible.ToDouble(IFormatProvider provider) { }

	[Address(RVA = "0x12280C4", Offset = "0x12280C4", Length = "0x5C")]
	[Token(Token = "0x6000413")]
	private override short System.IConvertible.ToInt16(IFormatProvider provider) { }

	[Address(RVA = "0x122818C", Offset = "0x122818C", Length = "0x5C")]
	[Token(Token = "0x6000415")]
	private override int System.IConvertible.ToInt32(IFormatProvider provider) { }

	[Address(RVA = "0x1228254", Offset = "0x1228254", Length = "0x5C")]
	[Token(Token = "0x6000417")]
	private override long System.IConvertible.ToInt64(IFormatProvider provider) { }

	[Address(RVA = "0x1227FFC", Offset = "0x1227FFC", Length = "0x5C")]
	[Token(Token = "0x6000411")]
	private override sbyte System.IConvertible.ToSByte(IFormatProvider provider) { }

	[Address(RVA = "0x122831C", Offset = "0x122831C", Length = "0x64")]
	[Token(Token = "0x6000419")]
	private override float System.IConvertible.ToSingle(IFormatProvider provider) { }

	[Address(RVA = "0x1228544", Offset = "0x1228544", Length = "0xA4")]
	[Token(Token = "0x600041D")]
	private override object System.IConvertible.ToType(Type type, IFormatProvider provider) { }

	[Address(RVA = "0x1228128", Offset = "0x1228128", Length = "0x5C")]
	[Token(Token = "0x6000414")]
	private override ushort System.IConvertible.ToUInt16(IFormatProvider provider) { }

	[Address(RVA = "0x12281F0", Offset = "0x12281F0", Length = "0x5C")]
	[Token(Token = "0x6000416")]
	private override uint System.IConvertible.ToUInt32(IFormatProvider provider) { }

	[Address(RVA = "0x12282B8", Offset = "0x12282B8", Length = "0x5C")]
	[Token(Token = "0x6000418")]
	private override ulong System.IConvertible.ToUInt64(IFormatProvider provider) { }

	[Address(RVA = "0x122773C", Offset = "0x122773C", Length = "0x30")]
	[Token(Token = "0x6000404")]
	public override string ToString(IFormatProvider provider) { }

	[Address(RVA = "0x12276D0", Offset = "0x12276D0", Length = "0x6C")]
	[Token(Token = "0x6000403")]
	public virtual string ToString() { }

	[Address(RVA = "0x1227D64", Offset = "0x1227D64", Length = "0x16C")]
	[Token(Token = "0x600040D")]
	private static ReadOnlySpan<Char> TrimWhiteSpaceAndNull(ReadOnlySpan<Char> value) { }

	[Address(RVA = "0x12279E8", Offset = "0x12279E8", Length = "0x2F0")]
	[Token(Token = "0x600040C")]
	public static bool TryParse(ReadOnlySpan<Char> value, out bool result) { }

	[Address(RVA = "0x1227CD8", Offset = "0x1227CD8", Length = "0x8C")]
	[Token(Token = "0x600040B")]
	public static bool TryParse(string value, out bool result) { }

}

