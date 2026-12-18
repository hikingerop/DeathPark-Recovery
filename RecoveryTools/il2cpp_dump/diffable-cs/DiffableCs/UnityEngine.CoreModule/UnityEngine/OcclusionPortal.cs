namespace UnityEngine;

[NativeHeader("Runtime/Camera/OcclusionPortal.h")]
[Token(Token = "0x20000D9")]
public sealed class OcclusionPortal : Component
{

	[NativeProperty("IsOpen")]
	[Token(Token = "0x170000EA")]
	public bool open
	{
		[Address(RVA = "0x1A0CB8C", Offset = "0x1A0CB8C", Length = "0x80")]
		[Token(Token = "0x60004FC")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1A0CB8C", Offset = "0x1A0CB8C", Length = "0x80")]
	[Token(Token = "0x60004FC")]
	public void set_open(bool value) { }

	[Address(RVA = "0x1A0CC0C", Offset = "0x1A0CC0C", Length = "0x44")]
	[Token(Token = "0x60004FD")]
	private static void set_open_Injected(IntPtr _unity_self, bool value) { }

}

