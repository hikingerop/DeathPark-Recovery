namespace UnityEngine.UIElements;

[DefaultMember("Item")]
[Token(Token = "0x20001D5")]
internal class EventCallbackList
{
	[Token(Token = "0x400084E")]
	public static readonly EventCallbackList EmptyList; //Field offset: 0x0
	[Token(Token = "0x400084F")]
	private static readonly EventCallbackFunctorBase[] EmptyArray; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000850")]
	private EventCallbackFunctorBase[] m_Array; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000851")]
	private int m_Count; //Field offset: 0x18

	[Token(Token = "0x17000265")]
	public Span<EventCallbackFunctorBase> Span
	{
		[Address(RVA = "0x1C85604", Offset = "0x1C85604", Length = "0x68")]
		[Token(Token = "0x6000D59")]
		 get { } //Length: 104
	}

	[Address(RVA = "0x1C8566C", Offset = "0x1C8566C", Length = "0x84")]
	[Token(Token = "0x6000D5B")]
	private static EventCallbackList() { }

	[Address(RVA = "0x1C85124", Offset = "0x1C85124", Length = "0x6C")]
	[Token(Token = "0x6000D53")]
	public EventCallbackList() { }

	[Address(RVA = "0x1C850A8", Offset = "0x1C850A8", Length = "0x7C")]
	[Token(Token = "0x6000D54")]
	public EventCallbackList(EventCallbackList source) { }

	[Address(RVA = "0x1C85518", Offset = "0x1C85518", Length = "0xEC")]
	[Token(Token = "0x6000D57")]
	public void Add(EventCallbackFunctorBase item) { }

	[Address(RVA = "0x1C85190", Offset = "0x1C85190", Length = "0xC0")]
	[Token(Token = "0x6000D58")]
	public void AddRange(EventCallbackList list) { }

	[Address(RVA = "0x1C852C4", Offset = "0x1C852C4", Length = "0x28")]
	[Token(Token = "0x6000D5A")]
	public void Clear() { }

	[Address(RVA = "0x1C85368", Offset = "0x1C85368", Length = "0xAC")]
	[Token(Token = "0x6000D55")]
	public EventCallbackFunctorBase Find(long eventTypeId, Delegate callback) { }

	[Address(RVA = "0x1C85604", Offset = "0x1C85604", Length = "0x68")]
	[Token(Token = "0x6000D59")]
	public Span<EventCallbackFunctorBase> get_Span() { }

	[Address(RVA = "0x1C85414", Offset = "0x1C85414", Length = "0x104")]
	[Token(Token = "0x6000D56")]
	public bool Remove(long eventTypeId, Delegate callback, out EventCallbackFunctorBase removedFunctor) { }

}

