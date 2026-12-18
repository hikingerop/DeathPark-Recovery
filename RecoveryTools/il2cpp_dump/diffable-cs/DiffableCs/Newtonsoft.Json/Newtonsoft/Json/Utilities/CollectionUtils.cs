namespace Newtonsoft.Json.Utilities;

[Extension]
[Nullable(0)]
[NullableContext(1)]
[Token(Token = "0x2000041")]
internal static class CollectionUtils
{
	[NullableContext(0)]
	[Token(Token = "0x2000042")]
	private static class EmptyArrayContainer
	{
		[Nullable(1)]
		[Token(Token = "0x4000166")]
		public static readonly T[] Empty; //Field offset: 0x0

		[Address(RVA = "0xFD31E8", Offset = "0xFD31E8", Length = "0xC0")]
		[Token(Token = "0x60001F3")]
		private static EmptyArrayContainer`1() { }

	}


	[Address(RVA = "0xF054D0", Offset = "0xF054D0", Length = "0x458")]
	[Extension]
	[Token(Token = "0x60001E6")]
	public static void AddRange(IList<T> initial, IEnumerable<T> collection) { }

	[Address(RVA = "0xF05928", Offset = "0xF05928", Length = "0x64")]
	[Token(Token = "0x60001F2")]
	public static T[] ArrayEmpty() { }

	[Address(RVA = "0xF0598C", Offset = "0xF0598C", Length = "0x1F0")]
	[Extension]
	[Token(Token = "0x60001EB")]
	public static bool Contains(List<T> list, T value, IEqualityComparer comparer) { }

	[Address(RVA = "0x1334E70", Offset = "0x1334E70", Length = "0x2B4")]
	[Token(Token = "0x60001EF")]
	private static void CopyFromJaggedToMultidimensionalArray(IList values, Array multidimensionalArray, Int32[] indices) { }

	[Address(RVA = "0xF05B7C", Offset = "0xF05B7C", Length = "0x1A8")]
	[Extension]
	[Token(Token = "0x60001ED")]
	public static void FastReverse(List<T> list) { }

	[Address(RVA = "0x1334BBC", Offset = "0x1334BBC", Length = "0x2B4")]
	[Token(Token = "0x60001EE")]
	private static IList<Int32> GetDimensions(IList values, int dimensionsCount) { }

	[Address(RVA = "0xF05D24", Offset = "0xF05D24", Length = "0x3F0")]
	[Extension]
	[Token(Token = "0x60001EA")]
	public static int IndexOf(IEnumerable<T> collection, Func<T, Boolean> predicate) { }

	[Address(RVA = "0xF06114", Offset = "0xF06114", Length = "0x150")]
	[Extension]
	[Token(Token = "0x60001EC")]
	public static int IndexOfReference(List<T> list, T item) { }

	[Address(RVA = "0x13345A0", Offset = "0x13345A0", Length = "0x188")]
	[Token(Token = "0x60001E7")]
	public static bool IsDictionaryType(Type type) { }

	[Address(RVA = "0xF06264", Offset = "0xF06264", Length = "0xB8")]
	[Token(Token = "0x60001E5")]
	public static bool IsNullOrEmpty(ICollection<T> collection) { }

	[Address(RVA = "0x1335124", Offset = "0x1335124", Length = "0x1A0")]
	[Token(Token = "0x60001F0")]
	private static object JaggedArrayGetValue(IList values, Int32[] indices) { }

	[Address(RVA = "0x133479C", Offset = "0x133479C", Length = "0x104")]
	[Token(Token = "0x60001E8")]
	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType) { }

	[Address(RVA = "0x13348A0", Offset = "0x13348A0", Length = "0x31C")]
	[Token(Token = "0x60001E9")]
	public static ConstructorInfo ResolveEnumerableCollectionConstructor(Type collectionType, Type collectionItemType, Type constructorArgumentType) { }

	[Address(RVA = "0x13352C4", Offset = "0x13352C4", Length = "0x1E4")]
	[Token(Token = "0x60001F1")]
	public static Array ToMultidimensionalArray(IList values, Type type, int rank) { }

}

