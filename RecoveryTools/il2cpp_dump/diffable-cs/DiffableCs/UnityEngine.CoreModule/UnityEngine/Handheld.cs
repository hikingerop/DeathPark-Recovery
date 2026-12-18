namespace UnityEngine;

[NativeHeader("Runtime/Input/GetInput.h")]
[NativeHeader("Runtime/Video/MoviePlayback.h")]
[NativeHeader("PlatformDependent/AndroidPlayer/Source/EntryPoint.h")]
[NativeHeader("Runtime/Export/Handheld/Handheld.bindings.h")]
[Token(Token = "0x2000110")]
public class Handheld
{

	[Address(RVA = "0x1A1B8B4", Offset = "0x1A1B8B4", Length = "0x28")]
	[FreeFunction("Vibrate")]
	[Token(Token = "0x6000730")]
	public static void Vibrate() { }

}

