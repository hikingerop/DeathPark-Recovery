namespace UnityEngine;

[NativeHeader("Runtime/Export/Input/Cursor.bindings.h")]
[Token(Token = "0x2000118")]
public class Cursor
{

	[Token(Token = "0x17000150")]
	public static CursorLockMode lockState
	{
		[Address(RVA = "0x1A1D214", Offset = "0x1A1D214", Length = "0x28")]
		[Token(Token = "0x6000755")]
		 get { } //Length: 40
		[Address(RVA = "0x1A1D23C", Offset = "0x1A1D23C", Length = "0x3C")]
		[Token(Token = "0x6000756")]
		 set { } //Length: 60
	}

	[Token(Token = "0x1700014F")]
	public static bool visible
	{
		[Address(RVA = "0x1A1D1D8", Offset = "0x1A1D1D8", Length = "0x3C")]
		[Token(Token = "0x6000754")]
		 set { } //Length: 60
	}

	[Address(RVA = "0x1A1D214", Offset = "0x1A1D214", Length = "0x28")]
	[Token(Token = "0x6000755")]
	public static CursorLockMode get_lockState() { }

	[Address(RVA = "0x1A1D23C", Offset = "0x1A1D23C", Length = "0x3C")]
	[Token(Token = "0x6000756")]
	public static void set_lockState(CursorLockMode value) { }

	[Address(RVA = "0x1A1D1D8", Offset = "0x1A1D1D8", Length = "0x3C")]
	[Token(Token = "0x6000754")]
	public static void set_visible(bool value) { }

	[Address(RVA = "0x1A1D0EC", Offset = "0x1A1D0EC", Length = "0x98")]
	[Token(Token = "0x6000753")]
	public static void SetCursor(Texture2D texture, Vector2 hotspot, CursorMode cursorMode) { }

	[Address(RVA = "0x1A1D184", Offset = "0x1A1D184", Length = "0x54")]
	[Token(Token = "0x6000757")]
	private static void SetCursor_Injected(IntPtr texture, in Vector2 hotspot, CursorMode cursorMode) { }

}

