namespace UnityEngine.Rendering;

[NativeClass("BatchMeshID")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000342")]
public struct BatchMeshID : IEquatable<BatchMeshID>
{
	[Token(Token = "0x4000A3F")]
	public static readonly BatchMeshID Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A40")]
	public uint value; //Field offset: 0x0

	[Address(RVA = "0x1A6AA04", Offset = "0x1A6AA04", Length = "0x48")]
	[Token(Token = "0x600126B")]
	private static BatchMeshID() { }

	[Address(RVA = "0x1A6A94C", Offset = "0x1A6A94C", Length = "0xA8")]
	[Token(Token = "0x6001269")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A6A9F4", Offset = "0x1A6A9F4", Length = "0x10")]
	[Token(Token = "0x600126A")]
	public override bool Equals(BatchMeshID other) { }

	[Address(RVA = "0x1A6A944", Offset = "0x1A6A944", Length = "0x8")]
	[Token(Token = "0x6001268")]
	public virtual int GetHashCode() { }

}

