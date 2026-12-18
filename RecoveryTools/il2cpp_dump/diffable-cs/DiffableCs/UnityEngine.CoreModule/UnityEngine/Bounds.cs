namespace UnityEngine;

[NativeClass("AABB")]
[NativeHeader("Runtime/Math/MathScripting.h")]
[NativeHeader("Runtime/Geometry/Ray.h")]
[NativeHeader("Runtime/Geometry/Intersection.h")]
[NativeHeader("Runtime/Geometry/AABB.h")]
[NativeType(Header = "Runtime/Geometry/AABB.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x20000AB")]
public struct Bounds : IEquatable<Bounds>, IFormattable
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000206")]
	private Vector3 m_Center; //Field offset: 0x0
	[FieldOffset(Offset = "0xC")]
	[NativeName("m_Extent")]
	[Token(Token = "0x4000207")]
	private Vector3 m_Extents; //Field offset: 0xC

	[Token(Token = "0x1700007C")]
	public Vector3 center
	{
		[Address(RVA = "0x19FD644", Offset = "0x19FD644", Length = "0xC")]
		[Token(Token = "0x60002BC")]
		 get { } //Length: 12
		[Address(RVA = "0x19FD650", Offset = "0x19FD650", Length = "0xC")]
		[Token(Token = "0x60002BD")]
		 set { } //Length: 12
	}

	[Token(Token = "0x1700007E")]
	public Vector3 extents
	{
		[Address(RVA = "0x19FD694", Offset = "0x19FD694", Length = "0xC")]
		[Token(Token = "0x60002C0")]
		 get { } //Length: 12
		[Address(RVA = "0x19FD6A0", Offset = "0x19FD6A0", Length = "0xC")]
		[Token(Token = "0x60002C1")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000080")]
	public Vector3 max
	{
		[Address(RVA = "0x19FD71C", Offset = "0x19FD71C", Length = "0x20")]
		[Token(Token = "0x60002C4")]
		 get { } //Length: 32
		[Address(RVA = "0x19FD73C", Offset = "0x19FD73C", Length = "0x50")]
		[Token(Token = "0x60002C5")]
		 set { } //Length: 80
	}

	[Token(Token = "0x1700007F")]
	public Vector3 min
	{
		[Address(RVA = "0x19FD6AC", Offset = "0x19FD6AC", Length = "0x20")]
		[Token(Token = "0x60002C2")]
		 get { } //Length: 32
		[Address(RVA = "0x19FD6CC", Offset = "0x19FD6CC", Length = "0x50")]
		[Token(Token = "0x60002C3")]
		 set { } //Length: 80
	}

	[Token(Token = "0x1700007D")]
	public Vector3 size
	{
		[Address(RVA = "0x19FD65C", Offset = "0x19FD65C", Length = "0x18")]
		[Token(Token = "0x60002BE")]
		 get { } //Length: 24
		[Address(RVA = "0x19FD674", Offset = "0x19FD674", Length = "0x20")]
		[Token(Token = "0x60002BF")]
		 set { } //Length: 32
	}

	[Address(RVA = "0x19FD438", Offset = "0x19FD438", Length = "0x28")]
	[Token(Token = "0x60002B8")]
	public Bounds(Vector3 center, Vector3 size) { }

	[Address(RVA = "0x19FD8B0", Offset = "0x19FD8B0", Length = "0x78")]
	[Token(Token = "0x60002C9")]
	public void Encapsulate(Vector3 point) { }

	[Address(RVA = "0x19FD928", Offset = "0x19FD928", Length = "0xFC")]
	[Token(Token = "0x60002CA")]
	public void Encapsulate(Bounds bounds) { }

	[Address(RVA = "0x19FD5F0", Offset = "0x19FD5F0", Length = "0x54")]
	[Token(Token = "0x60002BB")]
	public override bool Equals(Bounds other) { }

	[Address(RVA = "0x19FD528", Offset = "0x19FD528", Length = "0xC8")]
	[Token(Token = "0x60002BA")]
	public virtual bool Equals(object other) { }

	[Address(RVA = "0x19FDA4C", Offset = "0x19FDA4C", Length = "0x30")]
	[Token(Token = "0x60002CC")]
	public void Expand(Vector3 amount) { }

	[Address(RVA = "0x19FDA24", Offset = "0x19FDA24", Length = "0x28")]
	[Token(Token = "0x60002CB")]
	public void Expand(float amount) { }

	[Address(RVA = "0x19FD644", Offset = "0x19FD644", Length = "0xC")]
	[Token(Token = "0x60002BC")]
	public Vector3 get_center() { }

	[Address(RVA = "0x19FD694", Offset = "0x19FD694", Length = "0xC")]
	[Token(Token = "0x60002C0")]
	public Vector3 get_extents() { }

	[Address(RVA = "0x19FD71C", Offset = "0x19FD71C", Length = "0x20")]
	[Token(Token = "0x60002C4")]
	public Vector3 get_max() { }

	[Address(RVA = "0x19FD6AC", Offset = "0x19FD6AC", Length = "0x20")]
	[Token(Token = "0x60002C2")]
	public Vector3 get_min() { }

	[Address(RVA = "0x19FD65C", Offset = "0x19FD65C", Length = "0x18")]
	[Token(Token = "0x60002BE")]
	public Vector3 get_size() { }

	[Address(RVA = "0x19FD460", Offset = "0x19FD460", Length = "0xC8")]
	[Token(Token = "0x60002B9")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x19FDA7C", Offset = "0x19FDA7C", Length = "0xA0")]
	[Token(Token = "0x60002CD")]
	public bool Intersects(Bounds bounds) { }

	[Address(RVA = "0x19FD78C", Offset = "0x19FD78C", Length = "0x74")]
	[Token(Token = "0x60002C6")]
	public static bool op_Equality(Bounds lhs, Bounds rhs) { }

	[Address(RVA = "0x19FD800", Offset = "0x19FD800", Length = "0x78")]
	[Token(Token = "0x60002C7")]
	public static bool op_Inequality(Bounds lhs, Bounds rhs) { }

	[Address(RVA = "0x19FD650", Offset = "0x19FD650", Length = "0xC")]
	[Token(Token = "0x60002BD")]
	public void set_center(Vector3 value) { }

	[Address(RVA = "0x19FD6A0", Offset = "0x19FD6A0", Length = "0xC")]
	[Token(Token = "0x60002C1")]
	public void set_extents(Vector3 value) { }

	[Address(RVA = "0x19FD73C", Offset = "0x19FD73C", Length = "0x50")]
	[Token(Token = "0x60002C5")]
	public void set_max(Vector3 value) { }

	[Address(RVA = "0x19FD6CC", Offset = "0x19FD6CC", Length = "0x50")]
	[Token(Token = "0x60002C3")]
	public void set_min(Vector3 value) { }

	[Address(RVA = "0x19FD674", Offset = "0x19FD674", Length = "0x20")]
	[Token(Token = "0x60002BF")]
	public void set_size(Vector3 value) { }

	[Address(RVA = "0x19FD878", Offset = "0x19FD878", Length = "0x38")]
	[Token(Token = "0x60002C8")]
	public void SetMinMax(Vector3 min, Vector3 max) { }

	[Address(RVA = "0x19FDB1C", Offset = "0x19FDB1C", Length = "0x10")]
	[Token(Token = "0x60002CE")]
	public virtual string ToString() { }

	[Address(RVA = "0x19FDB2C", Offset = "0x19FDB2C", Length = "0x188")]
	[Token(Token = "0x60002CF")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

}

