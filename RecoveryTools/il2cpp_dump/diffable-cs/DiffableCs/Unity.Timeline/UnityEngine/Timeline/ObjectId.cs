namespace UnityEngine.Timeline;

[Token(Token = "0x2000052")]
internal struct ObjectId : IEquatable<ObjectId>, IComparable<ObjectId>
{
	[Token(Token = "0x4000139")]
	public static readonly ObjectId InvalidId; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000138")]
	private int m_IntData; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[SerializeField]
	[Token(Token = "0x4000137")]
	private EntityId m_Data; //Field offset: 0x0

	[Address(RVA = "0x19C0208", Offset = "0x19C0208", Length = "0x78")]
	[Token(Token = "0x60002D3")]
	private static ObjectId() { }

	[Address(RVA = "0x19BFDC0", Offset = "0x19BFDC0", Length = "0x8")]
	[Token(Token = "0x60002C4")]
	internal ObjectId(EntityId data) { }

	[Address(RVA = "0x19BFECC", Offset = "0x19BFECC", Length = "0x68")]
	[Token(Token = "0x60002CB")]
	public override int CompareTo(ObjectId other) { }

	[Address(RVA = "0x19BFDD4", Offset = "0x19BFDD4", Length = "0x90")]
	[Token(Token = "0x60002C9")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x19BFE64", Offset = "0x19BFE64", Length = "0x68")]
	[Token(Token = "0x60002CA")]
	public override bool Equals(ObjectId other) { }

	[Address(RVA = "0x19C01A0", Offset = "0x19C01A0", Length = "0x68")]
	[Token(Token = "0x60002D2")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19BFF34", Offset = "0x19BFF34", Length = "0x6C")]
	[Token(Token = "0x60002CC")]
	public static bool op_Equality(ObjectId left, ObjectId right) { }

	[Address(RVA = "0x19C0074", Offset = "0x19C0074", Length = "0x64")]
	[Token(Token = "0x60002CF")]
	public static bool op_GreaterThan(ObjectId left, ObjectId right) { }

	[Address(RVA = "0x19C013C", Offset = "0x19C013C", Length = "0x64")]
	[Token(Token = "0x60002D1")]
	public static bool op_GreaterThanOrEqual(ObjectId left, ObjectId right) { }

	[Address(RVA = "0x19BFDC8", Offset = "0x19BFDC8", Length = "0x4")]
	[Token(Token = "0x60002C5")]
	public static ObjectId op_Implicit(EntityId entityId) { }

	[Address(RVA = "0x19BFDCC", Offset = "0x19BFDCC", Length = "0x4")]
	[Token(Token = "0x60002C6")]
	public static EntityId op_Implicit(ObjectId objectId) { }

	[Address(RVA = "0x19BFDD0", Offset = "0x19BFDD0", Length = "0x4")]
	[Token(Token = "0x60002C7")]
	public static int op_Implicit(ObjectId objectId) { }

	[Address(RVA = "0x19BF828", Offset = "0x19BF828", Length = "0x54")]
	[Token(Token = "0x60002C8")]
	public static ObjectId op_Implicit(int instanceId) { }

	[Address(RVA = "0x19BFFA0", Offset = "0x19BFFA0", Length = "0x70")]
	[Token(Token = "0x60002CD")]
	public static bool op_Inequality(ObjectId left, ObjectId right) { }

	[Address(RVA = "0x19C0010", Offset = "0x19C0010", Length = "0x64")]
	[Token(Token = "0x60002CE")]
	public static bool op_LessThan(ObjectId left, ObjectId right) { }

	[Address(RVA = "0x19C00D8", Offset = "0x19C00D8", Length = "0x64")]
	[Token(Token = "0x60002D0")]
	public static bool op_LessThanOrEqual(ObjectId left, ObjectId right) { }

}

