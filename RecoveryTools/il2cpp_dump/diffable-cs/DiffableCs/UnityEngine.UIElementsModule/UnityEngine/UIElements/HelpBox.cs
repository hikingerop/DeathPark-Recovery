namespace UnityEngine.UIElements;

[Token(Token = "0x20000DA")]
public class HelpBox : VisualElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000DB")]
	internal class UxmlFactory : UxmlFactory<HelpBox, UxmlTraits>
	{

		[Address(RVA = "0x1C346C0", Offset = "0x1C346C0", Length = "0x48")]
		[Token(Token = "0x60006B5")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000DC")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x88")]
		[Token(Token = "0x400042E")]
		private UxmlStringAttributeDescription m_Text; //Field offset: 0x88
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x400042F")]
		private UxmlEnumAttributeDescription<HelpBoxMessageType> m_MessageType; //Field offset: 0x90

		[Address(RVA = "0x1C3485C", Offset = "0x1C3485C", Length = "0x118")]
		[Token(Token = "0x60006B7")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C34708", Offset = "0x1C34708", Length = "0x154")]
		[Token(Token = "0x60006B6")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000422")]
	internal static readonly BindingId textProperty; //Field offset: 0x0
	[Token(Token = "0x4000423")]
	internal static readonly BindingId messageTypeProperty; //Field offset: 0x98
	[Token(Token = "0x4000424")]
	public static readonly string ussClassName; //Field offset: 0x130
	[Token(Token = "0x4000425")]
	public static readonly string labelUssClassName; //Field offset: 0x138
	[Token(Token = "0x4000426")]
	public static readonly string iconUssClassName; //Field offset: 0x140
	[Token(Token = "0x4000427")]
	public static readonly string iconInfoUssClassName; //Field offset: 0x148
	[Token(Token = "0x4000428")]
	public static readonly string iconwarningUssClassName; //Field offset: 0x150
	[Token(Token = "0x4000429")]
	public static readonly string iconErrorUssClassName; //Field offset: 0x158
	[FieldOffset(Offset = "0x4A8")]
	[Token(Token = "0x400042A")]
	private HelpBoxMessageType m_HelpBoxMessageType; //Field offset: 0x4A8
	[FieldOffset(Offset = "0x4B0")]
	[Token(Token = "0x400042B")]
	private VisualElement m_Icon; //Field offset: 0x4B0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x400042C")]
	private string m_IconClass; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x400042D")]
	private Label m_Label; //Field offset: 0x4C0

	[CreateProperty]
	[Token(Token = "0x170000F7")]
	public HelpBoxMessageType messageType
	{
		[Address(RVA = "0x1C34134", Offset = "0x1C34134", Length = "0x8")]
		[Token(Token = "0x60006AE")]
		 get { } //Length: 8
		[Address(RVA = "0x1C3413C", Offset = "0x1C3413C", Length = "0x90")]
		[Token(Token = "0x60006AF")]
		 set { } //Length: 144
	}

	[CreateProperty]
	[Token(Token = "0x170000F6")]
	public string text
	{
		[Address(RVA = "0x1C34038", Offset = "0x1C34038", Length = "0x20")]
		[Token(Token = "0x60006AC")]
		 get { } //Length: 32
		[Address(RVA = "0x1C34058", Offset = "0x1C34058", Length = "0xDC")]
		[Token(Token = "0x60006AD")]
		 set { } //Length: 220
	}

	[Address(RVA = "0x1C344B0", Offset = "0x1C344B0", Length = "0x210")]
	[Token(Token = "0x60006B4")]
	private static HelpBox() { }

	[Address(RVA = "0x1C34278", Offset = "0x1C34278", Length = "0x1C")]
	[Token(Token = "0x60006B0")]
	public HelpBox() { }

	[Address(RVA = "0x1C34294", Offset = "0x1C34294", Length = "0x14C")]
	[Token(Token = "0x60006B1")]
	public HelpBox(string text, HelpBoxMessageType messageType) { }

	[Address(RVA = "0x1C34134", Offset = "0x1C34134", Length = "0x8")]
	[Token(Token = "0x60006AE")]
	public HelpBoxMessageType get_messageType() { }

	[Address(RVA = "0x1C34038", Offset = "0x1C34038", Length = "0x20")]
	[Token(Token = "0x60006AC")]
	public string get_text() { }

	[Address(RVA = "0x1C343E0", Offset = "0x1C343E0", Length = "0xD0")]
	[Token(Token = "0x60006B2")]
	private string GetIconClass(HelpBoxMessageType messageType) { }

	[Address(RVA = "0x1C3413C", Offset = "0x1C3413C", Length = "0x90")]
	[Token(Token = "0x60006AF")]
	public void set_messageType(HelpBoxMessageType value) { }

	[Address(RVA = "0x1C34058", Offset = "0x1C34058", Length = "0xDC")]
	[Token(Token = "0x60006AD")]
	public void set_text(string value) { }

	[Address(RVA = "0x1C341CC", Offset = "0x1C341CC", Length = "0xAC")]
	[Token(Token = "0x60006B3")]
	private void UpdateIcon(HelpBoxMessageType messageType) { }

}

