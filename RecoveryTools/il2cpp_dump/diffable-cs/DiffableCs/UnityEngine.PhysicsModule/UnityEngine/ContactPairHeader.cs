namespace UnityEngine;

[IsReadOnly]
[Token(Token = "0x2000010")]
[UsedByNativeCode]
public struct ContactPairHeader
{
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000032")]
	internal readonly int m_BodyID; //Field offset: 0x0
	[FieldOffset(Offset = "0x4")]
	[Token(Token = "0x4000033")]
	internal readonly int m_OtherBodyID; //Field offset: 0x4
	[FieldOffset(Offset = "0x8")]
	[Token(Token = "0x4000034")]
	internal readonly IntPtr m_StartPtr; //Field offset: 0x8
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000035")]
	internal readonly uint m_NbPairs; //Field offset: 0x10
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000036")]
	internal readonly CollisionPairHeaderFlags m_Flags; //Field offset: 0x14
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000037")]
	internal readonly Vector3 m_RelativeVelocity; //Field offset: 0x18

	[Token(Token = "0x17000013")]
	public Component body
	{
		[Address(RVA = "0x1AAB740", Offset = "0x1AAB740", Length = "0x58")]
		[Token(Token = "0x6000063")]
		 get { } //Length: 88
	}

	[Token(Token = "0x17000015")]
	internal bool hasRemovedBody
	{
		[Address(RVA = "0x1AAB71C", Offset = "0x1AAB71C", Length = "0x10")]
		[Token(Token = "0x6000065")]
		internal get { } //Length: 16
	}

	[Token(Token = "0x17000014")]
	public Component otherBody
	{
		[Address(RVA = "0x1AAB798", Offset = "0x1AAB798", Length = "0x58")]
		[Token(Token = "0x6000064")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1AAB740", Offset = "0x1AAB740", Length = "0x58")]
	[Token(Token = "0x6000063")]
	public Component get_body() { }

	[Address(RVA = "0x1AAB71C", Offset = "0x1AAB71C", Length = "0x10")]
	[Token(Token = "0x6000065")]
	internal bool get_hasRemovedBody() { }

	[Address(RVA = "0x1AAB798", Offset = "0x1AAB798", Length = "0x58")]
	[Token(Token = "0x6000064")]
	public Component get_otherBody() { }

	[Address(RVA = "0x1AAB72C", Offset = "0x1AAB72C", Length = "0x4")]
	[Token(Token = "0x6000066")]
	public ContactPair GetContactPair(int index) { }

	[Address(RVA = "0x1AABED0", Offset = "0x1AABED0", Length = "0x80")]
	[Token(Token = "0x6000067")]
	internal ContactPair* GetContactPair_Internal(int index) { }

}

