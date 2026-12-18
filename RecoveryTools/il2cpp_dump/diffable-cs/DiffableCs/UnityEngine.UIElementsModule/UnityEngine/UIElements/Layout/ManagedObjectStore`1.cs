namespace UnityEngine.UIElements.Layout;

[Token(Token = "0x2000587")]
internal class ManagedObjectStore
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013CB")]
	private int m_Length; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013CC")]
	private readonly List<T[]> m_Chunks; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40013CD")]
	private readonly Queue<Int32> m_Free; //Field offset: 0x0

	[Address(RVA = "0x101A610", Offset = "0x101A610", Length = "0x108")]
	[Token(Token = "0x60026F7")]
	public ManagedObjectStore`1() { }

	[Address(RVA = "0x101A718", Offset = "0x101A718", Length = "0x7C")]
	[Token(Token = "0x60026F8")]
	public T GetValue(int index) { }

	[Address(RVA = "0x101A794", Offset = "0x101A794", Length = "0x22C")]
	[Token(Token = "0x60026F9")]
	public void UpdateValue(ref int index, T value) { }

}

