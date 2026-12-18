namespace UnityEngine.UIElements;

[Token(Token = "0x20001B1")]
public struct EventDispatcherGate : IDisposable, IEquatable<EventDispatcherGate>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40007F9")]
	private readonly EventDispatcher m_Dispatcher; //Field offset: 0x0

	[Address(RVA = "0x1C810B0", Offset = "0x1C810B0", Length = "0x68")]
	[Token(Token = "0x6000C92")]
	public EventDispatcherGate(EventDispatcher d) { }

	[Address(RVA = "0x1C8112C", Offset = "0x1C8112C", Length = "0x14")]
	[Token(Token = "0x6000C93")]
	public override void Dispose() { }

	[Address(RVA = "0x1C812D0", Offset = "0x1C812D0", Length = "0xC")]
	[Token(Token = "0x6000C94")]
	public override bool Equals(EventDispatcherGate other) { }

	[Address(RVA = "0x1C812DC", Offset = "0x1C812DC", Length = "0x80")]
	[Token(Token = "0x6000C95")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1C8135C", Offset = "0x1C8135C", Length = "0x18")]
	[Token(Token = "0x6000C96")]
	public virtual int GetHashCode() { }

}

