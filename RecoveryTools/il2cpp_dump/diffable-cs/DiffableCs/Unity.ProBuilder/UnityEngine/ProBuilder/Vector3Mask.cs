namespace UnityEngine.ProBuilder;

[DefaultMember("Item")]
[Token(Token = "0x2000081")]
internal struct Vector3Mask : IEquatable<Vector3Mask>
{
	[Token(Token = "0x4000269")]
	private const byte X = 1; //Field offset: 0x0
	[Token(Token = "0x400026A")]
	private const byte Y = 2; //Field offset: 0x0
	[Token(Token = "0x400026B")]
	private const byte Z = 4; //Field offset: 0x0
	[Token(Token = "0x400026C")]
	public static readonly Vector3Mask XYZ; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400026D")]
	private byte m_Mask; //Field offset: 0x0

	[Token(Token = "0x170000A6")]
	public int active
	{
		[Address(RVA = "0x183697C", Offset = "0x183697C", Length = "0x1C")]
		[Token(Token = "0x60003F2")]
		 get { } //Length: 28
	}

	[Token(Token = "0x170000A7")]
	public float Item
	{
		[Address(RVA = "0x1836D7C", Offset = "0x1836D7C", Length = "0x54")]
		[Token(Token = "0x60003FD")]
		 get { } //Length: 84
		[Address(RVA = "0x1836DD0", Offset = "0x1836DD0", Length = "0x68")]
		[Token(Token = "0x60003FE")]
		 set { } //Length: 104
	}

	[Token(Token = "0x170000A3")]
	public float x
	{
		[Address(RVA = "0x18367F4", Offset = "0x18367F4", Length = "0x18")]
		[Token(Token = "0x60003EC")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000A4")]
	public float y
	{
		[Address(RVA = "0x183680C", Offset = "0x183680C", Length = "0x18")]
		[Token(Token = "0x60003ED")]
		 get { } //Length: 24
	}

	[Token(Token = "0x170000A5")]
	public float z
	{
		[Address(RVA = "0x1836824", Offset = "0x1836824", Length = "0x18")]
		[Token(Token = "0x60003EE")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1836EF8", Offset = "0x1836EF8", Length = "0x4C")]
	[Token(Token = "0x6000402")]
	private static Vector3Mask() { }

	[Address(RVA = "0x183683C", Offset = "0x183683C", Length = "0x34")]
	[Token(Token = "0x60003EF")]
	public Vector3Mask(Vector3 v, float epsilon = 1E-45) { }

	[Address(RVA = "0x1836870", Offset = "0x1836870", Length = "0x8")]
	[Token(Token = "0x60003F0")]
	public Vector3Mask(byte mask) { }

	[Address(RVA = "0x1836E48", Offset = "0x1836E48", Length = "0xA8")]
	[Token(Token = "0x6000400")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x1836E38", Offset = "0x1836E38", Length = "0x10")]
	[Token(Token = "0x60003FF")]
	public override bool Equals(Vector3Mask other) { }

	[Address(RVA = "0x183697C", Offset = "0x183697C", Length = "0x1C")]
	[Token(Token = "0x60003F2")]
	public int get_active() { }

	[Address(RVA = "0x1836D7C", Offset = "0x1836D7C", Length = "0x54")]
	[Token(Token = "0x60003FD")]
	public float get_Item(int i) { }

	[Address(RVA = "0x18367F4", Offset = "0x18367F4", Length = "0x18")]
	[Token(Token = "0x60003EC")]
	public float get_x() { }

	[Address(RVA = "0x183680C", Offset = "0x183680C", Length = "0x18")]
	[Token(Token = "0x60003ED")]
	public float get_y() { }

	[Address(RVA = "0x1836824", Offset = "0x1836824", Length = "0x18")]
	[Token(Token = "0x60003EE")]
	public float get_z() { }

	[Address(RVA = "0x1836EF0", Offset = "0x1836EF0", Length = "0x8")]
	[Token(Token = "0x6000401")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x1836A48", Offset = "0x1836A48", Length = "0x8")]
	[Token(Token = "0x60003F6")]
	public static Vector3Mask op_BitwiseAnd(Vector3Mask left, Vector3Mask right) { }

	[Address(RVA = "0x1836A40", Offset = "0x1836A40", Length = "0x8")]
	[Token(Token = "0x60003F5")]
	public static Vector3Mask op_BitwiseOr(Vector3Mask left, Vector3Mask right) { }

	[Address(RVA = "0x1836D04", Offset = "0x1836D04", Length = "0x10")]
	[Token(Token = "0x60003FB")]
	public static bool op_Equality(Vector3Mask left, Vector3Mask right) { }

	[Address(RVA = "0x1836A50", Offset = "0x1836A50", Length = "0x8")]
	[Token(Token = "0x60003F7")]
	public static Vector3Mask op_ExclusiveOr(Vector3Mask left, Vector3Mask right) { }

	[Address(RVA = "0x1836A08", Offset = "0x1836A08", Length = "0x38")]
	[Token(Token = "0x60003F4")]
	public static Vector3Mask op_Explicit(Vector3 v) { }

	[Address(RVA = "0x1836998", Offset = "0x1836998", Length = "0x70")]
	[Token(Token = "0x60003F3")]
	public static Vector3 op_Implicit(Vector3Mask mask) { }

	[Address(RVA = "0x1836D14", Offset = "0x1836D14", Length = "0x68")]
	[Token(Token = "0x60003FC")]
	public static bool op_Inequality(Vector3Mask left, Vector3Mask right) { }

	[Address(RVA = "0x1836A58", Offset = "0x1836A58", Length = "0xA4")]
	[Token(Token = "0x60003F8")]
	public static Vector3 op_Multiply(Vector3Mask mask, float value) { }

	[Address(RVA = "0x1836AFC", Offset = "0x1836AFC", Length = "0x98")]
	[Token(Token = "0x60003F9")]
	public static Vector3 op_Multiply(Vector3Mask mask, Vector3 value) { }

	[Address(RVA = "0x1836B94", Offset = "0x1836B94", Length = "0x170")]
	[Token(Token = "0x60003FA")]
	public static Vector3 op_Multiply(Quaternion rotation, Vector3Mask mask) { }

	[Address(RVA = "0x1836DD0", Offset = "0x1836DD0", Length = "0x68")]
	[Token(Token = "0x60003FE")]
	public void set_Item(int i, float value) { }

	[Address(RVA = "0x1836878", Offset = "0x1836878", Length = "0x104")]
	[Token(Token = "0x60003F1")]
	public virtual string ToString() { }

}

