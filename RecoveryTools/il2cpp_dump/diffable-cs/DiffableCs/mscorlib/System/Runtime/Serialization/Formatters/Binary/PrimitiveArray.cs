namespace System.Runtime.Serialization.Formatters.Binary;

[Token(Token = "0x200040F")]
internal sealed class PrimitiveArray
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40010D5")]
	private InternalPrimitiveTypeE code; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40010D6")]
	private Boolean[] booleanA; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40010D7")]
	private Char[] charA; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40010D8")]
	private Double[] doubleA; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40010D9")]
	private Int16[] int16A; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40010DA")]
	private Int32[] int32A; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40010DB")]
	private Int64[] int64A; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40010DC")]
	private SByte[] sbyteA; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40010DD")]
	private Single[] singleA; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40010DE")]
	private UInt16[] uint16A; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40010DF")]
	private UInt32[] uint32A; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40010E0")]
	private UInt64[] uint64A; //Field offset: 0x68

	[Address(RVA = "0x11D694C", Offset = "0x11D694C", Length = "0x34")]
	[Token(Token = "0x6001F56")]
	internal PrimitiveArray(InternalPrimitiveTypeE code, Array array) { }

	[Address(RVA = "0x11D6980", Offset = "0x11D6980", Length = "0x388")]
	[Token(Token = "0x6001F57")]
	internal void Init(InternalPrimitiveTypeE code, Array array) { }

	[Address(RVA = "0x11D6D08", Offset = "0x11D6D08", Length = "0x430")]
	[Token(Token = "0x6001F58")]
	internal void SetValue(string value, int index) { }

}

