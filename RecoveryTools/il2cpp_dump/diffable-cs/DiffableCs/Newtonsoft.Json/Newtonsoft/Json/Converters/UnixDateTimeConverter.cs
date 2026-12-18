namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000107")]
public class UnixDateTimeConverter : DateTimeConverterBase
{
	[Token(Token = "0x40003A4")]
	internal static readonly DateTime UnixEpoch; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40003A5")]
	private bool <AllowPreEpoch>k__BackingField; //Field offset: 0x10

	[Token(Token = "0x17000159")]
	public bool AllowPreEpoch
	{
		[Address(RVA = "0x13904FC", Offset = "0x13904FC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000840")]
		 get { } //Length: 8
		[Address(RVA = "0x1390504", Offset = "0x1390504", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000841")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1390B8C", Offset = "0x1390B8C", Length = "0x7C")]
	[Token(Token = "0x6000846")]
	private static UnixDateTimeConverter() { }

	[Address(RVA = "0x139050C", Offset = "0x139050C", Length = "0x1C")]
	[Token(Token = "0x6000842")]
	public UnixDateTimeConverter() { }

	[Address(RVA = "0x1390528", Offset = "0x1390528", Length = "0x28")]
	[Token(Token = "0x6000843")]
	public UnixDateTimeConverter(bool allowPreEpoch) { }

	[Address(RVA = "0x13904FC", Offset = "0x13904FC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000840")]
	public bool get_AllowPreEpoch() { }

	[Address(RVA = "0x13907BC", Offset = "0x13907BC", Length = "0x3D0")]
	[Token(Token = "0x6000845")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x1390504", Offset = "0x1390504", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000841")]
	public void set_AllowPreEpoch(bool value) { }

	[Address(RVA = "0x1390550", Offset = "0x1390550", Length = "0x26C")]
	[Token(Token = "0x6000844")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

