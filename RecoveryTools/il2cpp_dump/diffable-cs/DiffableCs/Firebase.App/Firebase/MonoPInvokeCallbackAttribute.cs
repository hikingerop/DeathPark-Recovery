namespace Firebase;

[AttributeUsage(AttributeTargets::Method (64))]
[Token(Token = "0x2000008")]
internal sealed class MonoPInvokeCallbackAttribute : Attribute
{

	[Address(RVA = "0xED350C", Offset = "0xED350C", Length = "0x8")]
	[Token(Token = "0x6000016")]
	public MonoPInvokeCallbackAttribute(Type t) { }

}

