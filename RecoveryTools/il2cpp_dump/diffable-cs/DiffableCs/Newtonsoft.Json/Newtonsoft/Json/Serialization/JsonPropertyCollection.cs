namespace Newtonsoft.Json.Serialization;

[Nullable(new IL2CPP_TYPE_U1[] {0, 1, 1})]
[NullableContext(1)]
[Token(Token = "0x20000C4")]
public class JsonPropertyCollection : KeyedCollection<String, JsonProperty>
{
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40002FD")]
	private readonly Type _type; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40002FE")]
	private readonly List<JsonProperty> _list; //Field offset: 0x38

	[Address(RVA = "0x13581FC", Offset = "0x13581FC", Length = "0x164")]
	[Token(Token = "0x6000526")]
	public JsonPropertyCollection(Type type) { }

	[Address(RVA = "0x1359C64", Offset = "0x1359C64", Length = "0x2B0")]
	[Token(Token = "0x6000528")]
	public void AddProperty(JsonProperty property) { }

	[Address(RVA = "0x1359F14", Offset = "0x1359F14", Length = "0x40")]
	[Token(Token = "0x6000529")]
	public JsonProperty GetClosestMatchProperty(string propertyName) { }

	[Address(RVA = "0x1359C50", Offset = "0x1359C50", Length = "0x14")]
	[Token(Token = "0x6000527")]
	protected virtual string GetKeyForItem(JsonProperty item) { }

	[Address(RVA = "0x1359F54", Offset = "0x1359F54", Length = "0xF8")]
	[Token(Token = "0x600052B")]
	public JsonProperty GetProperty(string propertyName, StringComparison comparisonType) { }

	[Address(RVA = "0x135A04C", Offset = "0x135A04C", Length = "0xDC")]
	[Token(Token = "0x600052A")]
	private bool TryGetProperty(string key, out JsonProperty item) { }

}

