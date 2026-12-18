namespace UnityEngine.UIElements;

[Token(Token = "0x20003BF")]
internal struct TransformData : IStyleDataGroup<TransformData>, IEquatable<TransformData>
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000C7E")]
	public Rotate rotate; //Field offset: 0x0
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C7F")]
	public Scale scale; //Field offset: 0x18
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C80")]
	public TransformOrigin transformOrigin; //Field offset: 0x28
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x4000C81")]
	public Translate translate; //Field offset: 0x3C

	[Address(RVA = "0x1B7E734", Offset = "0x1B7E734", Length = "0x10")]
	[Token(Token = "0x6001C8C")]
	public override TransformData Copy() { }

	[Address(RVA = "0x1B7E744", Offset = "0x1B7E744", Length = "0x8")]
	[Token(Token = "0x6001C8D")]
	public override void CopyFrom(ref TransformData other) { }

	[Address(RVA = "0x1B7EA88", Offset = "0x1B7EA88", Length = "0x44")]
	[Token(Token = "0x6001C8F")]
	public override bool Equals(TransformData other) { }

	[Address(RVA = "0x1B7EACC", Offset = "0x1B7EACC", Length = "0xA0")]
	[Token(Token = "0x6001C90")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1B7EB6C", Offset = "0x1B7EB6C", Length = "0x54")]
	[Token(Token = "0x6001C91")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1B7E74C", Offset = "0x1B7E74C", Length = "0x178")]
	[Token(Token = "0x6001C8E")]
	public static bool op_Equality(TransformData lhs, TransformData rhs) { }

}

