namespace UnityEngine.UIElements;

[Token(Token = "0x2000099")]
public class Button : TextElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200009A")]
	internal class UxmlFactory : UxmlFactory<Button, UxmlTraits>
	{

		[Address(RVA = "0x1C262D8", Offset = "0x1C262D8", Length = "0x48")]
		[Token(Token = "0x60005A2")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200009B")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x4000368")]
		private readonly UxmlImageAttributeDescription m_IconImage; //Field offset: 0xD0

		[Address(RVA = "0x1C26320", Offset = "0x1C26320", Length = "0xC0")]
		[Token(Token = "0x60005A3")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C263E0", Offset = "0x1C263E0", Length = "0x114")]
		[Token(Token = "0x60005A4")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x400035D")]
	internal static readonly BindingId iconImageProperty; //Field offset: 0x0
	[Token(Token = "0x400035E")]
	public static readonly string ussClassName; //Field offset: 0x98
	[Token(Token = "0x400035F")]
	public static readonly string iconUssClassName; //Field offset: 0xA0
	[Token(Token = "0x4000360")]
	public static readonly string iconOnlyUssClassName; //Field offset: 0xA8
	[Token(Token = "0x4000361")]
	public static readonly string imageUSSClassName; //Field offset: 0xB0
	[Token(Token = "0x4000367")]
	private static readonly string NonEmptyString; //Field offset: 0xB8
	[FieldOffset(Offset = "0x5A8")]
	[Token(Token = "0x4000362")]
	private Clickable m_Clickable; //Field offset: 0x5A8
	[FieldOffset(Offset = "0x5B0")]
	[Token(Token = "0x4000363")]
	private TextElement m_TextElement; //Field offset: 0x5B0
	[FieldOffset(Offset = "0x5B8")]
	[Token(Token = "0x4000364")]
	private Image m_ImageElement; //Field offset: 0x5B8
	[FieldOffset(Offset = "0x5C0")]
	[Token(Token = "0x4000365")]
	private Background m_IconImage; //Field offset: 0x5C0
	[FieldOffset(Offset = "0x5E0")]
	[Token(Token = "0x4000366")]
	private string m_Text; //Field offset: 0x5E0

	[Token(Token = "0x170000DF")]
	public Clickable clickable
	{
		[Address(RVA = "0x1C2572C", Offset = "0x1C2572C", Length = "0x8")]
		[Token(Token = "0x6000594")]
		 get { } //Length: 8
		[Address(RVA = "0x1C25734", Offset = "0x1C25734", Length = "0x64")]
		[Token(Token = "0x6000595")]
		 set { } //Length: 100
	}

	[CreateProperty]
	[Token(Token = "0x170000E0")]
	public Background iconImage
	{
		[Address(RVA = "0x1C25798", Offset = "0x1C25798", Length = "0x10")]
		[Token(Token = "0x6000596")]
		 get { } //Length: 16
		[Address(RVA = "0x1C257A8", Offset = "0x1C257A8", Length = "0x28C")]
		[Token(Token = "0x6000597")]
		 set { } //Length: 652
	}

	[Token(Token = "0x170000E1")]
	public virtual string text
	{
		[Address(RVA = "0x1C25CD8", Offset = "0x1C25CD8", Length = "0x24")]
		[Token(Token = "0x6000598")]
		 get { } //Length: 36
		[Address(RVA = "0x1C25CFC", Offset = "0x1C25CFC", Length = "0x168")]
		[Token(Token = "0x6000599")]
		 set { } //Length: 360
	}

	[Address(RVA = "0x1C26158", Offset = "0x1C26158", Length = "0x180")]
	[Token(Token = "0x60005A1")]
	private static Button() { }

	[Address(RVA = "0x1C25E64", Offset = "0x1C25E64", Length = "0x34")]
	[Token(Token = "0x600059A")]
	public Button() { }

	[Address(RVA = "0x1C25E98", Offset = "0x1C25E98", Length = "0x40")]
	[Token(Token = "0x600059B")]
	public Button(Background iconImage, Action clickEvent = null) { }

	[Address(RVA = "0x1C25ED8", Offset = "0x1C25ED8", Length = "0x18C")]
	[Token(Token = "0x600059C")]
	public Button(Action clickEvent) { }

	[Address(RVA = "0x1C2609C", Offset = "0x1C2609C", Length = "0xBC")]
	[Token(Token = "0x600059E")]
	protected private virtual Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	[Address(RVA = "0x1C2572C", Offset = "0x1C2572C", Length = "0x8")]
	[Token(Token = "0x6000594")]
	public Clickable get_clickable() { }

	[Address(RVA = "0x1C25798", Offset = "0x1C25798", Length = "0x10")]
	[Token(Token = "0x6000596")]
	public Background get_iconImage() { }

	[Address(RVA = "0x1C25CD8", Offset = "0x1C25CD8", Length = "0x24")]
	[Token(Token = "0x6000598")]
	public virtual string get_text() { }

	[Address(RVA = "0x1C26064", Offset = "0x1C26064", Length = "0x38")]
	[Token(Token = "0x600059D")]
	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	[Address(RVA = "0x1C25A34", Offset = "0x1C25A34", Length = "0xEC")]
	[Token(Token = "0x60005A0")]
	private void ResetButtonHierarchy() { }

	[Address(RVA = "0x1C25734", Offset = "0x1C25734", Length = "0x64")]
	[Token(Token = "0x6000595")]
	public void set_clickable(Clickable value) { }

	[Address(RVA = "0x1C257A8", Offset = "0x1C257A8", Length = "0x28C")]
	[Token(Token = "0x6000597")]
	public void set_iconImage(Background value) { }

	[Address(RVA = "0x1C25CFC", Offset = "0x1C25CFC", Length = "0x168")]
	[Token(Token = "0x6000599")]
	public virtual void set_text(string value) { }

	[Address(RVA = "0x1C25B20", Offset = "0x1C25B20", Length = "0x1B8")]
	[Token(Token = "0x600059F")]
	private void UpdateButtonHierarchy() { }

}

