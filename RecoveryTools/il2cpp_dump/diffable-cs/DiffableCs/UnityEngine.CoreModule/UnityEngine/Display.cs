namespace UnityEngine;

[NativeHeader("Runtime/Graphics/DisplayManager.h")]
[Token(Token = "0x20000B8")]
[UsedByNativeCode]
public class Display
{
	[Token(Token = "0x20000B9")]
	internal sealed class DisplaysUpdatedDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1A01528", Offset = "0x1A01528", Length = "0x88")]
		[Token(Token = "0x600036A")]
		public DisplaysUpdatedDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x1A015B0", Offset = "0x1A015B0", Length = "0x14")]
		[Token(Token = "0x600036B")]
		public override void Invoke() { }

	}

	[Token(Token = "0x400021E")]
	public static Display[] displays; //Field offset: 0x0
	[Token(Token = "0x400021F")]
	private static Display _mainDisplay; //Field offset: 0x8
	[Token(Token = "0x4000220")]
	private static int m_ActiveEditorGameViewTarget; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000221")]
	private static DisplaysUpdatedDelegate onDisplaysUpdated; //Field offset: 0x18
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400021D")]
	internal IntPtr nativeDisplay; //Field offset: 0x10

	[Token(Token = "0x170000A7")]
	public RenderBuffer colorBuffer
	{
		[Address(RVA = "0x1A00FB0", Offset = "0x1A00FB0", Length = "0x98")]
		[Token(Token = "0x6000360")]
		 get { } //Length: 152
	}

	[Token(Token = "0x170000A8")]
	public static Display main
	{
		[Address(RVA = "0x1A011B8", Offset = "0x1A011B8", Length = "0x58")]
		[Token(Token = "0x6000362")]
		 get { } //Length: 88
	}

	[Token(Token = "0x170000A4")]
	public int renderingHeight
	{
		[Address(RVA = "0x1A00DA0", Offset = "0x1A00DA0", Length = "0x94")]
		[Token(Token = "0x600035D")]
		 get { } //Length: 148
	}

	[Token(Token = "0x170000A3")]
	public int renderingWidth
	{
		[Address(RVA = "0x1A00CB8", Offset = "0x1A00CB8", Length = "0x94")]
		[Token(Token = "0x600035C")]
		 get { } //Length: 148
	}

	[Token(Token = "0x170000A6")]
	public int systemHeight
	{
		[Address(RVA = "0x1A00F1C", Offset = "0x1A00F1C", Length = "0x94")]
		[Token(Token = "0x600035F")]
		 get { } //Length: 148
	}

	[Token(Token = "0x170000A5")]
	public int systemWidth
	{
		[Address(RVA = "0x1A00E34", Offset = "0x1A00E34", Length = "0x94")]
		[Token(Token = "0x600035E")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1A0141C", Offset = "0x1A0141C", Length = "0x10C")]
	[Token(Token = "0x6000369")]
	private static Display() { }

	[Address(RVA = "0x1A00C54", Offset = "0x1A00C54", Length = "0x3C")]
	[Token(Token = "0x600035A")]
	internal Display() { }

	[Address(RVA = "0x1A00C90", Offset = "0x1A00C90", Length = "0x28")]
	[Token(Token = "0x600035B")]
	internal Display(IntPtr nativeDisplay) { }

	[Address(RVA = "0x1A01388", Offset = "0x1A01388", Length = "0x94")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000364")]
	internal static void FireDisplaysUpdated() { }

	[Address(RVA = "0x1A00FB0", Offset = "0x1A00FB0", Length = "0x98")]
	[Token(Token = "0x6000360")]
	public RenderBuffer get_colorBuffer() { }

	[Address(RVA = "0x1A011B8", Offset = "0x1A011B8", Length = "0x58")]
	[Token(Token = "0x6000362")]
	public static Display get_main() { }

	[Address(RVA = "0x1A00DA0", Offset = "0x1A00DA0", Length = "0x94")]
	[Token(Token = "0x600035D")]
	public int get_renderingHeight() { }

	[Address(RVA = "0x1A00CB8", Offset = "0x1A00CB8", Length = "0x94")]
	[Token(Token = "0x600035C")]
	public int get_renderingWidth() { }

	[Address(RVA = "0x1A00F1C", Offset = "0x1A00F1C", Length = "0x94")]
	[Token(Token = "0x600035F")]
	public int get_systemHeight() { }

	[Address(RVA = "0x1A00E34", Offset = "0x1A00E34", Length = "0x94")]
	[Token(Token = "0x600035E")]
	public int get_systemWidth() { }

	[Address(RVA = "0x1A01048", Offset = "0x1A01048", Length = "0x54")]
	[FreeFunction("UnityDisplayManager_GetRenderingBuffersWrapper")]
	[Token(Token = "0x6000367")]
	private static void GetRenderingBuffersImpl(IntPtr nativeDisplay, out RenderBuffer color, out RenderBuffer depth) { }

	[Address(RVA = "0x1A00D4C", Offset = "0x1A00D4C", Length = "0x54")]
	[FreeFunction("UnityDisplayManager_DisplayRenderingResolution")]
	[Token(Token = "0x6000366")]
	private static void GetRenderingExtImpl(IntPtr nativeDisplay, out int w, out int h) { }

	[Address(RVA = "0x1A00EC8", Offset = "0x1A00EC8", Length = "0x54")]
	[FreeFunction("UnityDisplayManager_DisplaySystemResolution")]
	[Token(Token = "0x6000365")]
	private static void GetSystemExtImpl(IntPtr nativeDisplay, out int w, out int h) { }

	[Address(RVA = "0x1A01210", Offset = "0x1A01210", Length = "0x178")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000363")]
	internal static void RecreateDisplayList(IntPtr[] nativeDisplay) { }

	[Address(RVA = "0x1A0109C", Offset = "0x1A0109C", Length = "0xC0")]
	[Token(Token = "0x6000361")]
	public static Vector3 RelativeMouseAt(Vector3 inputMouseCoordinates) { }

	[Address(RVA = "0x1A0115C", Offset = "0x1A0115C", Length = "0x5C")]
	[FreeFunction("UnityDisplayManager_RelativeMouseAt")]
	[Token(Token = "0x6000368")]
	private static int RelativeMouseAtImpl(int x, int y, out int rx, out int ry) { }

}

