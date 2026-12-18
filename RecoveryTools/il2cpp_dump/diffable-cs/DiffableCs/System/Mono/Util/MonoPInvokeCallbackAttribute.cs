namespace Mono.Util;

[AttributeUsage(AttributeTargets::Method (64))]
[Conditional("MONOTOUCH")]
[Conditional("FULL_AOT_RUNTIME")]
[Conditional("UNITY")]
[Token(Token = "0x2000007")]
internal sealed class MonoPInvokeCallbackAttribute : Attribute
{

	[Address(RVA = "0x1424D10", Offset = "0x1424D10", Length = "0x8")]
	[Token(Token = "0x6000022")]
	public MonoPInvokeCallbackAttribute(Type t) { }

}

