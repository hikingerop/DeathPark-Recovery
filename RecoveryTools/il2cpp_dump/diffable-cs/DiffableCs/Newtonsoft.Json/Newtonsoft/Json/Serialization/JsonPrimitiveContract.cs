namespace Newtonsoft.Json.Serialization;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000C2")]
public class JsonPrimitiveContract : JsonContract
{
	[Token(Token = "0x40002DC")]
	private static readonly Dictionary<Type, ReadType> ReadTypeMap; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x8C")]
	[Token(Token = "0x40002DB")]
	private PrimitiveTypeCode <TypeCode>k__BackingField; //Field offset: 0x8C

	[Token(Token = "0x170000D3")]
	internal PrimitiveTypeCode TypeCode
	{
		[Address(RVA = "0x1359464", Offset = "0x1359464", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004E7")]
		internal get { } //Length: 8
		[Address(RVA = "0x135946C", Offset = "0x135946C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60004E8")]
		internal set { } //Length: 8
	}

	[Address(RVA = "0x135956C", Offset = "0x135956C", Length = "0x318")]
	[Token(Token = "0x60004EA")]
	private static JsonPrimitiveContract() { }

	[Address(RVA = "0x1359474", Offset = "0x1359474", Length = "0xF8")]
	[Token(Token = "0x60004E9")]
	public JsonPrimitiveContract(Type underlyingType) { }

	[Address(RVA = "0x1359464", Offset = "0x1359464", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004E7")]
	internal PrimitiveTypeCode get_TypeCode() { }

	[Address(RVA = "0x135946C", Offset = "0x135946C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60004E8")]
	internal void set_TypeCode(PrimitiveTypeCode value) { }

}

