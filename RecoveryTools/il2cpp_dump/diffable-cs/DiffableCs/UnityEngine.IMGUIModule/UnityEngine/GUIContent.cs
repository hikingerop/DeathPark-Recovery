namespace UnityEngine;

[NativeHeader("Modules/IMGUI/GUIContent.h")]
[RequiredByNativeCode(Optional = True, GenerateProxy = True)]
[Token(Token = "0x200000C")]
public class GUIContent
{
	[Token(Token = "0x4000052")]
	private static readonly GUIContent s_Text; //Field offset: 0x0
	[Token(Token = "0x4000053")]
	private static readonly GUIContent s_Image; //Field offset: 0x8
	[Token(Token = "0x4000054")]
	private static readonly GUIContent s_TextImage; //Field offset: 0x10
	[Token(Token = "0x4000055")]
	internal static string k_ZeroWidthSpace; //Field offset: 0x18
	[Token(Token = "0x4000056")]
	public static GUIContent none; //Field offset: 0x20
	[FieldOffset(Offset = "0x10")]
	[SerializeField]
	[Token(Token = "0x400004D")]
	private string m_Text; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[SerializeField]
	[Token(Token = "0x400004E")]
	private Texture m_Image; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[SerializeField]
	[Token(Token = "0x400004F")]
	private string m_Tooltip; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000050")]
	private string m_TextWithWhitespace; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000051")]
	private Action OnTextChanged; //Field offset: 0x30

	[Token(Token = "0x14000001")]
	internal event Action OnTextChanged
	{
		[Address(RVA = "0x1A84B10", Offset = "0x1A84B10", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60000BD")]
		internal add { } //Length: 156
		[Address(RVA = "0x1A84BAC", Offset = "0x1A84BAC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x60000BE")]
		internal remove { } //Length: 156
	}

	[Token(Token = "0x17000033")]
	public Texture image
	{
		[Address(RVA = "0x1A84D9C", Offset = "0x1A84D9C", Length = "0x8")]
		[Token(Token = "0x60000C4")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000031")]
	public string text
	{
		[Address(RVA = "0x1A84C48", Offset = "0x1A84C48", Length = "0x8")]
		[Token(Token = "0x60000BF")]
		 get { } //Length: 8
		[Address(RVA = "0x1A84C50", Offset = "0x1A84C50", Length = "0x5C")]
		[Token(Token = "0x60000C0")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000032")]
	internal string textWithWhitespace
	{
		[Address(RVA = "0x1A84D24", Offset = "0x1A84D24", Length = "0x70")]
		[Token(Token = "0x60000C1")]
		internal get { } //Length: 112
		[Address(RVA = "0x1A84CAC", Offset = "0x1A84CAC", Length = "0x78")]
		[Token(Token = "0x60000C2")]
		internal set { } //Length: 120
	}

	[Token(Token = "0x17000034")]
	public string tooltip
	{
		[Address(RVA = "0x1A811A8", Offset = "0x1A811A8", Length = "0x8")]
		[Token(Token = "0x60000C5")]
		 get { } //Length: 8
		[Address(RVA = "0x1A84DA4", Offset = "0x1A84DA4", Length = "0x8")]
		[Token(Token = "0x60000C6")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1A84FEC", Offset = "0x1A84FEC", Length = "0x12C")]
	[Token(Token = "0x60000CF")]
	private static GUIContent() { }

	[Address(RVA = "0x1A84ED4", Offset = "0x1A84ED4", Length = "0x5C")]
	[Token(Token = "0x60000CB")]
	public GUIContent(GUIContent src) { }

	[Address(RVA = "0x1A84E20", Offset = "0x1A84E20", Length = "0x60")]
	[Token(Token = "0x60000CA")]
	public GUIContent(string text, Texture image, string tooltip) { }

	[Address(RVA = "0x1A84E80", Offset = "0x1A84E80", Length = "0x54")]
	[Token(Token = "0x60000C9")]
	public GUIContent(string text, string tooltip) { }

	[Address(RVA = "0x1A84DD0", Offset = "0x1A84DD0", Length = "0x50")]
	[Token(Token = "0x60000C8")]
	public GUIContent(string text) { }

	[Address(RVA = "0x1A84DAC", Offset = "0x1A84DAC", Length = "0x24")]
	[Token(Token = "0x60000C7")]
	public GUIContent() { }

	[Address(RVA = "0x1A84B10", Offset = "0x1A84B10", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60000BD")]
	internal void add_OnTextChanged(Action value) { }

	[Address(RVA = "0x1A84F30", Offset = "0x1A84F30", Length = "0x9C")]
	[Token(Token = "0x60000CD")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEngine.UIElementsModule"})]
	internal static void ClearStaticCache() { }

	[Address(RVA = "0x1A84C48", Offset = "0x1A84C48", Length = "0x8")]
	[Token(Token = "0x60000BF")]
	public string get_text() { }

	[Address(RVA = "0x1A84D24", Offset = "0x1A84D24", Length = "0x70")]
	[Token(Token = "0x60000C1")]
	internal string get_textWithWhitespace() { }

	[Address(RVA = "0x1A811A8", Offset = "0x1A811A8", Length = "0x8")]
	[Token(Token = "0x60000C5")]
	public string get_tooltip() { }

	[Address(RVA = "0x1A84BAC", Offset = "0x1A84BAC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x60000BE")]
	internal void remove_OnTextChanged(Action value) { }

	[Address(RVA = "0x1A84D9C", Offset = "0x1A84D9C", Length = "0x8")]
	[Token(Token = "0x60000C4")]
	public void set_image(Texture value) { }

	[Address(RVA = "0x1A84C50", Offset = "0x1A84C50", Length = "0x5C")]
	[Token(Token = "0x60000C0")]
	public void set_text(string value) { }

	[Address(RVA = "0x1A84CAC", Offset = "0x1A84CAC", Length = "0x78")]
	[Token(Token = "0x60000C2")]
	internal void set_textWithWhitespace(string value) { }

	[Address(RVA = "0x1A84DA4", Offset = "0x1A84DA4", Length = "0x8")]
	[Token(Token = "0x60000C6")]
	public void set_tooltip(string value) { }

	[Address(RVA = "0x1A84D94", Offset = "0x1A84D94", Length = "0x8")]
	[Token(Token = "0x60000C3")]
	internal void SetTextWithoutNotify(string value) { }

	[Address(RVA = "0x1A7EFBC", Offset = "0x1A7EFBC", Length = "0x98")]
	[Token(Token = "0x60000CC")]
	internal static GUIContent Temp(string t) { }

	[Address(RVA = "0x1A84FCC", Offset = "0x1A84FCC", Length = "0x20")]
	[Token(Token = "0x60000CE")]
	public virtual string ToString() { }

}

