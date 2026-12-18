namespace System;

[Token(Token = "0x2000176")]
internal sealed class TypeNameParser
{

	[Address(RVA = "0x12DCC08", Offset = "0x12DCC08", Length = "0x50")]
	[Token(Token = "0x6000EC1")]
	internal static Type GetType(string typeName, Func<AssemblyName, Assembly> assemblyResolver, Func<Assembly, String, Boolean, Type> typeResolver, bool throwOnError, bool ignoreCase, ref StackCrawlMark stackMark) { }

}

