namespace UnityEngine.UIElements;

[Token(Token = "0x2000495")]
public class UxmlFloatAttributeDescription : TypedUxmlAttributeDescription<Single>
{
	[CompilerGenerated]
	[Token(Token = "0x2000496")]
	private sealed class <>c
	{
		[Token(Token = "0x4000F44")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000F45")]
		public static Func<String, Single, Single> <>9__3_0; //Field offset: 0x8

		[Address(RVA = "0x1BAE754", Offset = "0x1BAE754", Length = "0x5C")]
		[Token(Token = "0x6002261")]
		private static <>c() { }

		[Address(RVA = "0x1BAE7B0", Offset = "0x1BAE7B0", Length = "0x8")]
		[Token(Token = "0x6002262")]
		public <>c() { }

		[Address(RVA = "0x1BAE7B8", Offset = "0x1BAE7B8", Length = "0x8")]
		[Token(Token = "0x6002263")]
		internal float <GetValueFromBag>b__3_0(string s, float f) { }

	}


	[Address(RVA = "0x1BAE3F4", Offset = "0x1BAE3F4", Length = "0xB8")]
	[Token(Token = "0x600225E")]
	public UxmlFloatAttributeDescription() { }

	[Address(RVA = "0x1BAE6B8", Offset = "0x1BAE6B8", Length = "0x9C")]
	[Token(Token = "0x6002260")]
	private static float ConvertValueToFloat(string v, float defaultValue) { }

	[Address(RVA = "0x1BAE4AC", Offset = "0x1BAE4AC", Length = "0x20C")]
	[Token(Token = "0x600225F")]
	public virtual float GetValueFromBag(IUxmlAttributes bag, CreationContext cc) { }

}

