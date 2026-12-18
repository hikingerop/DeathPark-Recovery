namespace UnityEngine;

[NativeConditional("ENABLE_ONSCREEN_KEYBOARD")]
[NativeHeader("Runtime/Input/KeyboardOnScreen.h")]
[NativeHeader("Runtime/Export/TouchScreenKeyboard/TouchScreenKeyboard.bindings.h")]
[Token(Token = "0x20001B1")]
public class TouchScreenKeyboard
{
	[Token(Token = "0x20001B4")]
	public static class BindingsMarshaller
	{

		[Address(RVA = "0x1A3D7A0", Offset = "0x1A3D7A0", Length = "0x14")]
		[Token(Token = "0x6000C03")]
		public static IntPtr ConvertToNative(TouchScreenKeyboard touchScreenKeyboard) { }

	}

	[Token(Token = "0x20001B3")]
	internal enum InputFieldAppearance
	{
		Customizable = 0,
		AlwaysVisible = 1,
		AlwaysHidden = 2,
	}

	[Token(Token = "0x20001B2")]
	internal enum Status
	{
		Visible = 0,
		Done = 1,
		Canceled = 2,
		LostFocus = 3,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[Token(Token = "0x4000633")]
	private static bool <disableInPlaceEditing>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000632")]
	internal IntPtr m_Ptr; //Field offset: 0x10

	[Token(Token = "0x17000207")]
	public bool active
	{
		[Address(RVA = "0x1A3D274", Offset = "0x1A3D274", Length = "0x4C")]
		[NativeName("IsActive")]
		[Token(Token = "0x6000BF0")]
		 get { } //Length: 76
		[Address(RVA = "0x1A3D2FC", Offset = "0x1A3D2FC", Length = "0x54")]
		[NativeName("SetActive")]
		[Token(Token = "0x6000BF1")]
		 set { } //Length: 84
	}

	[Token(Token = "0x1700020A")]
	public bool canGetSelection
	{
		[Address(RVA = "0x1A3D4B4", Offset = "0x1A3D4B4", Length = "0x4C")]
		[NativeName("CanGetSelection")]
		[Token(Token = "0x6000BF4")]
		 get { } //Length: 76
	}

	[Token(Token = "0x1700020B")]
	public bool canSetSelection
	{
		[Address(RVA = "0x1A3D53C", Offset = "0x1A3D53C", Length = "0x4C")]
		[NativeName("CanSetSelection")]
		[Token(Token = "0x6000BF5")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000209")]
	public int characterLimit
	{
		[Address(RVA = "0x1A3D41C", Offset = "0x1A3D41C", Length = "0x54")]
		[NativeName("SetCharacterLimit")]
		[Token(Token = "0x6000BF3")]
		 set { } //Length: 84
	}

	[Token(Token = "0x17000202")]
	internal static bool disableInPlaceEditing
	{
		[Address(RVA = "0x1A3CD0C", Offset = "0x1A3CD0C", Length = "0x48")]
		[CompilerGenerated]
		[Token(Token = "0x6000BE7")]
		internal get { } //Length: 72
	}

	[Token(Token = "0x17000205")]
	public static bool hideInput
	{
		[Address(RVA = "0x1A3D210", Offset = "0x1A3D210", Length = "0x3C")]
		[NativeName("SetInputHidden")]
		[Token(Token = "0x6000BEE")]
		 set { } //Length: 60
	}

	[Token(Token = "0x17000206")]
	public static InputFieldAppearance inputFieldAppearance
	{
		[Address(RVA = "0x1A3D24C", Offset = "0x1A3D24C", Length = "0x28")]
		[NativeName("GetInputFieldAppearance")]
		[Token(Token = "0x6000BEF")]
		 get { } //Length: 40
	}

	[Token(Token = "0x17000203")]
	public static bool isInPlaceEditingAllowed
	{
		[Address(RVA = "0x1A3CD54", Offset = "0x1A3CD54", Length = "0x6C")]
		[Token(Token = "0x6000BE8")]
		 get { } //Length: 108
	}

	[Token(Token = "0x17000201")]
	public static bool isSupported
	{
		[Address(RVA = "0x1A3CC44", Offset = "0x1A3CC44", Length = "0xC8")]
		[Token(Token = "0x6000BE6")]
		 get { } //Length: 200
	}

	[Token(Token = "0x1700020C")]
	public RangeInt selection
	{
		[Address(RVA = "0x1A3D5C4", Offset = "0x1A3D5C4", Length = "0x4C")]
		[Token(Token = "0x6000BF6")]
		 get { } //Length: 76
		[Address(RVA = "0x1A3D654", Offset = "0x1A3D654", Length = "0x108")]
		[Token(Token = "0x6000BF7")]
		 set { } //Length: 264
	}

	[Token(Token = "0x17000208")]
	public Status status
	{
		[Address(RVA = "0x1A3D394", Offset = "0x1A3D394", Length = "0x4C")]
		[NativeName("GetKeyboardStatus")]
		[Token(Token = "0x6000BF2")]
		 get { } //Length: 76
	}

	[Token(Token = "0x17000204")]
	public string text
	{
		[Address(RVA = "0x1A3CF2C", Offset = "0x1A3CF2C", Length = "0xF8")]
		[NativeName("GetText")]
		[Token(Token = "0x6000BEC")]
		 get { } //Length: 248
		[Address(RVA = "0x1A3D068", Offset = "0x1A3D068", Length = "0x164")]
		[NativeName("SetText")]
		[Token(Token = "0x6000BED")]
		 set { } //Length: 356
	}

	[Address(RVA = "0x1A3C8B0", Offset = "0x1A3C8B0", Length = "0x144")]
	[Token(Token = "0x6000BE4")]
	public TouchScreenKeyboard(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[Address(RVA = "0x1A3C798", Offset = "0x1A3C798", Length = "0x94")]
	[Token(Token = "0x6000BE2")]
	private void Destroy() { }

	[Address(RVA = "0x1A3C82C", Offset = "0x1A3C82C", Length = "0x84")]
	[Token(Token = "0x6000BE3")]
	protected virtual void Finalize() { }

	[Address(RVA = "0x1A3D274", Offset = "0x1A3D274", Length = "0x4C")]
	[NativeName("IsActive")]
	[Token(Token = "0x6000BF0")]
	public bool get_active() { }

	[Address(RVA = "0x1A3D2C0", Offset = "0x1A3D2C0", Length = "0x3C")]
	[Token(Token = "0x6000BFD")]
	private static bool get_active_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A3D4B4", Offset = "0x1A3D4B4", Length = "0x4C")]
	[NativeName("CanGetSelection")]
	[Token(Token = "0x6000BF4")]
	public bool get_canGetSelection() { }

	[Address(RVA = "0x1A3D500", Offset = "0x1A3D500", Length = "0x3C")]
	[Token(Token = "0x6000C01")]
	private static bool get_canGetSelection_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A3D53C", Offset = "0x1A3D53C", Length = "0x4C")]
	[NativeName("CanSetSelection")]
	[Token(Token = "0x6000BF5")]
	public bool get_canSetSelection() { }

	[Address(RVA = "0x1A3D588", Offset = "0x1A3D588", Length = "0x3C")]
	[Token(Token = "0x6000C02")]
	private static bool get_canSetSelection_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A3CD0C", Offset = "0x1A3CD0C", Length = "0x48")]
	[CompilerGenerated]
	[Token(Token = "0x6000BE7")]
	internal static bool get_disableInPlaceEditing() { }

	[Address(RVA = "0x1A3D24C", Offset = "0x1A3D24C", Length = "0x28")]
	[NativeName("GetInputFieldAppearance")]
	[Token(Token = "0x6000BEF")]
	public static InputFieldAppearance get_inputFieldAppearance() { }

	[Address(RVA = "0x1A3CD54", Offset = "0x1A3CD54", Length = "0x6C")]
	[Token(Token = "0x6000BE8")]
	public static bool get_isInPlaceEditingAllowed() { }

	[Address(RVA = "0x1A3CC44", Offset = "0x1A3CC44", Length = "0xC8")]
	[Token(Token = "0x6000BE6")]
	public static bool get_isSupported() { }

	[Address(RVA = "0x1A3D5C4", Offset = "0x1A3D5C4", Length = "0x4C")]
	[Token(Token = "0x6000BF6")]
	public RangeInt get_selection() { }

	[Address(RVA = "0x1A3D394", Offset = "0x1A3D394", Length = "0x4C")]
	[NativeName("GetKeyboardStatus")]
	[Token(Token = "0x6000BF2")]
	public Status get_status() { }

	[Address(RVA = "0x1A3D3E0", Offset = "0x1A3D3E0", Length = "0x3C")]
	[Token(Token = "0x6000BFF")]
	private static Status get_status_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A3CF2C", Offset = "0x1A3CF2C", Length = "0xF8")]
	[NativeName("GetText")]
	[Token(Token = "0x6000BEC")]
	public string get_text() { }

	[Address(RVA = "0x1A3D024", Offset = "0x1A3D024", Length = "0x44")]
	[Token(Token = "0x6000BFB")]
	private static void get_text_Injected(IntPtr _unity_self, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x1A3D610", Offset = "0x1A3D610", Length = "0x44")]
	[Token(Token = "0x6000BF8")]
	private static void GetSelection(out int start, out int length) { }

	[Address(RVA = "0x1A3C75C", Offset = "0x1A3C75C", Length = "0x3C")]
	[FreeFunction("TouchScreenKeyboard_Destroy", IsThreadSafe = True)]
	[Token(Token = "0x6000BE1")]
	private static void Internal_Destroy(IntPtr ptr) { }

	[Address(RVA = "0x1A3CDC0", Offset = "0x1A3CDC0", Length = "0x28")]
	[Token(Token = "0x6000BE9")]
	private static bool IsInPlaceEditingAllowed() { }

	[Address(RVA = "0x1A3CEA0", Offset = "0x1A3CEA0", Length = "0x8C")]
	[ExcludeFromDocs]
	[Token(Token = "0x6000BEB")]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure) { }

	[Address(RVA = "0x1A3CDE8", Offset = "0x1A3CDE8", Length = "0xB8")]
	[Token(Token = "0x6000BEA")]
	public static TouchScreenKeyboard Open(string text, TouchScreenKeyboardType keyboardType, bool autocorrection, bool multiline, bool secure, bool alert, string textPlaceholder, int characterLimit) { }

	[Address(RVA = "0x1A3D2FC", Offset = "0x1A3D2FC", Length = "0x54")]
	[NativeName("SetActive")]
	[Token(Token = "0x6000BF1")]
	public void set_active(bool value) { }

	[Address(RVA = "0x1A3D350", Offset = "0x1A3D350", Length = "0x44")]
	[Token(Token = "0x6000BFE")]
	private static void set_active_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1A3D41C", Offset = "0x1A3D41C", Length = "0x54")]
	[NativeName("SetCharacterLimit")]
	[Token(Token = "0x6000BF3")]
	public void set_characterLimit(int value) { }

	[Address(RVA = "0x1A3D470", Offset = "0x1A3D470", Length = "0x44")]
	[Token(Token = "0x6000C00")]
	private static void set_characterLimit_Injected(IntPtr _unity_self, int value) { }

	[Address(RVA = "0x1A3D210", Offset = "0x1A3D210", Length = "0x3C")]
	[NativeName("SetInputHidden")]
	[Token(Token = "0x6000BEE")]
	public static void set_hideInput(bool value) { }

	[Address(RVA = "0x1A3D654", Offset = "0x1A3D654", Length = "0x108")]
	[Token(Token = "0x6000BF7")]
	public void set_selection(RangeInt value) { }

	[Address(RVA = "0x1A3D068", Offset = "0x1A3D068", Length = "0x164")]
	[NativeName("SetText")]
	[Token(Token = "0x6000BED")]
	public void set_text(string value) { }

	[Address(RVA = "0x1A3D1CC", Offset = "0x1A3D1CC", Length = "0x44")]
	[Token(Token = "0x6000BFC")]
	private static void set_text_Injected(IntPtr _unity_self, ref ManagedSpanWrapper value) { }

	[Address(RVA = "0x1A3D75C", Offset = "0x1A3D75C", Length = "0x44")]
	[Token(Token = "0x6000BF9")]
	private static void SetSelection(int start, int length) { }

	[Address(RVA = "0x1A3C9F4", Offset = "0x1A3C9F4", Length = "0x1FC")]
	[FreeFunction("TouchScreenKeyboard_InternalConstructorHelper")]
	[Token(Token = "0x6000BE5")]
	private static IntPtr TouchScreenKeyboard_InternalConstructorHelper(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, string text, string textPlaceholder) { }

	[Address(RVA = "0x1A3CBF0", Offset = "0x1A3CBF0", Length = "0x54")]
	[Token(Token = "0x6000BFA")]
	private static IntPtr TouchScreenKeyboard_InternalConstructorHelper_Injected(ref TouchScreenKeyboard_InternalConstructorHelperArguments arguments, ref ManagedSpanWrapper text, ref ManagedSpanWrapper textPlaceholder) { }

}

