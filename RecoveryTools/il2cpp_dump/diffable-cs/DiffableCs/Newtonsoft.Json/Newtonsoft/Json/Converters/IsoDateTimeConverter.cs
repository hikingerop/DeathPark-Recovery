namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000102")]
public class IsoDateTimeConverter : DateTimeConverterBase
{
	[Token(Token = "0x4000399")]
	private const string DefaultDateTimeFormat = "yyyy'-'MM'-'dd'T'HH':'mm':'ss.FFFFFFFK"; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400039A")]
	private DateTimeStyles _dateTimeStyles; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Nullable(2)]
	[Token(Token = "0x400039B")]
	private string _dateTimeFormat; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Nullable(2)]
	[Token(Token = "0x400039C")]
	private CultureInfo _culture; //Field offset: 0x20

	[Token(Token = "0x17000155")]
	public CultureInfo Culture
	{
		[Address(RVA = "0x138D6B8", Offset = "0x138D6B8", Length = "0x68")]
		[Token(Token = "0x6000819")]
		 get { } //Length: 104
		[Address(RVA = "0x138D720", Offset = "0x138D720", Length = "0x8")]
		[Token(Token = "0x600081A")]
		 set { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000154")]
	public string DateTimeFormat
	{
		[Address(RVA = "0x138D658", Offset = "0x138D658", Length = "0x24")]
		[NullableContext(2)]
		[Token(Token = "0x6000817")]
		 get { } //Length: 36
		[Address(RVA = "0x138D67C", Offset = "0x138D67C", Length = "0x3C")]
		[NullableContext(2)]
		[Token(Token = "0x6000818")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000153")]
	public DateTimeStyles DateTimeStyles
	{
		[Address(RVA = "0x138D648", Offset = "0x138D648", Length = "0x8")]
		[Token(Token = "0x6000815")]
		 get { } //Length: 8
		[Address(RVA = "0x138D650", Offset = "0x138D650", Length = "0x8")]
		[Token(Token = "0x6000816")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x138DE9C", Offset = "0x138DE9C", Length = "0x10")]
	[Token(Token = "0x600081D")]
	public IsoDateTimeConverter() { }

	[Address(RVA = "0x138D6B8", Offset = "0x138D6B8", Length = "0x68")]
	[Token(Token = "0x6000819")]
	public CultureInfo get_Culture() { }

	[Address(RVA = "0x138D658", Offset = "0x138D658", Length = "0x24")]
	[NullableContext(2)]
	[Token(Token = "0x6000817")]
	public string get_DateTimeFormat() { }

	[Address(RVA = "0x138D648", Offset = "0x138D648", Length = "0x8")]
	[Token(Token = "0x6000815")]
	public DateTimeStyles get_DateTimeStyles() { }

	[Address(RVA = "0x138D990", Offset = "0x138D990", Length = "0x50C")]
	[Token(Token = "0x600081C")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138D720", Offset = "0x138D720", Length = "0x8")]
	[Token(Token = "0x600081A")]
	public void set_Culture(CultureInfo value) { }

	[Address(RVA = "0x138D67C", Offset = "0x138D67C", Length = "0x3C")]
	[NullableContext(2)]
	[Token(Token = "0x6000818")]
	public void set_DateTimeFormat(string value) { }

	[Address(RVA = "0x138D650", Offset = "0x138D650", Length = "0x8")]
	[Token(Token = "0x6000816")]
	public void set_DateTimeStyles(DateTimeStyles value) { }

	[Address(RVA = "0x138D728", Offset = "0x138D728", Length = "0x268")]
	[Token(Token = "0x600081B")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

