namespace Newtonsoft.Json.Converters;

[Token(Token = "0x20000FA")]
public abstract class DateTimeConverterBase : JsonConverter
{

	[Address(RVA = "0x138AFBC", Offset = "0x138AFBC", Length = "0x8")]
	[Token(Token = "0x60007F9")]
	protected DateTimeConverterBase() { }

	[Address(RVA = "0x138AE60", Offset = "0x138AE60", Length = "0x15C")]
	[NullableContext(1)]
	[Token(Token = "0x60007F8")]
	public virtual bool CanConvert(Type objectType) { }

}

