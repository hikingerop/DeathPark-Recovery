namespace AOT;

[AttributeUsage(AttributeTargets::Method (64), AllowMultiple = True)]
[Token(Token = "0x2000004")]
public class MonoPInvokeCallbackAttribute : Attribute
{

	[Address(RVA = "0x19ECBA0", Offset = "0x19ECBA0", Length = "0x8")]
	[Token(Token = "0x6000003")]
	public MonoPInvokeCallbackAttribute(Type type) { }

}

