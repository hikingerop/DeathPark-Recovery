namespace UnityEngine;

[NativeHeader("Runtime/Graphics/GraphicsScriptBindings.h")]
[NativeHeader("Runtime/Graphics/ScreenManager.h")]
[NativeHeader("Runtime/Graphics/WindowLayout.h")]
[StaticAccessor("GetScreenManager()", StaticAccessorType::Dot (0))]
[Token(Token = "0x20000BB")]
public sealed class Screen
{

	[Token(Token = "0x170000AF")]
	public static Resolution currentResolution
	{
		[Address(RVA = "0x1A01804", Offset = "0x1A01804", Length = "0x44")]
		[Token(Token = "0x6000376")]
		 get { } //Length: 68
	}

	[Token(Token = "0x170000AC")]
	public static float dpi
	{
		[Address(RVA = "0x1A01750", Offset = "0x1A01750", Length = "0x28")]
		[NativeName("GetDPI")]
		[Token(Token = "0x6000372")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000B0")]
	public static bool fullScreen
	{
		[Address(RVA = "0x1A01884", Offset = "0x1A01884", Length = "0x28")]
		[NativeName("IsFullscreen")]
		[Token(Token = "0x6000377")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000AB")]
	public static int height
	{
		[Address(RVA = "0x1A01728", Offset = "0x1A01728", Length = "0x28")]
		[NativeMethod(Name = "GetHeight", IsThreadSafe = True)]
		[Token(Token = "0x6000371")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000AD")]
	public static ScreenOrientation orientation
	{
		[Address(RVA = "0x1A017A0", Offset = "0x1A017A0", Length = "0x28")]
		[Token(Token = "0x6000374")]
		 get { } //Length: 40
	}

	[Token(Token = "0x170000B1")]
	public static Rect safeArea
	{
		[Address(RVA = "0x1A018AC", Offset = "0x1A018AC", Length = "0x48")]
		[Token(Token = "0x6000378")]
		 get { } //Length: 72
	}

	[NativeProperty("ScreenTimeout")]
	[Token(Token = "0x170000AE")]
	public static int sleepTimeout
	{
		[Address(RVA = "0x1A017C8", Offset = "0x1A017C8", Length = "0x3C")]
		[Token(Token = "0x6000375")]
		 set { } //Length: 60
	}

	[Token(Token = "0x170000AA")]
	public static int width
	{
		[Address(RVA = "0x1A01700", Offset = "0x1A01700", Length = "0x28")]
		[NativeMethod(Name = "GetWidth", IsThreadSafe = True)]
		[Token(Token = "0x6000370")]
		 get { } //Length: 40
	}

	[Address(RVA = "0x1A01804", Offset = "0x1A01804", Length = "0x44")]
	[Token(Token = "0x6000376")]
	public static Resolution get_currentResolution() { }

	[Address(RVA = "0x1A01848", Offset = "0x1A01848", Length = "0x3C")]
	[Token(Token = "0x6000379")]
	private static void get_currentResolution_Injected(out Resolution ret) { }

	[Address(RVA = "0x1A01750", Offset = "0x1A01750", Length = "0x28")]
	[NativeName("GetDPI")]
	[Token(Token = "0x6000372")]
	public static float get_dpi() { }

	[Address(RVA = "0x1A01884", Offset = "0x1A01884", Length = "0x28")]
	[NativeName("IsFullscreen")]
	[Token(Token = "0x6000377")]
	public static bool get_fullScreen() { }

	[Address(RVA = "0x1A01728", Offset = "0x1A01728", Length = "0x28")]
	[NativeMethod(Name = "GetHeight", IsThreadSafe = True)]
	[Token(Token = "0x6000371")]
	public static int get_height() { }

	[Address(RVA = "0x1A017A0", Offset = "0x1A017A0", Length = "0x28")]
	[Token(Token = "0x6000374")]
	public static ScreenOrientation get_orientation() { }

	[Address(RVA = "0x1A018AC", Offset = "0x1A018AC", Length = "0x48")]
	[Token(Token = "0x6000378")]
	public static Rect get_safeArea() { }

	[Address(RVA = "0x1A018F4", Offset = "0x1A018F4", Length = "0x3C")]
	[Token(Token = "0x600037A")]
	private static void get_safeArea_Injected(out Rect ret) { }

	[Address(RVA = "0x1A01700", Offset = "0x1A01700", Length = "0x28")]
	[NativeMethod(Name = "GetWidth", IsThreadSafe = True)]
	[Token(Token = "0x6000370")]
	public static int get_width() { }

	[Address(RVA = "0x1A01778", Offset = "0x1A01778", Length = "0x28")]
	[Token(Token = "0x6000373")]
	private static ScreenOrientation GetScreenOrientation() { }

	[Address(RVA = "0x1A017C8", Offset = "0x1A017C8", Length = "0x3C")]
	[Token(Token = "0x6000375")]
	public static void set_sleepTimeout(int value) { }

}

