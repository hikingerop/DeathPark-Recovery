namespace UnityEngine.ProBuilder;

[Token(Token = "0x200003B")]
internal sealed class ObjectPool : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C3")]
	private bool m_IsDisposed; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C4")]
	private Queue<T> m_Pool; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C5")]
	public int desiredSize; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C6")]
	public Func<T> constructor; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40000C7")]
	public Action<T> destructor; //Field offset: 0x0

	[Address(RVA = "0x10270F0", Offset = "0x10270F0", Length = "0x1DC")]
	[Token(Token = "0x60001F6")]
	public ObjectPool`1(int initialSize, int desiredSize, Func<T> constructor, Action<T> destructor, bool lazyInitialization = false) { }

	[Address(RVA = "0x10272CC", Offset = "0x10272CC", Length = "0xD8")]
	[Token(Token = "0x60001F7")]
	public T Dequeue() { }

	[Address(RVA = "0x10275B4", Offset = "0x10275B4", Length = "0x40")]
	[Token(Token = "0x60001FA")]
	public override void Dispose() { }

	[Address(RVA = "0x10275F4", Offset = "0x10275F4", Length = "0x38")]
	[Token(Token = "0x60001FB")]
	private void Dispose(bool disposing) { }

	[Address(RVA = "0x10274B8", Offset = "0x10274B8", Length = "0xFC")]
	[Token(Token = "0x60001F9")]
	public void Empty() { }

	[Address(RVA = "0x10273A4", Offset = "0x10273A4", Length = "0x114")]
	[Token(Token = "0x60001F8")]
	public void Enqueue(T obj) { }

}

