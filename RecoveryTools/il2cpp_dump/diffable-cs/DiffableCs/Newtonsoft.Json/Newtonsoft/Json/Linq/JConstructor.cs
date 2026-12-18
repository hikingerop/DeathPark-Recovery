namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000DE")]
public class JConstructor : JContainer
{
	[FieldOffset(Offset = "0x50")]
	[Nullable(2)]
	[Token(Token = "0x4000335")]
	private string _name; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000336")]
	private readonly List<JToken> _values; //Field offset: 0x58

	[Token(Token = "0x17000115")]
	protected virtual IList<JToken> ChildrenTokens
	{
		[Address(RVA = "0x1373D84", Offset = "0x1373D84", Length = "0x8")]
		[Token(Token = "0x600064C")]
		 get { } //Length: 8
	}

	[Nullable(2)]
	[Token(Token = "0x17000116")]
	public string Name
	{
		[Address(RVA = "0x1373DF0", Offset = "0x1373DF0", Length = "0x8")]
		[NullableContext(2)]
		[Token(Token = "0x600064E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000117")]
	public virtual JTokenType Type
	{
		[Address(RVA = "0x1373DF8", Offset = "0x1373DF8", Length = "0x8")]
		[Token(Token = "0x600064F")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1373E00", Offset = "0x1373E00", Length = "0xA4")]
	[Token(Token = "0x6000650")]
	internal JConstructor(JConstructor other, JsonCloneSettings settings) { }

	[Address(RVA = "0x1373EA4", Offset = "0x1373EA4", Length = "0x120")]
	[Token(Token = "0x6000651")]
	public JConstructor(string name) { }

	[Address(RVA = "0x1373FC4", Offset = "0x1373FC4", Length = "0x68")]
	[Token(Token = "0x6000652")]
	internal virtual JToken CloneToken(JsonCloneSettings settings = null) { }

	[Address(RVA = "0x1373D84", Offset = "0x1373D84", Length = "0x8")]
	[Token(Token = "0x600064C")]
	protected virtual IList<JToken> get_ChildrenTokens() { }

	[Address(RVA = "0x1373DF0", Offset = "0x1373DF0", Length = "0x8")]
	[NullableContext(2)]
	[Token(Token = "0x600064E")]
	public string get_Name() { }

	[Address(RVA = "0x1373DF8", Offset = "0x1373DF8", Length = "0x8")]
	[Token(Token = "0x600064F")]
	public virtual JTokenType get_Type() { }

	[Address(RVA = "0x1373D8C", Offset = "0x1373D8C", Length = "0x64")]
	[NullableContext(2)]
	[Token(Token = "0x600064D")]
	internal virtual int IndexOfItem(JToken item) { }

	[Address(RVA = "0x1374118", Offset = "0x1374118", Length = "0x1E4")]
	[Token(Token = "0x6000654")]
	public static JConstructor Load(JsonReader reader, JsonLoadSettings settings) { }

	[Address(RVA = "0x137402C", Offset = "0x137402C", Length = "0xEC")]
	[Token(Token = "0x6000653")]
	public virtual void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}

