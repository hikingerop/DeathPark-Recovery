namespace UnityEngine.UIElements;

[Token(Token = "0x200049D")]
public class UxmlUnsignedLongAttributeDescription : TypedUxmlAttributeDescription<UInt64>
{
	[CompilerGenerated]
	[Token(Token = "0x200049E")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F4D")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000F4E")]
		public static Func<String, UInt64, UInt64> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x1BAF82C", Offset = "0x1BAF82C", Length = "0x5C")]
		[Token(Token = "0x600227B")]
		private static <>c() { }

		[Address(RVA = "0x1BAF888", Offset = "0x1BAF888", Length = "0x8")]
		[Token(Token = "0x600227C")]
		public <>c() { }

		[Address(RVA = "0x1BAF890", Offset = "0x1BAF890", Length = "0x40")]
		[Token(Token = "0x600227D")]
		internal ulong <GetValueFromBag>b__3_0(string s, ulong l) { }

	}


	[Address(RVA = "0x1BAF52C", Offset = "0x1BAF52C", Length = "0xB8")]
	[Token(Token = "0x6002278")]
	public UxmlUnsignedLongAttributeDescription() { }

	[Address(RVA = "0x1BAF7F0", Offset = "0x1BAF7F0", Length = "0x3C")]
	[Token(Token = "0x600227A")]
	private static ulong ConvertValueToUlong(string v, ulong defaultValue) { }

	[Address(RVA = "0x1BAF5E4", Offset = "0x1BAF5E4", Length = "0x20C")]
	[Token(Token = "0x6002279")]
	public virtual ulong GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

}

