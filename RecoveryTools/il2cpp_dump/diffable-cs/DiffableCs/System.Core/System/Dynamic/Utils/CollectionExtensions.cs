namespace System.Dynamic.Utils;

[Extension]
[Token(Token = "0x200027C")]
internal static class CollectionExtensions
{

	[Address(RVA = "0xF04EE4", Offset = "0xF04EE4", Length = "0x138")]
	[Extension]
	[Token(Token = "0x6000C63")]
	public static TrueReadOnlyCollection<T> AddFirst(ReadOnlyCollection<T> list, T item) { }

	[Address(RVA = "0xF0501C", Offset = "0xF0501C", Length = "0x108")]
	[Extension]
	[Token(Token = "0x6000C64")]
	public static T[] AddLast(T[] array, T item) { }

	[Address(RVA = "0xF05124", Offset = "0xF05124", Length = "0x80")]
	[Extension]
	[Token(Token = "0x6000C65")]
	public static T[] RemoveFirst(T[] array) { }

	[Address(RVA = "0xF051A4", Offset = "0xF051A4", Length = "0x80")]
	[Extension]
	[Token(Token = "0x6000C66")]
	public static T[] RemoveLast(T[] array) { }

	[Address(RVA = "0xF05224", Offset = "0xF05224", Length = "0x128")]
	[Extension]
	[Token(Token = "0x6000C67")]
	public static ReadOnlyCollection<T> ToReadOnly(IEnumerable<T> enumerable) { }

}

