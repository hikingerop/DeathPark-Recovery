namespace UnityEngine.UIElements;

[Token(Token = "0x20000CB")]
public class Foldout : BindableElement, INotifyValueChanged<Boolean>
{
	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000CC")]
	internal class UxmlFactory : UxmlFactory<Foldout, UxmlTraits>
	{

		[Address(RVA = "0x1C2F308", Offset = "0x1C2F308", Length = "0x48")]
		[Token(Token = "0x6000669")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000CD")]
	internal class UxmlTraits : UxmlTraits
	{
		[FieldOffset(Offset = "0x90")]
		[Token(Token = "0x40003F4")]
		private UxmlStringAttributeDescription m_Text; //Field offset: 0x90
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40003F5")]
		private UxmlBoolAttributeDescription m_Value; //Field offset: 0x98

		[Address(RVA = "0x1C2F498", Offset = "0x1C2F498", Length = "0x108")]
		[Token(Token = "0x600066B")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C2F350", Offset = "0x1C2F350", Length = "0x148")]
		[Token(Token = "0x600066A")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40003E4")]
	internal static readonly BindingId textProperty; //Field offset: 0x0
	[Token(Token = "0x40003E5")]
	internal static readonly BindingId toggleOnLabelClickProperty; //Field offset: 0x98
	[Token(Token = "0x40003E6")]
	internal static readonly BindingId valueProperty; //Field offset: 0x130
	[Token(Token = "0x40003EA")]
	public static readonly string ussClassName; //Field offset: 0x1C8
	[Token(Token = "0x40003EB")]
	public static readonly string toggleUssClassName; //Field offset: 0x1D0
	[Token(Token = "0x40003EC")]
	public static readonly string contentUssClassName; //Field offset: 0x1D8
	[Token(Token = "0x40003ED")]
	public static readonly string inputUssClassName; //Field offset: 0x1E0
	[Token(Token = "0x40003EE")]
	public static readonly string checkmarkUssClassName; //Field offset: 0x1E8
	[Token(Token = "0x40003EF")]
	public static readonly string textUssClassName; //Field offset: 0x1F0
	[Token(Token = "0x40003F0")]
	internal static readonly string toggleInspectorUssClassName; //Field offset: 0x1F8
	[Token(Token = "0x40003F1")]
	internal static readonly string ussFoldoutDepthClassName; //Field offset: 0x200
	[Token(Token = "0x40003F2")]
	internal static readonly int ussFoldoutMaxDepth; //Field offset: 0x208
	[FieldOffset(Offset = "0x4B8")]
	[Token(Token = "0x40003E7")]
	private readonly Toggle m_Toggle; //Field offset: 0x4B8
	[FieldOffset(Offset = "0x4C0")]
	[Token(Token = "0x40003E8")]
	private VisualElement m_Container; //Field offset: 0x4C0
	[DontCreateProperty]
	[FieldOffset(Offset = "0x4C8")]
	[SerializeField]
	[Token(Token = "0x40003E9")]
	private bool m_Value; //Field offset: 0x4C8
	[FieldOffset(Offset = "0x4D0")]
	[Token(Token = "0x40003F3")]
	private KeyboardNavigationManipulator m_NavigationManipulator; //Field offset: 0x4D0

	[Token(Token = "0x170000EB")]
	public virtual VisualElement contentContainer
	{
		[Address(RVA = "0x1C2E2D0", Offset = "0x1C2E2D0", Length = "0x8")]
		[Token(Token = "0x6000658")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170000EC")]
	public virtual bool focusable
	{
		[Address(RVA = "0x1C2E2D8", Offset = "0x1C2E2D8", Length = "0x8")]
		[Token(Token = "0x6000659")]
		 get { } //Length: 8
		[Address(RVA = "0x1C2E2E0", Offset = "0x1C2E2E0", Length = "0x40")]
		[Token(Token = "0x600065A")]
		 set { } //Length: 64
	}

	[CreateProperty]
	[Token(Token = "0x170000EE")]
	public string text
	{
		[Address(RVA = "0x1C2E3D4", Offset = "0x1C2E3D4", Length = "0x18")]
		[Token(Token = "0x600065D")]
		 get { } //Length: 24
		[Address(RVA = "0x1C2E3EC", Offset = "0x1C2E3EC", Length = "0x194")]
		[Token(Token = "0x600065E")]
		 set { } //Length: 404
	}

	[Token(Token = "0x170000EA")]
	internal Toggle toggle
	{
		[Address(RVA = "0x1C2E2C8", Offset = "0x1C2E2C8", Length = "0x8")]
		[Token(Token = "0x6000657")]
		[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
		internal get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x170000ED")]
	public bool toggleOnLabelClick
	{
		[Address(RVA = "0x1C2E320", Offset = "0x1C2E320", Length = "0x18")]
		[Token(Token = "0x600065B")]
		 get { } //Length: 24
		[Address(RVA = "0x1C2E338", Offset = "0x1C2E338", Length = "0x9C")]
		[Token(Token = "0x600065C")]
		 set { } //Length: 156
	}

	[CreateProperty]
	[Token(Token = "0x170000EF")]
	public override bool value
	{
		[Address(RVA = "0x1C2E580", Offset = "0x1C2E580", Length = "0x8")]
		[Token(Token = "0x600065F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C2E588", Offset = "0x1C2E588", Length = "0x1F4")]
		[Token(Token = "0x6000660")]
		 set { } //Length: 500
	}

	[Address(RVA = "0x1C2EFF4", Offset = "0x1C2EFF4", Length = "0x2C4")]
	[Token(Token = "0x6000667")]
	private static Foldout() { }

	[Address(RVA = "0x1C2EA40", Offset = "0x1C2EA40", Length = "0x3D4")]
	[Token(Token = "0x6000665")]
	public Foldout() { }

	[Address(RVA = "0x1C2F2B8", Offset = "0x1C2F2B8", Length = "0x50")]
	[CompilerGenerated]
	[Token(Token = "0x6000668")]
	private void <.ctor>b__39_0(ChangeEvent<Boolean> evt) { }

	[Address(RVA = "0x1C2E97C", Offset = "0x1C2E97C", Length = "0xC4")]
	[Token(Token = "0x6000664")]
	private bool Apply(KeyboardNavigationOperation op) { }

	[Address(RVA = "0x1C2E918", Offset = "0x1C2E918", Length = "0x64")]
	[Token(Token = "0x6000663")]
	private void Apply(KeyboardNavigationOperation op, EventBase sourceEvent) { }

	[Address(RVA = "0x1C2E2D0", Offset = "0x1C2E2D0", Length = "0x8")]
	[Token(Token = "0x6000658")]
	public virtual VisualElement get_contentContainer() { }

	[Address(RVA = "0x1C2E2D8", Offset = "0x1C2E2D8", Length = "0x8")]
	[Token(Token = "0x6000659")]
	public virtual bool get_focusable() { }

	[Address(RVA = "0x1C2E3D4", Offset = "0x1C2E3D4", Length = "0x18")]
	[Token(Token = "0x600065D")]
	public string get_text() { }

	[Address(RVA = "0x1C2E2C8", Offset = "0x1C2E2C8", Length = "0x8")]
	[Token(Token = "0x6000657")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Toggle get_toggle() { }

	[Address(RVA = "0x1C2E320", Offset = "0x1C2E320", Length = "0x18")]
	[Token(Token = "0x600065B")]
	public bool get_toggleOnLabelClick() { }

	[Address(RVA = "0x1C2E580", Offset = "0x1C2E580", Length = "0x8")]
	[Token(Token = "0x600065F")]
	public override bool get_value() { }

	[Address(RVA = "0x1C2EE14", Offset = "0x1C2EE14", Length = "0x1E0")]
	[Token(Token = "0x6000666")]
	private void OnAttachToPanel(AttachToPanelEvent evt) { }

	[Address(RVA = "0x1C2E8D8", Offset = "0x1C2E8D8", Length = "0x40")]
	[Token(Token = "0x6000662")]
	internal virtual void OnViewDataReady() { }

	[Address(RVA = "0x1C2E2E0", Offset = "0x1C2E2E0", Length = "0x40")]
	[Token(Token = "0x600065A")]
	public virtual void set_focusable(bool value) { }

	[Address(RVA = "0x1C2E3EC", Offset = "0x1C2E3EC", Length = "0x194")]
	[Token(Token = "0x600065E")]
	public void set_text(string value) { }

	[Address(RVA = "0x1C2E338", Offset = "0x1C2E338", Length = "0x9C")]
	[Token(Token = "0x600065C")]
	public void set_toggleOnLabelClick(bool value) { }

	[Address(RVA = "0x1C2E588", Offset = "0x1C2E588", Length = "0x1F4")]
	[Token(Token = "0x6000660")]
	public override void set_value(bool value) { }

	[Address(RVA = "0x1C2E77C", Offset = "0x1C2E77C", Length = "0x15C")]
	[Token(Token = "0x6000661")]
	public override void SetValueWithoutNotify(bool newValue) { }

}

