namespace UnityEngine.UIElements;

[Token(Token = "0x2000497")]
public class UxmlDoubleAttributeDescription : TypedUxmlAttributeDescription<Double>
{
	[CompilerGenerated]
	[Token(Token = "0x2000498")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F46")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000F47")]
		public static Func<String, Double, Double> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x1BAEB20", Offset = "0x1BAEB20", Length = "0x5C")]
		[Token(Token = "0x6002267")]
		private static <>c() { }

		[Address(RVA = "0x1BAEB7C", Offset = "0x1BAEB7C", Length = "0x8")]
		[Token(Token = "0x6002268")]
		public <>c() { }

		[Address(RVA = "0x1BAEB84", Offset = "0x1BAEB84", Length = "0x8")]
		[Token(Token = "0x6002269")]
		internal double <GetValueFromBag>b__3_0(string s, double d) { }

	}


	[Address(RVA = "0x1BAE7C0", Offset = "0x1BAE7C0", Length = "0xB8")]
	[Token(Token = "0x6002264")]
	public UxmlDoubleAttributeDescription() { }

	[Address(RVA = "0x1BAEA84", Offset = "0x1BAEA84", Length = "0x9C")]
	[Token(Token = "0x6002266")]
	private static double ConvertValueToDouble(string v, double defaultValue) { }

	[Address(RVA = "0x1BAE878", Offset = "0x1BAE878", Length = "0x20C")]
	[Token(Token = "0x6002265")]
	public virtual double GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

}

