namespace UnityEngine.UIElements;

[Token(Token = "0x20000D2")]
public class GroupBox : BindableElement, IGroupBox
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000D3")]
	internal class UxmlFactory : UxmlFactory<GroupBox, UxmlTraits>
	{

		[Address(RVA = "0x1C332F4", Offset = "0x1C332F4", Length = "0x48")]
		[Token(Token = "0x6000697")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000D4")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x4000419")]
		private UxmlStringAttributeDescription m_Text; //Field offset: 0x90

		[Address(RVA = "0x1C3344C", Offset = "0x1C3344C", Length = "0x84")]
		[Token(Token = "0x6000699")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C3333C", Offset = "0x1C3333C", Length = "0x110")]
		[Token(Token = "0x6000698")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x4000415")]
	internal static readonly BindingId textProperty; //Field offset: 0x0
	[Token(Token = "0x4000416")]
	public static readonly string ussClassName; //Field offset: 0x98
	[Token(Token = "0x4000417")]
	public static readonly string labelUssClassName; //Field offset: 0xA0
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x4000418")]
	private Label m_TitleLabel; //Field offset: 0x4B8

	[CreateProperty]
	[Token(Token = "0x170000F3")]
	public string text
	{
		[Address(RVA = "0x1C32EFC", Offset = "0x1C32EFC", Length = "0x1C")]
		[Token(Token = "0x6000690")]
		 get { } //Length: 28
		[Address(RVA = "0x1C32F18", Offset = "0x1C32F18", Length = "0x194")]
		[Token(Token = "0x6000691")]
		 set { } //Length: 404
	}

	[Address(RVA = "0x1C331FC", Offset = "0x1C331FC", Length = "0xF8")]
	[Token(Token = "0x6000696")]
	private static GroupBox() { }

	[Address(RVA = "0x1C33164", Offset = "0x1C33164", Length = "0x8")]
	[Token(Token = "0x6000692")]
	public GroupBox() { }

	[Address(RVA = "0x1C3316C", Offset = "0x1C3316C", Length = "0x88")]
	[Token(Token = "0x6000693")]
	public GroupBox(string text) { }

	[Address(RVA = "0x1C32EFC", Offset = "0x1C32EFC", Length = "0x1C")]
	[Token(Token = "0x6000690")]
	public string get_text() { }

	[Address(RVA = "0x1C32F18", Offset = "0x1C32F18", Length = "0x194")]
	[Token(Token = "0x6000691")]
	public void set_text(string value) { }

	[Address(RVA = "0x1C331F4", Offset = "0x1C331F4", Length = "0x4")]
	[Token(Token = "0x6000694")]
	private override void UnityEngine.UIElements.IGroupBox.OnOptionAdded(IGroupBoxOption option) { }

	[Address(RVA = "0x1C331F8", Offset = "0x1C331F8", Length = "0x4")]
	[Token(Token = "0x6000695")]
	private override void UnityEngine.UIElements.IGroupBox.OnOptionRemoved(IGroupBoxOption option) { }

}

