namespace System.Collections.Generic;

[Token(Token = "0x20001AB")]
internal sealed class TreeSet : SortedSet<T>
{

	[Address(RVA = "0x1075E80", Offset = "0x1075E80", Length = "0x10")]
	[Token(Token = "0x6000AAA")]
	public TreeSet`1() { }

	[Address(RVA = "0x1075E90", Offset = "0x1075E90", Length = "0x10")]
	[Token(Token = "0x6000AAB")]
	public TreeSet`1(IComparer<T> comparer) { }

	[Address(RVA = "0x1075EA0", Offset = "0x1075EA0", Length = "0x10")]
	[Token(Token = "0x6000AAC")]
	public TreeSet`1(SerializationInfo siInfo, StreamingContext context) { }

	[Address(RVA = "0x1075EB0", Offset = "0x1075EB0", Length = "0x19C")]
	[Token(Token = "0x6000AAD")]
	internal virtual bool AddIfNotPresent(T item) { }

}

