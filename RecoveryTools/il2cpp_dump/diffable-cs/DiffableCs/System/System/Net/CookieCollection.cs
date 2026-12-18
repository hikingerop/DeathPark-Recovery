namespace System.Net;

[DefaultMember("Item")]
[Token(Token = "0x2000224")]
public class CookieCollection : ICollection, IEnumerable
{
	[Token(Token = "0x2000226")]
	private class CookieCollectionEnumerator : IEnumerator
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008AD")]
		private CookieCollection m_cookies; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x40008AE")]
		private int m_count; //Field offset: 0x18
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x40008AF")]
		private int m_index; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x40008B0")]
		private int m_version; //Field offset: 0x20

		[Token(Token = "0x17000311")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x176D064", Offset = "0x176D064", Length = "0xA4")]
			[Token(Token = "0x6000E2C")]
			private get { } //Length: 164
		}

		[Address(RVA = "0x176D008", Offset = "0x176D008", Length = "0x5C")]
		[Token(Token = "0x6000E2B")]
		internal CookieCollectionEnumerator(CookieCollection cookies) { }

		[Address(RVA = "0x176D064", Offset = "0x176D064", Length = "0xA4")]
		[Token(Token = "0x6000E2C")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x176D108", Offset = "0x176D108", Length = "0x9C")]
		[Token(Token = "0x6000E2D")]
		private override bool System.Collections.IEnumerator.MoveNext() { }

		[Address(RVA = "0x176D1A4", Offset = "0x176D1A4", Length = "0xC")]
		[Token(Token = "0x6000E2E")]
		private override void System.Collections.IEnumerator.Reset() { }

	}

	[Token(Token = "0x2000225")]
	public enum Stamp
	{
		Check = 0,
		Set = 1,
		SetToUnused = 2,
		SetToMaxUsed = 3,
	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40008A3")]
	internal int m_version; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40008A4")]
	private ArrayList m_list; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40008A5")]
	private DateTime m_TimeStamp; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40008A6")]
	private bool m_has_other_versions; //Field offset: 0x28
	[FieldOffset(Offset = "0x29")]
	[OptionalField]
	[Token(Token = "0x40008A7")]
	private bool m_IsReadOnly; //Field offset: 0x29

	[Token(Token = "0x1700030D")]
	public override int Count
	{
		[Address(RVA = "0x176CA40", Offset = "0x176CA40", Length = "0x20")]
		[Token(Token = "0x6000E21")]
		 get { } //Length: 32
	}

	[Token(Token = "0x17000310")]
	internal bool IsOtherVersionSeen
	{
		[Address(RVA = "0x176CB5C", Offset = "0x176CB5C", Length = "0x8")]
		[Token(Token = "0x6000E26")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x1700030E")]
	public override bool IsSynchronized
	{
		[Address(RVA = "0x176CA60", Offset = "0x176CA60", Length = "0x8")]
		[Token(Token = "0x6000E22")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700030C")]
	public Cookie Item
	{
		[Address(RVA = "0x176C200", Offset = "0x176C200", Length = "0xE8")]
		[Token(Token = "0x6000E1E")]
		 get { } //Length: 232
	}

	[Token(Token = "0x1700030F")]
	public override object SyncRoot
	{
		[Address(RVA = "0x176CA68", Offset = "0x176CA68", Length = "0x4")]
		[Token(Token = "0x6000E23")]
		 get { } //Length: 4
	}

	[Address(RVA = "0x176C158", Offset = "0x176C158", Length = "0xA8")]
	[Token(Token = "0x6000E1D")]
	public CookieCollection() { }

	[Address(RVA = "0x176C2E8", Offset = "0x176C2E8", Length = "0xC0")]
	[Token(Token = "0x6000E1F")]
	public void Add(Cookie cookie) { }

	[Address(RVA = "0x176C724", Offset = "0x176C724", Length = "0x2C4")]
	[Token(Token = "0x6000E20")]
	public void Add(CookieCollection cookies) { }

	[Address(RVA = "0x176CA6C", Offset = "0x176CA6C", Length = "0x20")]
	[Token(Token = "0x6000E24")]
	public override void CopyTo(Array array, int index) { }

	[Address(RVA = "0x176CA40", Offset = "0x176CA40", Length = "0x20")]
	[Token(Token = "0x6000E21")]
	public override int get_Count() { }

	[Address(RVA = "0x176CB5C", Offset = "0x176CB5C", Length = "0x8")]
	[Token(Token = "0x6000E26")]
	internal bool get_IsOtherVersionSeen() { }

	[Address(RVA = "0x176CA60", Offset = "0x176CA60", Length = "0x8")]
	[Token(Token = "0x6000E22")]
	public override bool get_IsSynchronized() { }

	[Address(RVA = "0x176C200", Offset = "0x176C200", Length = "0xE8")]
	[Token(Token = "0x6000E1E")]
	public Cookie get_Item(int index) { }

	[Address(RVA = "0x176CA68", Offset = "0x176CA68", Length = "0x4")]
	[Token(Token = "0x6000E23")]
	public override object get_SyncRoot() { }

	[Address(RVA = "0x176C9E8", Offset = "0x176C9E8", Length = "0x58")]
	[Token(Token = "0x6000E2A")]
	public override IEnumerator GetEnumerator() { }

	[Address(RVA = "0x176C3A8", Offset = "0x176C3A8", Length = "0x37C")]
	[Token(Token = "0x6000E28")]
	internal int IndexOf(Cookie cookie) { }

	[Address(RVA = "0x176CB64", Offset = "0x176CB64", Length = "0x484")]
	[Token(Token = "0x6000E27")]
	internal int InternalAdd(Cookie cookie, bool isStrict) { }

	[Address(RVA = "0x176CFE8", Offset = "0x176CFE8", Length = "0x20")]
	[Token(Token = "0x6000E29")]
	internal void RemoveAt(int idx) { }

	[Address(RVA = "0x176CA8C", Offset = "0x176CA8C", Length = "0xD0")]
	[Token(Token = "0x6000E25")]
	internal DateTime TimeStamp(Stamp how) { }

}

