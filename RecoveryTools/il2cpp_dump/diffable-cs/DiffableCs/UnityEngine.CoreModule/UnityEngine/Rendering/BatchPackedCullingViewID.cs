namespace UnityEngine.Rendering;

[Token(Token = "0x2000348")]
public struct BatchPackedCullingViewID : IEquatable<BatchPackedCullingViewID>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000A5E")]
	internal ulong handle; //Field offset: 0x0

	[Address(RVA = "0x1A6AA54", Offset = "0x1A6AA54", Length = "0x10")]
	[Token(Token = "0x600126D")]
	public override bool Equals(BatchPackedCullingViewID other) { }

	[Address(RVA = "0x1A6AA64", Offset = "0x1A6AA64", Length = "0x78")]
	[Token(Token = "0x600126E")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1A6AA4C", Offset = "0x1A6AA4C", Length = "0x8")]
	[Token(Token = "0x600126C")]
	public virtual int GetHashCode() { }

}

