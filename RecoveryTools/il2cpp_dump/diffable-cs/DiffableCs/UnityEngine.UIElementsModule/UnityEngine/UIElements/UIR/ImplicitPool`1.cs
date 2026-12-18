namespace UnityEngine.UIElements.UIR;

[Token(Token = "0x2000529")]
internal class ImplicitPool
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001147")]
	private readonly int m_StartCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001148")]
	private readonly int m_MaxCapacity; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4001149")]
	private Func<T> m_CreateAction; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400114A")]
	private Action<T> m_ResetAction; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400114B")]
	private List<T> m_List; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400114C")]
	private int m_UsedCount; //Field offset: 0x0

	[Address(RVA = "0xFFBAA8", Offset = "0xFFBAA8", Length = "0x10C")]
	[Token(Token = "0x60024FB")]
	public ImplicitPool`1(Func<T> createAction, Action<T> resetAction, int startCapacity, int maxCapacity) { }

	[Address(RVA = "0xFFBBB4", Offset = "0xFFBBB4", Length = "0x154")]
	[Token(Token = "0x60024FC")]
	public T Get() { }

	[Address(RVA = "0xFFBD08", Offset = "0xFFBD08", Length = "0xE8")]
	[Token(Token = "0x60024FD")]
	public void ReturnAll() { }

}

