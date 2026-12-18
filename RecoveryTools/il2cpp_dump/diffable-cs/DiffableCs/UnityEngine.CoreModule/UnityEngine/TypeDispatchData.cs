namespace UnityEngine;

[Token(Token = "0x200012F")]
internal struct TypeDispatchData : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000557")]
	public Object[] changed; //Field offset: 0x0
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000558")]
	public NativeArray<Int32> changedID; //Field offset: 0x8
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000559")]
	public NativeArray<Int32> destroyedID; //Field offset: 0x18

	[Address(RVA = "0x1A27B44", Offset = "0x1A27B44", Length = "0x5C")]
	[Token(Token = "0x6000908")]
	public override void Dispose() { }

}

