namespace UnityEngine.Rendering;

[NativeClass("BatchMaterialID")]
[NativeHeader("Runtime/Camera/BatchRendererGroup.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x2000341")]
public struct BatchMaterialID : IEquatable<BatchMaterialID>
{
	[Token(Token = "0x4000A3D")]
	public static readonly BatchMaterialID Null; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A3E")]
	public uint value; //Field offset: 0x0

	[Address(RVA = "0x1A6A8FC", Offset = "0x1A6A8FC", Length = "0x48")]
	[Token(Token = "0x6001267")]
	private static BatchMaterialID() { }

	[Address(RVA = "0x1A6A844", Offset = "0x1A6A844", Length = "0xA8")]
	[Token(Token = "0x6001265")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A6A8EC", Offset = "0x1A6A8EC", Length = "0x10")]
	[Token(Token = "0x6001266")]
	public override bool Equals(BatchMaterialID other) { }

	[Address(RVA = "0x1A6A83C", Offset = "0x1A6A83C", Length = "0x8")]
	[Token(Token = "0x6001264")]
	public virtual int GetHashCode() { }

}

