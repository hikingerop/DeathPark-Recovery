namespace UnityEngine.UIElements;

[Token(Token = "0x2000135")]
public class RepeatButton : TextElement
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000136")]
	internal class UxmlFactory : UxmlFactory<RepeatButton, UxmlTraits>
	{

		[Address(RVA = "0x1C53268", Offset = "0x1C53268", Length = "0x48")]
		[Token(Token = "0x600097C")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000137")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0xD0")]
		[Token(Token = "0x40005F2")]
		private UxmlLongAttributeDescription m_Delay; //Field offset: 0xD0
		[FieldOffset(Offset = "0xD8")]
		[Token(Token = "0x40005F3")]
		private UxmlLongAttributeDescription m_Interval; //Field offset: 0xD8

		[Address(RVA = "0x1C53408", Offset = "0x1C53408", Length = "0xBC")]
		[Token(Token = "0x600097E")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C532B0", Offset = "0x1C532B0", Length = "0x158")]
		[Token(Token = "0x600097D")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40005F1")]
	public static readonly string ussClassName; //Field offset: 0x0
	[FieldOffset(Offset = "0x5A8")]
	[Token(Token = "0x40005EF")]
	private Clickable m_Clickable; //Field offset: 0x5A8
	[FieldOffset(Offset = "0x5B0")]
	[Token(Token = "0x40005F0")]
	private bool m_AcceptClicksIfDisabled; //Field offset: 0x5B0

	[Token(Token = "0x17000196")]
	internal bool acceptClicksIfDisabled
	{
		[Address(RVA = "0x1C53050", Offset = "0x1C53050", Length = "0x30")]
		[Token(Token = "0x6000976")]
		internal set { } //Length: 48
	}

	[Address(RVA = "0x1C53208", Offset = "0x1C53208", Length = "0x60")]
	[Token(Token = "0x600097B")]
	private static RepeatButton() { }

	[Address(RVA = "0x1C53080", Offset = "0x1C53080", Length = "0x94")]
	[Token(Token = "0x6000977")]
	public RepeatButton() { }

	[Address(RVA = "0x1C53114", Offset = "0x1C53114", Length = "0x40")]
	[Token(Token = "0x6000978")]
	public RepeatButton(Action clickEvent, long delay, long interval) { }

	[Address(RVA = "0x1C531F0", Offset = "0x1C531F0", Length = "0x18")]
	[Token(Token = "0x600097A")]
	internal void AddAction(Action clickEvent) { }

	[Address(RVA = "0x1C53050", Offset = "0x1C53050", Length = "0x30")]
	[Token(Token = "0x6000976")]
	internal void set_acceptClicksIfDisabled(bool value) { }

	[Address(RVA = "0x1C53154", Offset = "0x1C53154", Length = "0x9C")]
	[Token(Token = "0x6000979")]
	public void SetAction(Action clickEvent, long delay, long interval) { }

}

