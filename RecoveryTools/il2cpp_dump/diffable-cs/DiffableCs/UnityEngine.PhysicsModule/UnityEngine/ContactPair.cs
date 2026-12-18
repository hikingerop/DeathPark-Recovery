namespace UnityEngine;

[IsReadOnly]
[Token(Token = "0x2000011")]
[UsedByNativeCode]
public struct ContactPair
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000038")]
	internal readonly int m_ColliderID; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000039")]
	internal readonly int m_OtherColliderID; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x400003A")]
	internal readonly IntPtr m_StartPtr; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400003B")]
	internal readonly uint m_NbPoints; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x400003C")]
	internal readonly CollisionPairFlags m_Flags; //Field offset: 0x14
	[FieldOffset(Offset = "0x16")]
	[Token(Token = "0x400003D")]
	internal readonly CollisionPairEventFlags m_Events; //Field offset: 0x16
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400003E")]
	internal readonly Vector3 m_ImpulseSum; //Field offset: 0x18

	[Token(Token = "0x17000016")]
	public Collider collider
	{
		[Address(RVA = "0x1AAB7F0", Offset = "0x1AAB7F0", Length = "0x6C")]
		[Token(Token = "0x6000068")]
		 get { } //Length: 108
	}

	[Token(Token = "0x1700001B")]
	internal bool hasRemovedCollider
	{
		[Address(RVA = "0x1AAB730", Offset = "0x1AAB730", Length = "0x10")]
		[Token(Token = "0x600006D")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000018")]
	public bool isCollisionEnter
	{
		[Address(RVA = "0x1AAB8C8", Offset = "0x1AAB8C8", Length = "0xC")]
		[Token(Token = "0x600006A")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000019")]
	public bool isCollisionExit
	{
		[Address(RVA = "0x1AABA00", Offset = "0x1AABA00", Length = "0xC")]
		[Token(Token = "0x600006B")]
		 get { } //Length: 12
	}

	[Token(Token = "0x1700001A")]
	public bool isCollisionStay
	{
		[Address(RVA = "0x1AAB9F4", Offset = "0x1AAB9F4", Length = "0xC")]
		[Token(Token = "0x600006C")]
		 get { } //Length: 12
	}

	[Token(Token = "0x17000017")]
	public Collider otherCollider
	{
		[Address(RVA = "0x1AAB85C", Offset = "0x1AAB85C", Length = "0x6C")]
		[Token(Token = "0x6000069")]
		 get { } //Length: 108
	}

	[Address(RVA = "0x1AA7F80", Offset = "0x1AA7F80", Length = "0x148")]
	[Token(Token = "0x600006E")]
	internal int ExtractContactsArray(ContactPoint[] managedContainer, bool flipped) { }

	[Address(RVA = "0x1AAB7F0", Offset = "0x1AAB7F0", Length = "0x6C")]
	[Token(Token = "0x6000068")]
	public Collider get_collider() { }

	[Address(RVA = "0x1AAB730", Offset = "0x1AAB730", Length = "0x10")]
	[Token(Token = "0x600006D")]
	internal bool get_hasRemovedCollider() { }

	[Address(RVA = "0x1AAB8C8", Offset = "0x1AAB8C8", Length = "0xC")]
	[Token(Token = "0x600006A")]
	public bool get_isCollisionEnter() { }

	[Address(RVA = "0x1AABA00", Offset = "0x1AABA00", Length = "0xC")]
	[Token(Token = "0x600006B")]
	public bool get_isCollisionExit() { }

	[Address(RVA = "0x1AAB9F4", Offset = "0x1AAB9F4", Length = "0xC")]
	[Token(Token = "0x600006C")]
	public bool get_isCollisionStay() { }

	[Address(RVA = "0x1AAB85C", Offset = "0x1AAB85C", Length = "0x6C")]
	[Token(Token = "0x6000069")]
	public Collider get_otherCollider() { }

	[Address(RVA = "0x1AABF50", Offset = "0x1AABF50", Length = "0x4")]
	[Token(Token = "0x600006F")]
	public ContactPairPoint GetContactPoint(int index) { }

	[Address(RVA = "0x1AABF54", Offset = "0x1AABF54", Length = "0x80")]
	[Token(Token = "0x6000070")]
	internal ContactPairPoint* GetContactPoint_Internal(int index) { }

}

