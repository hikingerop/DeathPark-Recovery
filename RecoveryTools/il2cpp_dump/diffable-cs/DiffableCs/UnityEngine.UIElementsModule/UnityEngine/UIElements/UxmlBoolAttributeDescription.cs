namespace UnityEngine.UIElements;

[Token(Token = "0x20004A1")]
public class UxmlBoolAttributeDescription : TypedUxmlAttributeDescription<Boolean>
{
	[CompilerGenerated]
	[Token(Token = "0x20004A2")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F51")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000F52")]
		public static Func<String, Boolean, Boolean> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x1BAFEE0", Offset = "0x1BAFEE0", Length = "0x5C")]
		[Token(Token = "0x6002287")]
		private static <>c() { }

		[Address(RVA = "0x1BAFF3C", Offset = "0x1BAFF3C", Length = "0x8")]
		[Token(Token = "0x6002288")]
		public <>c() { }

		[Address(RVA = "0x1BAFF44", Offset = "0x1BAFF44", Length = "0xC")]
		[Token(Token = "0x6002289")]
		internal bool <GetValueFromBag>b__3_0(string s, bool b) { }

	}


	[Address(RVA = "0x1BA24F0", Offset = "0x1BA24F0", Length = "0xB8")]
	[Token(Token = "0x6002284")]
	public UxmlBoolAttributeDescription() { }

	[Address(RVA = "0x1BAFE80", Offset = "0x1BAFE80", Length = "0x60")]
	[Token(Token = "0x6002286")]
	private static bool ConvertValueToBool(string v, bool defaultValue) { }

	[Address(RVA = "0x1BAFC74", Offset = "0x1BAFC74", Length = "0x20C")]
	[Token(Token = "0x6002285")]
	public virtual bool GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

}

