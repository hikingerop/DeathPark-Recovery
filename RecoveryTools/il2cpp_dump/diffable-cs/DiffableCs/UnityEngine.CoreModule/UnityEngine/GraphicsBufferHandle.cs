namespace UnityEngine;

[IsReadOnly]
[NativeClass("GfxBufferID")]
[NativeHeader("Runtime/GfxDevice/GfxDeviceTypes.h")]
[Token(Token = "0x20000D4")]
public struct GraphicsBufferHandle : IEquatable<GraphicsBufferHandle>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400025C")]
	public readonly uint value; //Field offset: 0x0

	[Address(RVA = "0x1A0BE10", Offset = "0x1A0BE10", Length = "0x78")]
	[Token(Token = "0x60004D7")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A0BE88", Offset = "0x1A0BE88", Length = "0x10")]
	[Token(Token = "0x60004D8")]
	public override bool Equals(GraphicsBufferHandle other) { }

	[Address(RVA = "0x1A0BE08", Offset = "0x1A0BE08", Length = "0x8")]
	[Token(Token = "0x60004D6")]
	public virtual int GetHashCode() { }

}

