namespace Newtonsoft.Json.Linq;

[DefaultMember("Item")]
[Nullable(new IL2CPP_TYPE_U1[] {0, 1})]
[NullableContext(1)]
[Token(Token = "0x20000E9")]
internal class JPropertyKeyedCollection : Collection<JToken>
{
	[Token(Token = "0x400034C")]
	private static readonly IEqualityComparer<String> Comparer; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Nullable(new IL2CPP_TYPE_U1[] {2, 1, 1})]
	[Token(Token = "0x400034D")]
	private Dictionary<String, JToken> _dictionary; //Field offset: 0x18

	[Token(Token = "0x17000139")]
	public ICollection<String> Keys
	{
		[Address(RVA = "0x13788D4", Offset = "0x13788D4", Length = "0x58")]
		[Token(Token = "0x600070F")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x137B5C8", Offset = "0x137B5C8", Length = "0xA8")]
	[Token(Token = "0x6000711")]
	private static JPropertyKeyedCollection() { }

	[Address(RVA = "0x1377A40", Offset = "0x1377A40", Length = "0x90")]
	[Token(Token = "0x6000704")]
	public JPropertyKeyedCollection() { }

	[Address(RVA = "0x137AFE4", Offset = "0x137AFE4", Length = "0x70")]
	[Token(Token = "0x6000705")]
	private void AddKey(string key, JToken item) { }

	[Address(RVA = "0x137B0FC", Offset = "0x137B0FC", Length = "0x78")]
	[Token(Token = "0x6000706")]
	protected virtual void ClearItems() { }

	[Address(RVA = "0x1378814", Offset = "0x1378814", Length = "0xAC")]
	[Token(Token = "0x6000707")]
	public bool Contains(string key) { }

	[Address(RVA = "0x137B054", Offset = "0x137B054", Length = "0xA8")]
	[Token(Token = "0x6000708")]
	private void EnsureDictionary() { }

	[Address(RVA = "0x13788D4", Offset = "0x13788D4", Length = "0x58")]
	[Token(Token = "0x600070F")]
	public ICollection<String> get_Keys() { }

	[Address(RVA = "0x137B174", Offset = "0x137B174", Length = "0x80")]
	[Token(Token = "0x6000709")]
	private string GetKeyForItem(JToken item) { }

	[Address(RVA = "0x1377C4C", Offset = "0x1377C4C", Length = "0xA4")]
	[Token(Token = "0x6000710")]
	public int IndexOfReference(JToken t) { }

	[Address(RVA = "0x137B1F4", Offset = "0x137B1F4", Length = "0x78")]
	[Token(Token = "0x600070A")]
	protected virtual void InsertItem(int index, JToken item) { }

	[Address(RVA = "0x137B26C", Offset = "0x137B26C", Length = "0xF4")]
	[Token(Token = "0x600070B")]
	protected virtual void RemoveItem(int index) { }

	[Address(RVA = "0x137B360", Offset = "0x137B360", Length = "0x60")]
	[Token(Token = "0x600070C")]
	private void RemoveKey(string key) { }

	[Address(RVA = "0x137B3C0", Offset = "0x137B3C0", Length = "0x208")]
	[Token(Token = "0x600070D")]
	protected virtual void SetItem(int index, JToken item) { }

	[Address(RVA = "0x1377F74", Offset = "0x1377F74", Length = "0x78")]
	[Token(Token = "0x600070E")]
	public bool TryGetValue(string key, out JToken value) { }

}

