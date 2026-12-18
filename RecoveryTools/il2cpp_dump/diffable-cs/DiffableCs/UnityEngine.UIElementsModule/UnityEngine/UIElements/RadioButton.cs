namespace UnityEngine.UIElements;

[Token(Token = "0x200012E")]
public class RadioButton : BaseBoolField, IGroupBoxOption
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x200012F")]
	internal class UxmlFactory : UxmlFactory<RadioButton, UxmlTraits>
	{

		[Address(RVA = "0x1C50998", Offset = "0x1C50998", Length = "0x48")]
		[Token(Token = "0x6000953")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000130")]
	internal class UxmlTraits : BaseFieldTraits<Boolean, UxmlBoolAttributeDescription>
	{
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40005D8")]
		private UxmlStringAttributeDescription m_Text; //Field offset: 0xA0

		[Address(RVA = "0x1C50B10", Offset = "0x1C50B10", Length = "0x98")]
		[Token(Token = "0x6000955")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C509E0", Offset = "0x1C509E0", Length = "0x130")]
		[Token(Token = "0x6000954")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40005D1")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40005D2")]
	public static readonly string labelUssClassName; //Field offset: 0x8
	[Token(Token = "0x40005D3")]
	public static readonly string inputUssClassName; //Field offset: 0x10
	[Token(Token = "0x40005D4")]
	public static readonly string checkmarkBackgroundUssClassName; //Field offset: 0x18
	[Token(Token = "0x40005D5")]
	public static readonly string checkmarkUssClassName; //Field offset: 0x20
	[Token(Token = "0x40005D6")]
	public static readonly string textUssClassName; //Field offset: 0x28
	[FieldOffset(Offset = "0x560")]
	[Token(Token = "0x40005D7")]
	private VisualElement m_CheckmarkBackground; //Field offset: 0x560

	[Token(Token = "0x17000190")]
	public virtual bool value
	{
		[Address(RVA = "0x1C50064", Offset = "0x1C50064", Length = "0x5C")]
		[Token(Token = "0x6000946")]
		 get { } //Length: 92
		[Address(RVA = "0x1C500C0", Offset = "0x1C500C0", Length = "0xEC")]
		[Token(Token = "0x6000947")]
		 set { } //Length: 236
	}

	[Address(RVA = "0x1C50818", Offset = "0x1C50818", Length = "0x180")]
	[Token(Token = "0x6000952")]
	private static RadioButton() { }

	[Address(RVA = "0x1C502B8", Offset = "0x1C502B8", Length = "0x8")]
	[Token(Token = "0x6000948")]
	public RadioButton() { }

	[Address(RVA = "0x1C502C0", Offset = "0x1C502C0", Length = "0x2CC")]
	[Token(Token = "0x6000949")]
	public RadioButton(string label) { }

	[Address(RVA = "0x1C50064", Offset = "0x1C50064", Length = "0x5C")]
	[Token(Token = "0x6000946")]
	public virtual bool get_value() { }

	[Address(RVA = "0x1C50664", Offset = "0x1C50664", Length = "0x7C")]
	[Token(Token = "0x600094C")]
	protected virtual void InitLabel() { }

	[Address(RVA = "0x1C5058C", Offset = "0x1C5058C", Length = "0x6C")]
	[Token(Token = "0x600094A")]
	private void OnOptionAttachToPanel(AttachToPanelEvent evt) { }

	[Address(RVA = "0x1C505F8", Offset = "0x1C505F8", Length = "0x6C")]
	[Token(Token = "0x600094B")]
	private void OnOptionDetachFromPanel(DetachFromPanelEvent evt) { }

	[Address(RVA = "0x1C500C0", Offset = "0x1C500C0", Length = "0xEC")]
	[Token(Token = "0x6000947")]
	public virtual void set_value(bool value) { }

	[Address(RVA = "0x1C50730", Offset = "0x1C50730", Length = "0x1C")]
	[Token(Token = "0x600094F")]
	public virtual void SetValueWithoutNotify(bool newValue) { }

	[Address(RVA = "0x1C506E0", Offset = "0x1C506E0", Length = "0x40")]
	[Token(Token = "0x600094D")]
	protected virtual void ToggleValue() { }

	[Address(RVA = "0x1C50720", Offset = "0x1C50720", Length = "0x10")]
	[Token(Token = "0x600094E")]
	private override void UnityEngine.UIElements.IGroupBoxOption.SetSelected(bool selected) { }

	[Address(RVA = "0x1C501AC", Offset = "0x1C501AC", Length = "0x10C")]
	[Token(Token = "0x6000950")]
	private void UpdateCheckmark() { }

	[Address(RVA = "0x1C5074C", Offset = "0x1C5074C", Length = "0xCC")]
	[Token(Token = "0x6000951")]
	protected virtual void UpdateMixedValueContent() { }

}

