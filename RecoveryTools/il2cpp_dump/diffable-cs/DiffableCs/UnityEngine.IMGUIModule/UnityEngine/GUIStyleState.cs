namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIStyle.bindings.h")]
[Token(Token = "0x2000018")]
public sealed class GUIStyleState
{
	[Token(Token = "0x2000019")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A88F08", Offset = "0x1A88F08", Length = "0x14")]
		[Token(Token = "0x600013F")]
		public static IntPtr ConvertToNative(GUIStyleState guiStyleState) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400009D")]
	internal IntPtr m_Ptr; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400009E")]
	private readonly GUIStyle m_SourceStyle; //Field offset: 0x18

	[NativeProperty("textColor", False, TargetType::Field (1))]
	[Token(Token = "0x17000052")]
	public Color textColor
	{
		[Address(RVA = "0x1A88888", Offset = "0x1A88888", Length = "0x68")]
		[Token(Token = "0x6000136")]
		 set { } //Length: 104
	}

	[Address(RVA = "0x1A88DA0", Offset = "0x1A88DA0", Length = "0x44")]
	[Token(Token = "0x6000139")]
	public GUIStyleState() { }

	[Address(RVA = "0x1A88DE4", Offset = "0x1A88DE4", Length = "0x2C")]
	[Token(Token = "0x600013A")]
	private GUIStyleState(GUIStyle sourceStyle, IntPtr source) { }

	[Address(RVA = "0x1A88D14", Offset = "0x1A88D14", Length = "0x50")]
	[FreeFunction(Name = "GUIStyleState_Bindings::Cleanup", IsThreadSafe = True, HasExplicitThis = True)]
	[Token(Token = "0x6000138")]
	private void Cleanup() { }

	[Address(RVA = "0x1A88D64", Offset = "0x1A88D64", Length = "0x3C")]
	[Token(Token = "0x600013E")]
	private static void Cleanup_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A88E78", Offset = "0x1A88E78", Length = "0x90")]
	[Token(Token = "0x600013C")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A88E10", Offset = "0x1A88E10", Length = "0x68")]
	[Token(Token = "0x600013B")]
	internal static GUIStyleState GetGUIStyleState(GUIStyle sourceStyle, IntPtr source) { }

	[Address(RVA = "0x1A88CEC", Offset = "0x1A88CEC", Length = "0x28")]
	[FreeFunction(Name = "GUIStyleState_Bindings::Init", IsThreadSafe = True)]
	[Token(Token = "0x6000137")]
	private static IntPtr Init() { }

	[Address(RVA = "0x1A88888", Offset = "0x1A88888", Length = "0x68")]
	[Token(Token = "0x6000136")]
	public void set_textColor(Color value) { }

	[Address(RVA = "0x1A88CA8", Offset = "0x1A88CA8", Length = "0x44")]
	[Token(Token = "0x600013D")]
	private static void set_textColor_Injected(IntPtr _unity_self, in Color value) { }

}

