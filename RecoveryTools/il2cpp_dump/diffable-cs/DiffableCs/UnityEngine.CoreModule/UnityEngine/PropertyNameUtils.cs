namespace UnityEngine;

[NativeHeader("Runtime/Utilities/PropertyName.h")]
[Token(Token = "0x2000143")]
internal class PropertyNameUtils
{

	[Address(RVA = "0x1A2A4CC", Offset = "0x1A2A4CC", Length = "0x174")]
	[FreeFunction("PropertyNameFromStringICall", IsThreadSafe = True)]
	[Token(Token = "0x600095A")]
	public static PropertyName PropertyNameFromString(string name) { }

	[Address(RVA = "0x1A2A640", Offset = "0x1A2A640", Length = "0x44")]
	[Token(Token = "0x600095B")]
	private static void PropertyNameFromString_Injected(ref ManagedSpanWrapper name, out PropertyName ret) { }

}

