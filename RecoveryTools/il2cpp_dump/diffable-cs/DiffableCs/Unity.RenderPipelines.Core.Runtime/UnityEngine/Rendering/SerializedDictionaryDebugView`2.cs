namespace UnityEngine.Rendering;

[Token(Token = "0x2000064")]
internal sealed class SerializedDictionaryDebugView
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000143")]
	private IDictionary<K, V> dict; //Field offset: 0x0

	[DebuggerBrowsable(DebuggerBrowsableState::RootHidden (3))]
	[Token(Token = "0x17000044")]
	public KeyValuePair<K, V>[] Items
	{
		[Address(RVA = "0x104A290", Offset = "0x104A290", Length = "0x168")]
		[Token(Token = "0x60004E1")]
		 get { } //Length: 360
	}

	[Address(RVA = "0x104A25C", Offset = "0x104A25C", Length = "0x34")]
	[Token(Token = "0x60004E0")]
	public SerializedDictionaryDebugView`2(IDictionary<K, V> dictionary) { }

	[Address(RVA = "0x104A290", Offset = "0x104A290", Length = "0x168")]
	[Token(Token = "0x60004E1")]
	public KeyValuePair<K, V>[] get_Items() { }

}

