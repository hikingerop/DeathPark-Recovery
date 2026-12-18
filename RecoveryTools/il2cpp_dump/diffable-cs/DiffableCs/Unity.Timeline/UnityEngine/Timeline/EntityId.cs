namespace UnityEngine.Timeline;

[Token(Token = "0x2000051")]
internal struct EntityId : IComparable<EntityId>
{
	[Token(Token = "0x4000136")]
	public static readonly EntityId None; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000135")]
	public int m_Value; //Field offset: 0x0

	[Address(RVA = "0x19BFD74", Offset = "0x19BFD74", Length = "0x4C")]
	[Token(Token = "0x60002C3")]
	private static EntityId() { }

	[Address(RVA = "0x19BFD1C", Offset = "0x19BFD1C", Length = "0x50")]
	[Token(Token = "0x60002C1")]
	internal static EntityId AllocateNextLowestEntityId() { }

	[Address(RVA = "0x19BFD6C", Offset = "0x19BFD6C", Length = "0x8")]
	[Token(Token = "0x60002C2")]
	public override int CompareTo(EntityId other) { }

	[Address(RVA = "0x19BFD14", Offset = "0x19BFD14", Length = "0x4")]
	[Token(Token = "0x60002BF")]
	public static int op_Implicit(EntityId entityId) { }

	[Address(RVA = "0x19BFD18", Offset = "0x19BFD18", Length = "0x4")]
	[Token(Token = "0x60002C0")]
	public static EntityId op_Implicit(int instanceId) { }

}

