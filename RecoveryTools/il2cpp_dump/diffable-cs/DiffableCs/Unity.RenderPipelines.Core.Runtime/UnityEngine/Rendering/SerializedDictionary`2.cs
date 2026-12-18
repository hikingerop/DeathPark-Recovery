namespace UnityEngine.Rendering;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(SerializedDictionaryDebugView`2))]
[Token(Token = "0x2000065")]
public class SerializedDictionary : SerializedDictionary<K, V, K, V>
{

	[Address(RVA = "0x104A4D8", Offset = "0x104A4D8", Length = "0x10")]
	[Token(Token = "0x60004E6")]
	public SerializedDictionary`2() { }

	[Address(RVA = "0x104A468", Offset = "0x104A468", Length = "0x38")]
	[Token(Token = "0x60004E4")]
	public virtual K DeserializeKey(K key) { }

	[Address(RVA = "0x104A4A0", Offset = "0x104A4A0", Length = "0x38")]
	[Token(Token = "0x60004E5")]
	public virtual V DeserializeValue(V val) { }

	[Address(RVA = "0x104A3F8", Offset = "0x104A3F8", Length = "0x38")]
	[Token(Token = "0x60004E2")]
	public virtual K SerializeKey(K key) { }

	[Address(RVA = "0x104A430", Offset = "0x104A430", Length = "0x38")]
	[Token(Token = "0x60004E3")]
	public virtual V SerializeValue(V val) { }

}

