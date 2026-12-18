namespace UnityEngine.Rendering.UI;

[Token(Token = "0x20002B2")]
public class DebugUIHandlerMessageBox : DebugUIHandlerWidget
{
	[Token(Token = "0x4000C58")]
	private static Color32 k_WarningBackgroundColor; //Field offset: 0x0
	[Token(Token = "0x4000C59")]
	private static Color32 k_WarningTextColor; //Field offset: 0x4
	[Token(Token = "0x4000C5A")]
	private static Color32 k_ErrorBackgroundColor; //Field offset: 0x8
	[Token(Token = "0x4000C5B")]
	private static Color32 k_ErrorTextColor; //Field offset: 0xC
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000C56")]
	public Text nameLabel; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000C57")]
	private MessageBox m_Field; //Field offset: 0x68

	[Address(RVA = "0x1992E68", Offset = "0x1992E68", Length = "0x88")]
	[Token(Token = "0x600129D")]
	private static DebugUIHandlerMessageBox() { }

	[Address(RVA = "0x1992E4C", Offset = "0x1992E4C", Length = "0x1C")]
	[Token(Token = "0x600129C")]
	public DebugUIHandlerMessageBox() { }

	[Address(RVA = "0x1992E44", Offset = "0x1992E44", Length = "0x8")]
	[Token(Token = "0x600129B")]
	public virtual bool OnSelection(bool fromNext, DebugUIHandlerWidget previous) { }

	[Address(RVA = "0x1992C8C", Offset = "0x1992C8C", Length = "0x178")]
	[Token(Token = "0x6001299")]
	internal virtual void SetWidget(Widget widget) { }

	[Address(RVA = "0x1992E04", Offset = "0x1992E04", Length = "0x40")]
	[Token(Token = "0x600129A")]
	private void Update() { }

}

