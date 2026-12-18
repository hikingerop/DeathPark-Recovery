namespace System.Threading;

[ReflectionBlocked]
[Token(Token = "0x20001E8")]
public struct LockHolder : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000924")]
	private Lock _lock; //Field offset: 0x0

	[Address(RVA = "0x12FB0E0", Offset = "0x12FB0E0", Length = "0x18")]
	[Token(Token = "0x6001161")]
	public override void Dispose() { }

	[Address(RVA = "0x12FB0B4", Offset = "0x12FB0B4", Length = "0x24")]
	[Token(Token = "0x6001160")]
	public static LockHolder Hold(Lock l) { }

}

