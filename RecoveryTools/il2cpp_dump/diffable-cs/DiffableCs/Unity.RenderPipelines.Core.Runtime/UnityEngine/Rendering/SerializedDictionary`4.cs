namespace UnityEngine.Rendering;

[Token(Token = "0x2000066")]
public abstract class SerializedDictionary : Dictionary<K, V>, ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000144")]
	private List<SK> m_Keys; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000145")]
	private List<SV> m_Values; //Field offset: 0x0

	[Address(RVA = "0x104AD9C", Offset = "0x104AD9C", Length = "0xA8")]
	[Token(Token = "0x60004ED")]
	protected SerializedDictionary`4() { }

	[Token(Token = "0x60004E9")]
	public abstract K DeserializeKey(SK serializedKey) { }

	[Token(Token = "0x60004EA")]
	public abstract V DeserializeValue(SV serializedValue) { }

	[Address(RVA = "0x104AB2C", Offset = "0x104AB2C", Length = "0x270")]
	[Token(Token = "0x60004EC")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x104A4E8", Offset = "0x104A4E8", Length = "0x644")]
	[Token(Token = "0x60004EB")]
	public override void OnBeforeSerialize() { }

	[Token(Token = "0x60004E7")]
	public abstract SK SerializeKey(K key) { }

	[Token(Token = "0x60004E8")]
	public abstract SV SerializeValue(V value) { }

}

