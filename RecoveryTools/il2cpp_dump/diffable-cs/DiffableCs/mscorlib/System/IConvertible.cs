namespace System;

[CLSCompliant(False)]
[Token(Token = "0x20000CD")]
public interface IConvertible
{

	[Token(Token = "0x600074C")]
	public TypeCode GetTypeCode() { }

	[Token(Token = "0x600074D")]
	public bool ToBoolean(IFormatProvider provider) { }

	[Token(Token = "0x6000750")]
	public byte ToByte(IFormatProvider provider) { }

	[Token(Token = "0x600074E")]
	public char ToChar(IFormatProvider provider) { }

	[Token(Token = "0x600075A")]
	public DateTime ToDateTime(IFormatProvider provider) { }

	[Token(Token = "0x6000759")]
	public decimal ToDecimal(IFormatProvider provider) { }

	[Token(Token = "0x6000758")]
	public double ToDouble(IFormatProvider provider) { }

	[Token(Token = "0x6000751")]
	public short ToInt16(IFormatProvider provider) { }

	[Token(Token = "0x6000753")]
	public int ToInt32(IFormatProvider provider) { }

	[Token(Token = "0x6000755")]
	public long ToInt64(IFormatProvider provider) { }

	[Token(Token = "0x600074F")]
	public sbyte ToSByte(IFormatProvider provider) { }

	[Token(Token = "0x6000757")]
	public float ToSingle(IFormatProvider provider) { }

	[Token(Token = "0x600075B")]
	public string ToString(IFormatProvider provider) { }

	[Token(Token = "0x600075C")]
	public object ToType(Type conversionType, IFormatProvider provider) { }

	[Token(Token = "0x6000752")]
	public ushort ToUInt16(IFormatProvider provider) { }

	[Token(Token = "0x6000754")]
	public uint ToUInt32(IFormatProvider provider) { }

	[Token(Token = "0x6000756")]
	public ulong ToUInt64(IFormatProvider provider) { }

}

