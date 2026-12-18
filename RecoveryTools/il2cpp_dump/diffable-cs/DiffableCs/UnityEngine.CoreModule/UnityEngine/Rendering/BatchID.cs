namespace UnityEngine.Rendering;

[NativeClass("BatchID")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000340")]
public struct BatchID : IEquatable<BatchID>
{
	[Token(Token = "0x4000A3B")]
	public static readonly BatchID Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A3C")]
	public uint value; //Field offset: 0x0

	[Address(RVA = "0x1A6A7F4", Offset = "0x1A6A7F4", Length = "0x48")]
	[Token(Token = "0x6001263")]
	private static BatchID() { }

	[Address(RVA = "0x1A6A73C", Offset = "0x1A6A73C", Length = "0xA8")]
	[Token(Token = "0x6001261")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A6A7E4", Offset = "0x1A6A7E4", Length = "0x10")]
	[Token(Token = "0x6001262")]
	public override bool Equals(BatchID other) { }

	[Address(RVA = "0x1A6A734", Offset = "0x1A6A734", Length = "0x8")]
	[Token(Token = "0x6001260")]
	public virtual int GetHashCode() { }

}

