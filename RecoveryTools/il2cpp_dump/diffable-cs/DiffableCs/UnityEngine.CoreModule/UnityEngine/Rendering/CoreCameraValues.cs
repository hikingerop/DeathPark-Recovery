namespace UnityEngine.Rendering;

[Token(Token = "0x200030C")]
[UsedByNativeCode]
internal struct CoreCameraValues : IEquatable<CoreCameraValues>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40008F5")]
	private int filterMode; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x40008F6")]
	private uint cullingMask; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x40008F7")]
	private int instanceID; //Field offset: 0x8

	[Address(RVA = "0x1A61D5C", Offset = "0x1A61D5C", Length = "0x34")]
	[Token(Token = "0x6001164")]
	public override bool Equals(CoreCameraValues other) { }

	[Address(RVA = "0x1A61D90", Offset = "0x1A61D90", Length = "0x98")]
	[Token(Token = "0x6001165")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A61E28", Offset = "0x1A61E28", Length = "0x20")]
	[Token(Token = "0x6001166")]
	public virtual int GetHashCode() { }

}

