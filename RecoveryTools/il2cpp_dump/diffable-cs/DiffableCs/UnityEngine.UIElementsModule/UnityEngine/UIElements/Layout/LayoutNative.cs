namespace UnityEngine.UIElements.Layout;

[NativeHeader("Modules/UIElements/Core/Layout/Native/LayoutNative.h")]
[Token(Token = "0x20005B5")]
internal static class LayoutNative
{
	[Token(Token = "0x20005B7")]
	public class LayoutLogData
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400149A")]
		public LayoutNode node; //Field offset: 0x10
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x400149B")]
		public LayoutLogEventType eventType; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400149C")]
		public string message; //Field offset: 0x48

		[Address(RVA = "0x1BF378C", Offset = "0x1BF378C", Length = "0x8")]
		[Token(Token = "0x60027C7")]
		public LayoutLogData() { }

	}

	[Token(Token = "0x20005B6")]
	public enum LayoutLogEventType
	{
		None = 0,
		Error = 1,
		Measure = 2,
		Layout = 3,
		CacheUsage = 4,
		BeginLayout = 5,
		EndLayout = 6,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4001491")]
	private static Action<LayoutLogData> onLayoutLog; //Field offset: 0x0

	[Address(RVA = "0x1BF3654", Offset = "0x1BF3654", Length = "0x74")]
	[NativeMethod(IsThreadSafe = False)]
	[Token(Token = "0x60027C5")]
	internal static void CalculateLayout(IntPtr node, float parentWidth, float parentHeight, int parentDirection, IntPtr state, IntPtr exceptionGCHandle) { }

	[Address(RVA = "0x1BF36C8", Offset = "0x1BF36C8", Length = "0xC4")]
	[RequiredByNativeCode]
	[Token(Token = "0x60027C6")]
	private static void LayoutLog_Internal(IntPtr nodePtr, LayoutLogEventType type, string message) { }

}

