namespace UnityEngine.UIElements;

[Token(Token = "0x2000499")]
public class UxmlIntAttributeDescription : TypedUxmlAttributeDescription<Int32>
{
	[CompilerGenerated]
	[Token(Token = "0x200049A")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F48")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000F49")]
		public static Func<String, Int32, Int32> <>9__3_0; //Field offset: 0x8
		[Token(Token = "0x4000F4A")]
		public static Func<String, Int32, Int32> <>9__4_0; //Field offset: 0x10

		[Address(RVA = "0x1BAF0A4", Offset = "0x1BAF0A4", Length = "0x5C")]
		[Token(Token = "0x600226E")]
		private static <>c() { }

		[Address(RVA = "0x1BAF100", Offset = "0x1BAF100", Length = "0x8")]
		[Token(Token = "0x600226F")]
		public <>c() { }

		[Address(RVA = "0x1BAF108", Offset = "0x1BAF108", Length = "0x40")]
		[Token(Token = "0x6002270")]
		internal int <GetValueFromBag>b__3_0(string s, int i) { }

		[Address(RVA = "0x1BAF148", Offset = "0x1BAF148", Length = "0x40")]
		[Token(Token = "0x6002271")]
		internal int <TryGetValueFromBag>b__4_0(string s, int i) { }

	}


	[Address(RVA = "0x1BAEB8C", Offset = "0x1BAEB8C", Length = "0xB8")]
	[Token(Token = "0x600226A")]
	public UxmlIntAttributeDescription() { }

	[Address(RVA = "0x1BAF068", Offset = "0x1BAF068", Length = "0x3C")]
	[Token(Token = "0x600226D")]
	private static int ConvertValueToInt(string v, int defaultValue) { }

	[Address(RVA = "0x1BAEC44", Offset = "0x1BAEC44", Length = "0x20C")]
	[Token(Token = "0x600226B")]
	public virtual int GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

	[Address(RVA = "0x1BAEE50", Offset = "0x1BAEE50", Length = "0x218")]
	[Token(Token = "0x600226C")]
	public bool TryGetValueFromBag(IUxmlAttributes bag, CreationContext cc, ref int value) { }

}

