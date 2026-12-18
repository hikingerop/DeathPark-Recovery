namespace UnityEngine;

[Token(Token = "0x2000130")]
internal struct TransformDispatchData : IDisposable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400055A")]
	public NativeArray<Int32> transformedID; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400055B")]
	public NativeArray<Int32> parentID; //Field offset: 0x10
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400055C")]
	public NativeArray<Matrix4x4> localToWorldMatrices; //Field offset: 0x20
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x400055D")]
	public NativeArray<Vector3> positions; //Field offset: 0x30
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400055E")]
	public NativeArray<Quaternion> rotations; //Field offset: 0x40
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400055F")]
	public NativeArray<Vector3> scales; //Field offset: 0x50

	[Address(RVA = "0x1A27BA0", Offset = "0x1A27BA0", Length = "0xD0")]
	[Token(Token = "0x6000909")]
	public override void Dispose() { }

}

