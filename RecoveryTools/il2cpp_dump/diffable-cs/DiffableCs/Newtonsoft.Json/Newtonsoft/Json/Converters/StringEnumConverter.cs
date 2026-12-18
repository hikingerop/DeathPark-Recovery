namespace Newtonsoft.Json.Converters;

[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000106")]
public class StringEnumConverter : JsonConverter
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x10")]
	[Nullable(2)]
	[Token(Token = "0x40003A2")]
	private NamingStrategy <NamingStrategy>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40003A3")]
	private bool <AllowIntegerValues>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000158")]
	public bool AllowIntegerValues
	{
		[Address(RVA = "0x138FB1C", Offset = "0x138FB1C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000835")]
		 get { } //Length: 8
		[Address(RVA = "0x138FB24", Offset = "0x138FB24", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000836")]
		 set { } //Length: 8
	}

	[Obsolete("StringEnumConverter.CamelCaseText is obsolete. Set StringEnumConverter.NamingStrategy with CamelCaseNamingStrategy instead.")]
	[Token(Token = "0x17000156")]
	public bool CamelCaseText
	{
		[Address(RVA = "0x138F9C0", Offset = "0x138F9C0", Length = "0x7C")]
		[Token(Token = "0x6000831")]
		 get { } //Length: 124
		[Address(RVA = "0x138FA3C", Offset = "0x138FA3C", Length = "0xD0")]
		[Token(Token = "0x6000832")]
		 set { } //Length: 208
	}

	[Nullable(2)]
	[Token(Token = "0x17000157")]
	public NamingStrategy NamingStrategy
	{
		[Address(RVA = "0x138FB0C", Offset = "0x138FB0C", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000833")]
		 get { } //Length: 8
		[Address(RVA = "0x138FB14", Offset = "0x138FB14", Length = "0x8")]
		[CompilerGenerated]
		[NullableContext(2)]
		[Token(Token = "0x6000834")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x138FB2C", Offset = "0x138FB2C", Length = "0x10")]
	[Token(Token = "0x6000837")]
	public StringEnumConverter() { }

	[Address(RVA = "0x138FB3C", Offset = "0x138FB3C", Length = "0x74")]
	[Obsolete("StringEnumConverter(bool) is obsolete. Create a converter with StringEnumConverter(NamingStrategy, bool) instead.")]
	[Token(Token = "0x6000838")]
	public StringEnumConverter(bool camelCaseText) { }

	[Address(RVA = "0x138FBB0", Offset = "0x138FBB0", Length = "0x38")]
	[Token(Token = "0x6000839")]
	public StringEnumConverter(NamingStrategy namingStrategy, bool allowIntegerValues = true) { }

	[Address(RVA = "0x138FBE8", Offset = "0x138FBE8", Length = "0xA8")]
	[Token(Token = "0x600083A")]
	public StringEnumConverter(Type namingStrategyType) { }

	[Address(RVA = "0x138FC90", Offset = "0x138FC90", Length = "0xB4")]
	[Token(Token = "0x600083B")]
	public StringEnumConverter(Type namingStrategyType, Object[] namingStrategyParameters) { }

	[Address(RVA = "0x138FD44", Offset = "0x138FD44", Length = "0xC0")]
	[Token(Token = "0x600083C")]
	public StringEnumConverter(Type namingStrategyType, Object[] namingStrategyParameters, bool allowIntegerValues) { }

	[Address(RVA = "0x1390484", Offset = "0x1390484", Length = "0x78")]
	[Token(Token = "0x600083F")]
	public virtual bool CanConvert(Type objectType) { }

	[Address(RVA = "0x138FB1C", Offset = "0x138FB1C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000835")]
	public bool get_AllowIntegerValues() { }

	[Address(RVA = "0x138F9C0", Offset = "0x138F9C0", Length = "0x7C")]
	[Token(Token = "0x6000831")]
	public bool get_CamelCaseText() { }

	[Address(RVA = "0x138FB0C", Offset = "0x138FB0C", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000833")]
	public NamingStrategy get_NamingStrategy() { }

	[Address(RVA = "0x138FFFC", Offset = "0x138FFFC", Length = "0x488")]
	[Token(Token = "0x600083E")]
	public virtual object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer) { }

	[Address(RVA = "0x138FB24", Offset = "0x138FB24", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000836")]
	public void set_AllowIntegerValues(bool value) { }

	[Address(RVA = "0x138FA3C", Offset = "0x138FA3C", Length = "0xD0")]
	[Token(Token = "0x6000832")]
	public void set_CamelCaseText(bool value) { }

	[Address(RVA = "0x138FB14", Offset = "0x138FB14", Length = "0x8")]
	[CompilerGenerated]
	[NullableContext(2)]
	[Token(Token = "0x6000834")]
	public void set_NamingStrategy(NamingStrategy value) { }

	[Address(RVA = "0x138FE04", Offset = "0x138FE04", Length = "0x1F8")]
	[Token(Token = "0x600083D")]
	public virtual void WriteJson(JsonWriter writer, object value, JsonSerializer serializer) { }

}

