namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIStyle.h")]
[Token(Token = "0x20000B2")]
[UsedByNativeCode]
public class RectOffset : IFormattable
{
	[Token(Token = "0x20000B3")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A00468", Offset = "0x1A00468", Length = "0x14")]
		[Token(Token = "0x6000344")]
		public static IntPtr ConvertToNative(RectOffset rectOffset) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000216")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000217")]
	private readonly object m_SourceStyle; //Field offset: 0x18

	[NativeProperty("bottom", False, TargetType::Field (1))]
	[Token(Token = "0x1700009F")]
	public int bottom
	{
		[Address(RVA = "0x1A00108", Offset = "0x1A00108", Length = "0x50")]
		[Token(Token = "0x6000339")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000A0")]
	public int horizontal
	{
		[Address(RVA = "0x1A00284", Offset = "0x1A00284", Length = "0x50")]
		[Token(Token = "0x600033A")]
		 get { } //Length: 80
	}

	[NativeProperty("left", False, TargetType::Field (1))]
	[Token(Token = "0x1700009C")]
	public int left
	{
		[Address(RVA = "0x1A00018", Offset = "0x1A00018", Length = "0x50")]
		[Token(Token = "0x6000336")]
		 get { } //Length: 80
	}

	[NativeProperty("right", False, TargetType::Field (1))]
	[Token(Token = "0x1700009D")]
	public int right
	{
		[Address(RVA = "0x1A00068", Offset = "0x1A00068", Length = "0x50")]
		[Token(Token = "0x6000337")]
		 get { } //Length: 80
	}

	[NativeProperty("top", False, TargetType::Field (1))]
	[Token(Token = "0x1700009E")]
	public int top
	{
		[Address(RVA = "0x1A000B8", Offset = "0x1A000B8", Length = "0x50")]
		[Token(Token = "0x6000338")]
		 get { } //Length: 80
	}

	[Token(Token = "0x170000A1")]
	public int vertical
	{
		[Address(RVA = "0x1A00310", Offset = "0x1A00310", Length = "0x50")]
		[Token(Token = "0x600033B")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x19FFC40", Offset = "0x19FFC40", Length = "0x44")]
	[Token(Token = "0x600032E")]
	public RectOffset() { }

	[Address(RVA = "0x19FFCAC", Offset = "0x19FFCAC", Length = "0x2C")]
	[Token(Token = "0x600032F")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.IMGUIModule"})]
	internal RectOffset(object sourceStyle, IntPtr source) { }

	[Address(RVA = "0x19FFDA0", Offset = "0x19FFDA0", Length = "0x4C")]
	[Token(Token = "0x6000333")]
	private void Destroy() { }

	[Address(RVA = "0x19FFCD8", Offset = "0x19FFCD8", Length = "0xC8")]
	[Token(Token = "0x6000330")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A00108", Offset = "0x1A00108", Length = "0x50")]
	[Token(Token = "0x6000339")]
	public int get_bottom() { }

	[Address(RVA = "0x1A00248", Offset = "0x1A00248", Length = "0x3C")]
	[Token(Token = "0x6000340")]
	private static int get_bottom_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A00284", Offset = "0x1A00284", Length = "0x50")]
	[Token(Token = "0x600033A")]
	public int get_horizontal() { }

	[Address(RVA = "0x1A002D4", Offset = "0x1A002D4", Length = "0x3C")]
	[Token(Token = "0x6000341")]
	private static int get_horizontal_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A00018", Offset = "0x1A00018", Length = "0x50")]
	[Token(Token = "0x6000336")]
	public int get_left() { }

	[Address(RVA = "0x1A00194", Offset = "0x1A00194", Length = "0x3C")]
	[Token(Token = "0x600033D")]
	private static int get_left_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A00068", Offset = "0x1A00068", Length = "0x50")]
	[Token(Token = "0x6000337")]
	public int get_right() { }

	[Address(RVA = "0x1A001D0", Offset = "0x1A001D0", Length = "0x3C")]
	[Token(Token = "0x600033E")]
	private static int get_right_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A000B8", Offset = "0x1A000B8", Length = "0x50")]
	[Token(Token = "0x6000338")]
	public int get_top() { }

	[Address(RVA = "0x1A0020C", Offset = "0x1A0020C", Length = "0x3C")]
	[Token(Token = "0x600033F")]
	private static int get_top_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A00310", Offset = "0x1A00310", Length = "0x50")]
	[Token(Token = "0x600033B")]
	public int get_vertical() { }

	[Address(RVA = "0x1A00360", Offset = "0x1A00360", Length = "0x3C")]
	[Token(Token = "0x6000342")]
	private static int get_vertical_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19FFC84", Offset = "0x19FFC84", Length = "0x28")]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x6000334")]
	private static IntPtr InternalCreate() { }

	[Address(RVA = "0x1A00158", Offset = "0x1A00158", Length = "0x3C")]
	[ThreadAndSerializationSafe]
	[Token(Token = "0x6000335")]
	private static void InternalDestroy(IntPtr ptr) { }

	[Address(RVA = "0x1A0039C", Offset = "0x1A0039C", Length = "0x78")]
	[Token(Token = "0x600033C")]
	public Rect Remove(Rect rect) { }

	[Address(RVA = "0x1A00414", Offset = "0x1A00414", Length = "0x54")]
	[Token(Token = "0x6000343")]
	private static void Remove_Injected(IntPtr _unity_self, in Rect rect, out Rect ret) { }

	[Address(RVA = "0x19FFDFC", Offset = "0x19FFDFC", Length = "0x21C")]
	[Token(Token = "0x6000332")]
	public override string ToString(string format, IFormatProvider formatProvider) { }

	[Address(RVA = "0x19FFDEC", Offset = "0x19FFDEC", Length = "0x10")]
	[Token(Token = "0x6000331")]
	public virtual string ToString() { }

}

