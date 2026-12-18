namespace System.ComponentModel;

[Token(Token = "0x200016D")]
internal sealed class WeakHashtable : Hashtable
{
	[Token(Token = "0x200016E")]
	private class WeakKeyComparer : IEqualityComparer
	{

		[Address(RVA = "0x1741610", Offset = "0x1741610", Length = "0x8")]
		[Token(Token = "0x60008F7")]
		public WeakKeyComparer() { }

		[Address(RVA = "0x1741618", Offset = "0x1741618", Length = "0x15C")]
		[Token(Token = "0x60008F5")]
		private override bool System.Collections.IEqualityComparer.Equals(object x, object y) { }

		[Address(RVA = "0x1741774", Offset = "0x1741774", Length = "0x20")]
		[Token(Token = "0x60008F6")]
		private override int System.Collections.IEqualityComparer.GetHashCode(object obj) { }

	}

	[Token(Token = "0x4000593")]
	private static IEqualityComparer _comparer; //Field offset: 0x0

	[Address(RVA = "0x17415A0", Offset = "0x17415A0", Length = "0x70")]
	[Token(Token = "0x60008F4")]
	private static WeakHashtable() { }

	[Address(RVA = "0x173E384", Offset = "0x173E384", Length = "0x64")]
	[Token(Token = "0x60008F1")]
	internal WeakHashtable() { }

	[Address(RVA = "0x1741590", Offset = "0x1741590", Length = "0x8")]
	[Token(Token = "0x60008F2")]
	public virtual void Clear() { }

	[Address(RVA = "0x1741598", Offset = "0x1741598", Length = "0x8")]
	[Token(Token = "0x60008F3")]
	public virtual void Remove(object key) { }

}

