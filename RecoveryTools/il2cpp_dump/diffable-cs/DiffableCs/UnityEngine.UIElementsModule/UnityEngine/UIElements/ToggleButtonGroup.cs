namespace UnityEngine.UIElements;

[Token(Token = "0x2000160")]
[UxmlElement(null, new IL2CPP_TYPE_IL2CPP_TYPE_INDEX[] {typeof(Button)})]
public class ToggleButtonGroup : BaseField<ToggleButtonGroupState>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000161")]
	internal class UxmlFactory : UxmlFactory<ToggleButtonGroup, UxmlTraits>
	{

		[Address(RVA = "0x1C66950", Offset = "0x1C66950", Length = "0x48")]
		[Token(Token = "0x6000AB6")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000162")]
	internal class UxmlTraits : UxmlTraits<ToggleButtonGroupState>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40006FD")]
		private UxmlBoolAttributeDescription m_IsMultipleSelection; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40006FE")]
		private UxmlBoolAttributeDescription m_AllowEmptySelection; //Field offset: 0xA0

		[Address(RVA = "0x1C66B08", Offset = "0x1C66B08", Length = "0xD0")]
		[Token(Token = "0x6000AB8")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C66998", Offset = "0x1C66998", Length = "0x170")]
		[Token(Token = "0x6000AB7")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40006EC")]
	private static readonly string k_MaxToggleButtonGroupMessage; //Field offset: 0x0
	[Token(Token = "0x40006ED")]
	internal static readonly BindingId isMultipleSelectionProperty; //Field offset: 0x8
	[Token(Token = "0x40006EE")]
	internal static readonly BindingId allowEmptySelectionProperty; //Field offset: 0xA0
	[Token(Token = "0x40006EF")]
	public static readonly string ussClassName; //Field offset: 0x138
	[Token(Token = "0x40006F0")]
	public static readonly string containerUssClassName; //Field offset: 0x140
	[Token(Token = "0x40006F1")]
	public static readonly string buttonGroupClassName; //Field offset: 0x148
	[Token(Token = "0x40006F2")]
	public static readonly string buttonClassName; //Field offset: 0x150
	[Token(Token = "0x40006F3")]
	public static readonly string buttonLeftClassName; //Field offset: 0x158
	[Token(Token = "0x40006F4")]
	public static readonly string buttonMidClassName; //Field offset: 0x160
	[Token(Token = "0x40006F5")]
	public static readonly string buttonRightClassName; //Field offset: 0x168
	[Token(Token = "0x40006F6")]
	public static readonly string buttonStandaloneClassName; //Field offset: 0x170
	[Token(Token = "0x40006F7")]
	public static readonly string emptyStateLabelClassName; //Field offset: 0x178
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x40006F8")]
	private VisualElement m_ButtonGroupContainer; //Field offset: 0x540
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x40006F9")]
	private List<Button> m_Buttons; //Field offset: 0x548
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x40006FA")]
	private VisualElement m_EmptyLabel; //Field offset: 0x550
	[FieldOffset(Offset = "0x558")]
	[Token(Token = "0x40006FB")]
	private bool m_IsMultipleSelection; //Field offset: 0x558
	[FieldOffset(Offset = "0x559")]
	[Token(Token = "0x40006FC")]
	private bool m_AllowEmptySelection; //Field offset: 0x559

	[CreateProperty]
	[Token(Token = "0x170001D0")]
	public bool allowEmptySelection
	{
		[Address(RVA = "0x1C64C54", Offset = "0x1C64C54", Length = "0x8")]
		[Token(Token = "0x6000AA7")]
		 get { } //Length: 8
		[Address(RVA = "0x1C64C5C", Offset = "0x1C64C5C", Length = "0x22C")]
		[Token(Token = "0x6000AA8")]
		 set { } //Length: 556
	}

	[Token(Token = "0x170001D1")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C652B8", Offset = "0x1C652B8", Length = "0x10")]
		[Token(Token = "0x6000AAC")]
		 get { } //Length: 16
	}

	[CreateProperty]
	[Token(Token = "0x170001CF")]
	public bool isMultipleSelection
	{
		[Address(RVA = "0x1C64774", Offset = "0x1C64774", Length = "0x8")]
		[Token(Token = "0x6000AA5")]
		 get { } //Length: 8
		[Address(RVA = "0x1C6477C", Offset = "0x1C6477C", Length = "0x22C")]
		[Token(Token = "0x6000AA6")]
		 set { } //Length: 556
	}

	[Address(RVA = "0x1C66670", Offset = "0x1C66670", Length = "0x2E0")]
	[Token(Token = "0x6000AB5")]
	private static ToggleButtonGroup() { }

	[Address(RVA = "0x1C64FF4", Offset = "0x1C64FF4", Length = "0x2C4")]
	[Token(Token = "0x6000AAB")]
	public ToggleButtonGroup(string label, ToggleButtonGroupState toggleButtonGroupState) { }

	[Address(RVA = "0x1C64E88", Offset = "0x1C64E88", Length = "0x10")]
	[Token(Token = "0x6000AA9")]
	public ToggleButtonGroup() { }

	[Address(RVA = "0x1C64E98", Offset = "0x1C64E98", Length = "0xC")]
	[Token(Token = "0x6000AAA")]
	public ToggleButtonGroup(string label) { }

	[Address(RVA = "0x1C64C54", Offset = "0x1C64C54", Length = "0x8")]
	[Token(Token = "0x6000AA7")]
	public bool get_allowEmptySelection() { }

	[Address(RVA = "0x1C652B8", Offset = "0x1C652B8", Length = "0x10")]
	[Token(Token = "0x6000AAC")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C64774", Offset = "0x1C64774", Length = "0x8")]
	[Token(Token = "0x6000AA5")]
	public bool get_isMultipleSelection() { }

	[Address(RVA = "0x1C659D4", Offset = "0x1C659D4", Length = "0x32C")]
	[Token(Token = "0x6000AB0")]
	private void OnButtonGroupContainerElementAdded(VisualElement ve, int index) { }

	[Address(RVA = "0x1C65E74", Offset = "0x1C65E74", Length = "0x3BC")]
	[Token(Token = "0x6000AB1")]
	private void OnButtonGroupContainerElementRemoved(VisualElement ve) { }

	[Address(RVA = "0x1C66230", Offset = "0x1C66230", Length = "0x358")]
	[Token(Token = "0x6000AB3")]
	private void OnOptionChange(EventBase evt) { }

	[Address(RVA = "0x1C652C8", Offset = "0x1C652C8", Length = "0x74")]
	[Token(Token = "0x6000AAD")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C64C5C", Offset = "0x1C64C5C", Length = "0x22C")]
	[Token(Token = "0x6000AA8")]
	public void set_allowEmptySelection(bool value) { }

	[Address(RVA = "0x1C6477C", Offset = "0x1C6477C", Length = "0x22C")]
	[Token(Token = "0x6000AA6")]
	public void set_isMultipleSelection(bool value) { }

	[Address(RVA = "0x1C65838", Offset = "0x1C65838", Length = "0x19C")]
	[Token(Token = "0x6000AAF")]
	public virtual void SetValueWithoutNotify(ToggleButtonGroupState newValue) { }

	[Address(RVA = "0x1C65D00", Offset = "0x1C65D00", Length = "0x174")]
	[Token(Token = "0x6000AB4")]
	private void UpdateButtonsStyling() { }

	[Address(RVA = "0x1C6533C", Offset = "0x1C6533C", Length = "0x2A0")]
	[Token(Token = "0x6000AB2")]
	private void UpdateButtonStates(ToggleButtonGroupState options) { }

	[Address(RVA = "0x1C655DC", Offset = "0x1C655DC", Length = "0x25C")]
	[Token(Token = "0x6000AAE")]
	protected virtual void UpdateMixedValueContent() { }

}

