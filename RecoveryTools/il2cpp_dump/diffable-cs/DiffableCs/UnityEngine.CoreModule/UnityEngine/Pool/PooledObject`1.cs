namespace UnityEngine.Pool;

[Token(Token = "0x2000295")]
public struct PooledObject : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006EA")]
	private readonly T m_ToReturn; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40006EB")]
	private readonly IObjectPool<T> m_Pool; //Field offset: 0x0

	[Address(RVA = "0x103173C", Offset = "0x103173C", Length = "0x8")]
	[Token(Token = "0x6000D9B")]
	public PooledObject`1(T value, IObjectPool<T> pool) { }

	[Address(RVA = "0x1031744", Offset = "0x1031744", Length = "0xB0")]
	[Token(Token = "0x6000D9C")]
	private override void System.IDisposable.Dispose() { }

}

