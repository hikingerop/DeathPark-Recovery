namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x20000DD")]
public class JArray : JContainer, IList<JToken>, ICollection<JToken>, IEnumerable<JToken>, IEnumerable
{
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x4000334")]
	private readonly List<JToken> _values; //Field offset: 0x50

	[Token(Token = "0x17000111")]
	protected virtual IList<JToken> ChildrenTokens
	{
		[Address(RVA = "0x13730B8", Offset = "0x13730B8", Length = "0x8")]
		[Token(Token = "0x6000637")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000114")]
	public override bool IsReadOnly
	{
		[Address(RVA = "0x1373D6C", Offset = "0x1373D6C", Length = "0x8")]
		[Token(Token = "0x600064A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000113")]
	public override JToken Item
	{
		[Address(RVA = "0x1373BD8", Offset = "0x1373BD8", Length = "0x10")]
		[Token(Token = "0x600063F")]
		 get { } //Length: 16
		[Address(RVA = "0x1373BE8", Offset = "0x1373BE8", Length = "0x10")]
		[Token(Token = "0x6000640")]
		 set { } //Length: 16
	}

	[Token(Token = "0x17000112")]
	public virtual JTokenType Type
	{
		[Address(RVA = "0x13730C0", Offset = "0x13730C0", Length = "0x8")]
		[Token(Token = "0x6000638")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x13730C8", Offset = "0x13730C8", Length = "0x78")]
	[Token(Token = "0x6000639")]
	public JArray() { }

	[Address(RVA = "0x1373198", Offset = "0x1373198", Length = "0x90")]
	[Token(Token = "0x600063A")]
	internal JArray(JArray other, JsonCloneSettings settings) { }

	[Address(RVA = "0x1373560", Offset = "0x1373560", Length = "0x94")]
	[Token(Token = "0x600063B")]
	public JArray(object content) { }

	[Address(RVA = "0x1373D2C", Offset = "0x1373D2C", Length = "0x10")]
	[Token(Token = "0x6000646")]
	public override void Add(JToken item) { }

	[Address(RVA = "0x1373D3C", Offset = "0x1373D3C", Length = "0x10")]
	[Token(Token = "0x6000647")]
	public override void Clear() { }

	[Address(RVA = "0x13735F4", Offset = "0x13735F4", Length = "0x68")]
	[Token(Token = "0x600063C")]
	internal virtual JToken CloneToken(JsonCloneSettings settings = null) { }

	[Address(RVA = "0x1373D4C", Offset = "0x1373D4C", Length = "0x10")]
	[Token(Token = "0x6000648")]
	public override bool Contains(JToken item) { }

	[Address(RVA = "0x1373D5C", Offset = "0x1373D5C", Length = "0x10")]
	[Token(Token = "0x6000649")]
	public override void CopyTo(JToken[] array, int arrayIndex) { }

	[Address(RVA = "0x13730B8", Offset = "0x13730B8", Length = "0x8")]
	[Token(Token = "0x6000637")]
	protected virtual IList<JToken> get_ChildrenTokens() { }

	[Address(RVA = "0x1373D6C", Offset = "0x1373D6C", Length = "0x8")]
	[Token(Token = "0x600064A")]
	public override bool get_IsReadOnly() { }

	[Address(RVA = "0x1373BD8", Offset = "0x1373BD8", Length = "0x10")]
	[Token(Token = "0x600063F")]
	public override JToken get_Item(int index) { }

	[Address(RVA = "0x13730C0", Offset = "0x13730C0", Length = "0x8")]
	[Token(Token = "0x6000638")]
	public virtual JTokenType get_Type() { }

	[Address(RVA = "0x1373C94", Offset = "0x1373C94", Length = "0x98")]
	[Token(Token = "0x6000645")]
	public override IEnumerator<JToken> GetEnumerator() { }

	[Address(RVA = "0x1373C5C", Offset = "0x1373C5C", Length = "0x10")]
	[Token(Token = "0x6000642")]
	public override int IndexOf(JToken item) { }

	[Address(RVA = "0x1373BF8", Offset = "0x1373BF8", Length = "0x64")]
	[NullableContext(2)]
	[Token(Token = "0x6000641")]
	internal virtual int IndexOfItem(JToken item) { }

	[Address(RVA = "0x1373C6C", Offset = "0x1373C6C", Length = "0x18")]
	[Token(Token = "0x6000643")]
	public override void Insert(int index, JToken item) { }

	[Address(RVA = "0x137365C", Offset = "0x137365C", Length = "0x1A0")]
	[Token(Token = "0x600063D")]
	public static JArray Load(JsonReader reader, JsonLoadSettings settings) { }

	[Address(RVA = "0x1373D74", Offset = "0x1373D74", Length = "0x10")]
	[Token(Token = "0x600064B")]
	public override bool Remove(JToken item) { }

	[Address(RVA = "0x1373C84", Offset = "0x1373C84", Length = "0x10")]
	[Token(Token = "0x6000644")]
	public override void RemoveAt(int index) { }

	[Address(RVA = "0x1373BE8", Offset = "0x1373BE8", Length = "0x10")]
	[Token(Token = "0x6000640")]
	public override void set_Item(int index, JToken value) { }

	[Address(RVA = "0x1373AF8", Offset = "0x1373AF8", Length = "0xE0")]
	[Token(Token = "0x600063E")]
	public virtual void WriteTo(JsonWriter writer, JsonConverter[] converters) { }

}

