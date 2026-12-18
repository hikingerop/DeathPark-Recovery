namespace UnityEngine.UIElements;

[Token(Token = "0x200049F")]
public class UxmlLongAttributeDescription : TypedUxmlAttributeDescription<Int64>
{
	[CompilerGenerated]
	[Token(Token = "0x20004A0")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F4F")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000F50")]
		public static Func<String, Int64, Int64> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x1BAFBD0", Offset = "0x1BAFBD0", Length = "0x5C")]
		[Token(Token = "0x6002281")]
		private static <>c() { }

		[Address(RVA = "0x1BAFC2C", Offset = "0x1BAFC2C", Length = "0x8")]
		[Token(Token = "0x6002282")]
		public <>c() { }

		[Address(RVA = "0x1BAFC34", Offset = "0x1BAFC34", Length = "0x40")]
		[Token(Token = "0x6002283")]
		internal long <GetValueFromBag>b__3_0(string s, long l) { }

	}


	[Address(RVA = "0x1BAF8D0", Offset = "0x1BAF8D0", Length = "0xB8")]
	[Token(Token = "0x600227E")]
	public UxmlLongAttributeDescription() { }

	[Address(RVA = "0x1BAFB94", Offset = "0x1BAFB94", Length = "0x3C")]
	[Token(Token = "0x6002280")]
	private static long ConvertValueToLong(string v, long defaultValue) { }

	[Address(RVA = "0x1BAF988", Offset = "0x1BAF988", Length = "0x20C")]
	[Token(Token = "0x600227F")]
	public virtual long GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

}

