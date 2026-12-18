namespace UnityEngine.UIElements;

[Token(Token = "0x20003D6")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal struct StyleDataRef : IEquatable<StyleDataRef`1<T>>
{
	[Token(Token = "0x20003D7")]
	private class RefCounted
	{
		[Token(Token = "0x4000CBE")]
		private static uint m_NextId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CBF")]
		private int m_RefCount; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CC0")]
		private readonly uint m_Id; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000CC1")]
		public T value; //Field offset: 0x0

		[Token(Token = "0x1700082E")]
		public int refCount
		{
			[Address(RVA = "0x10444CC", Offset = "0x10444CC", Length = "0x28")]
			[Token(Token = "0x6001D51")]
			 get { } //Length: 40
		}

		[Address(RVA = "0x104486C", Offset = "0x104486C", Length = "0x44")]
		[Token(Token = "0x6001D56")]
		private static RefCounted() { }

		[Address(RVA = "0x10444F4", Offset = "0x10444F4", Length = "0x108")]
		[Token(Token = "0x6001D52")]
		public RefCounted() { }

		[Address(RVA = "0x10445FC", Offset = "0x10445FC", Length = "0x68")]
		[Token(Token = "0x6001D53")]
		public void Acquire() { }

		[Address(RVA = "0x10446CC", Offset = "0x10446CC", Length = "0x1A0")]
		[Token(Token = "0x6001D55")]
		public RefCounted<T> Copy() { }

		[Address(RVA = "0x10444CC", Offset = "0x10444CC", Length = "0x28")]
		[Token(Token = "0x6001D51")]
		public int get_refCount() { }

		[Address(RVA = "0x1044664", Offset = "0x1044664", Length = "0x68")]
		[Token(Token = "0x6001D54")]
		public void Release() { }

	}

	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000CBD")]
	private RefCounted<T> m_Ref; //Field offset: 0x0

	[Address(RVA = "0x105E228", Offset = "0x105E228", Length = "0x4C")]
	[Token(Token = "0x6001D46")]
	public StyleDataRef<T> Acquire() { }

	[Address(RVA = "0x105E2C0", Offset = "0x105E2C0", Length = "0x27C")]
	[Token(Token = "0x6001D48")]
	public void CopyFrom(StyleDataRef<T> other) { }

	[Address(RVA = "0x105E670", Offset = "0x105E670", Length = "0x74")]
	[Token(Token = "0x6001D4B")]
	public static StyleDataRef<T> Create() { }

	[Address(RVA = "0x105EA48", Offset = "0x105EA48", Length = "0x44")]
	[Token(Token = "0x6001D4E")]
	public override bool Equals(StyleDataRef<T> other) { }

	[Address(RVA = "0x105EA8C", Offset = "0x105EA8C", Length = "0xF4")]
	[Token(Token = "0x6001D4F")]
	public virtual bool Equals(object obj) { }

	[Address(RVA = "0x105E6E4", Offset = "0x105E6E4", Length = "0x168")]
	[Token(Token = "0x6001D4C")]
	public virtual int GetHashCode() { }

	[Address(RVA = "0x105E84C", Offset = "0x105E84C", Length = "0x1FC")]
	[Token(Token = "0x6001D4D")]
	public static bool op_Equality(StyleDataRef<T> lhs, StyleDataRef<T> rhs) { }

	[Address(RVA = "0x105E53C", Offset = "0x105E53C", Length = "0x3C")]
	[Token(Token = "0x6001D49")]
	public T Read() { }

	[Address(RVA = "0x105EB80", Offset = "0x105EB80", Length = "0x10")]
	[Token(Token = "0x6001D50")]
	public bool ReferenceEquals(StyleDataRef<T> other) { }

	[Address(RVA = "0x105E274", Offset = "0x105E274", Length = "0x4C")]
	[Token(Token = "0x6001D47")]
	public void Release() { }

	[Address(RVA = "0x105E578", Offset = "0x105E578", Length = "0xF8")]
	[Token(Token = "0x6001D4A")]
	public T Write() { }

}

