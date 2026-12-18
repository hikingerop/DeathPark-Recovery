namespace UnityEngine.UIElements;

[Token(Token = "0x20004A4")]
public class UxmlEnumAttributeDescription : TypedUxmlAttributeDescription<T>
{
	[CompilerGenerated]
	[Token(Token = "0x20004A5")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F53")]
		public static readonly <>c<T> <>9; //Field offset: 0x0
		[Token(Token = "0x4000F54")]
		public static Func<String, T, T> <>9__3_0; //Field offset: 0x0
		[Token(Token = "0x4000F55")]
		public static Func<String, T, T> <>9__4_0; //Field offset: 0x0

		[Address(RVA = "0xF66F3C", Offset = "0xF66F3C", Length = "0xD8")]
		[Token(Token = "0x6002294")]
		private static <>c() { }

		[Address(RVA = "0xF67014", Offset = "0xF67014", Length = "0x8")]
		[Token(Token = "0x6002295")]
		public <>c() { }

		[Address(RVA = "0xF6701C", Offset = "0xF6701C", Length = "0xC4")]
		[Token(Token = "0x6002296")]
		internal T <GetValueFromBag>b__3_0(string s, T convertible) { }

		[Address(RVA = "0xF670E0", Offset = "0xF670E0", Length = "0xC4")]
		[Token(Token = "0x6002297")]
		internal T <TryGetValueFromBag>b__4_0(string s, T convertible) { }

	}


	[Address(RVA = "0x108130C", Offset = "0x108130C", Length = "0x6CC")]
	[Token(Token = "0x600228E")]
	public UxmlEnumAttributeDescription`1() { }

	[Address(RVA = "0xEF0040", Offset = "0xEF0040", Length = "0x354")]
	[Token(Token = "0x6002291")]
	private static U ConvertValueToEnum(string v, U defaultValue) { }

	[Address(RVA = "0x1081F9C", Offset = "0x1081F9C", Length = "0x18C")]
	[Token(Token = "0x6002292")]
	private static string GetEnumNameErrorMessage(string v, Type enumType) { }

	[Address(RVA = "0x1082128", Offset = "0x1082128", Length = "0x8C")]
	[Token(Token = "0x6002293")]
	private static string GetEnumRangeErrorMessage(string v, Type enumType) { }

	[Address(RVA = "0x10819D8", Offset = "0x10819D8", Length = "0x2F4")]
	[Token(Token = "0x600228F")]
	public virtual T GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1081CCC", Offset = "0x1081CCC", Length = "0x2D0")]
	[Token(Token = "0x6002290")]
	public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref T value) { }

}

