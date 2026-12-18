namespace UnityEngine.Timeline;

[DefaultMember("Item")]
[Token(Token = "0x2000045")]
internal struct MarkerList : ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x0")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x400012A")]
	private List<ScriptableObject> m_Objects; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[HideInInspector]
	[Token(Token = "0x400012B")]
	private List<IMarker> m_Cache; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400012C")]
	private bool m_CacheDirty; //Field offset: 0x10
	[FieldOffset(Offset = "0x11")]
	[Token(Token = "0x400012D")]
	private bool m_HasNotifications; //Field offset: 0x11

	[Token(Token = "0x170000BD")]
	public int Count
	{
		[Address(RVA = "0x19B2BF0", Offset = "0x19B2BF0", Length = "0x50")]
		[Token(Token = "0x6000289")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000BE")]
	public IMarker Item
	{
		[Address(RVA = "0x19B2C48", Offset = "0x19B2C48", Length = "0x74")]
		[Token(Token = "0x600028A")]
		 get { } //Length: 116
	}

	[Token(Token = "0x170000BC")]
	public List<IMarker> markers
	{
		[Address(RVA = "0x19BE234", Offset = "0x19BE234", Length = "0x18")]
		[Token(Token = "0x6000281")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x19B6D90", Offset = "0x19B6D90", Length = "0xD0")]
	[Token(Token = "0x6000282")]
	public MarkerList(int capacity) { }

	[Address(RVA = "0x19B398C", Offset = "0x19B398C", Length = "0xA4")]
	[Token(Token = "0x6000283")]
	public void Add(ScriptableObject item) { }

	[Address(RVA = "0x19BE24C", Offset = "0x19BE24C", Length = "0x2F4")]
	[Token(Token = "0x6000290")]
	private void BuildCache() { }

	[Address(RVA = "0x19B38E4", Offset = "0x19B38E4", Length = "0xA0")]
	[Token(Token = "0x6000286")]
	public void Clear() { }

	[Address(RVA = "0x19BE540", Offset = "0x19BE540", Length = "0x58")]
	[Token(Token = "0x6000287")]
	public bool Contains(ScriptableObject item) { }

	[Address(RVA = "0x19B2704", Offset = "0x19B2704", Length = "0x2EC")]
	[Token(Token = "0x600028C")]
	public IMarker CreateMarker(Type type, double time, TrackAsset owner) { }

	[Address(RVA = "0x19B2BF0", Offset = "0x19B2BF0", Length = "0x50")]
	[Token(Token = "0x6000289")]
	public int get_Count() { }

	[Address(RVA = "0x19B2C48", Offset = "0x19B2C48", Length = "0x74")]
	[Token(Token = "0x600028A")]
	public IMarker get_Item(int idx) { }

	[Address(RVA = "0x19BE234", Offset = "0x19BE234", Length = "0x18")]
	[Token(Token = "0x6000281")]
	public List<IMarker> get_markers() { }

	[Address(RVA = "0x19B2BD8", Offset = "0x19B2BD8", Length = "0x18")]
	[Token(Token = "0x6000288")]
	public IEnumerable<IMarker> GetMarkers() { }

	[Address(RVA = "0x19BE598", Offset = "0x19BE598", Length = "0x8")]
	[Token(Token = "0x600028B")]
	public List<ScriptableObject> GetRawMarkerList() { }

	[Address(RVA = "0x19B6D78", Offset = "0x19B6D78", Length = "0x18")]
	[Token(Token = "0x600028D")]
	public bool HasNotifications() { }

	[Address(RVA = "0x19B29F8", Offset = "0x19B29F8", Length = "0x1E0")]
	[Token(Token = "0x6000284")]
	public bool Remove(IMarker item) { }

	[Address(RVA = "0x19B3A60", Offset = "0x19B3A60", Length = "0xBC")]
	[Token(Token = "0x6000285")]
	public bool Remove(ScriptableObject item, TimelineAsset timelineAsset, PlayableAsset thingToDirty) { }

	[Address(RVA = "0x19BE5A4", Offset = "0x19BE5A4", Length = "0xC")]
	[Token(Token = "0x600028F")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnAfterDeserialize() { }

	[Address(RVA = "0x19BE5A0", Offset = "0x19BE5A0", Length = "0x4")]
	[Token(Token = "0x600028E")]
	private override void UnityEngine.ISerializationCallbackReceiver.OnBeforeSerialize() { }

}

