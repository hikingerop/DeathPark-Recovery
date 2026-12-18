namespace System.IO;

[Extension]
[Token(Token = "0x200064C")]
internal static class MonoLinqHelper
{

	[Address(RVA = "0xF40078", Offset = "0xF40078", Length = "0x38")]
	[Extension]
	[Token(Token = "0x6002FA1")]
	public static T[] ToArray(IEnumerable<T> source) { }

}

