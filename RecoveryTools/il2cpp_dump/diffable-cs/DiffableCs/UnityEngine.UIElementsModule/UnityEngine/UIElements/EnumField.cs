namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x20000C3")]
public class EnumField : BaseField<Enum>
{
	[CompilerGenerated]
	[Token(Token = "0x20000C6")]
	private sealed class <>c
	{
		[Token(Token = "0x40003DF")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x40003E0")]
		public static EventCallback<MouseDownEvent> <>9__31_0; //Field offset: 0x8

		[Address(RVA = "0x1C2D784", Offset = "0x1C2D784", Length = "0x5C")]
		[Token(Token = "0x6000643")]
		private static <>c() { }

		[Address(RVA = "0x1C2D7E0", Offset = "0x1C2D7E0", Length = "0x8")]
		[Token(Token = "0x6000644")]
		public <>c() { }

		[Address(RVA = "0x1C2D7E8", Offset = "0x1C2D7E8", Length = "0x5C")]
		[Token(Token = "0x6000645")]
		internal void <.ctor>b__31_0(MouseDownEvent e) { }

	}

	[Obsolete("UxmlFactory is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000C4")]
	internal class UxmlFactory : UxmlFactory<EnumField, UxmlTraits>
	{

		[Address(RVA = "0x1C2D478", Offset = "0x1C2D478", Length = "0x48")]
		[Token(Token = "0x6000640")]
		public UxmlFactory() { }

	}

	[Obsolete("UxmlTraits is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x20000C5")]
	internal class UxmlTraits : UxmlTraits<Enum>
	{
		[FieldOffset(Offset = "0x98")]
		[Token(Token = "0x40003DC")]
		private UxmlTypeAttributeDescription<Enum> m_Type; //Field offset: 0x98
		[FieldOffset(Offset = "0xA0")]
		[Token(Token = "0x40003DD")]
		private UxmlStringAttributeDescription m_Value; //Field offset: 0xA0
		[FieldOffset(Offset = "0xA8")]
		[Token(Token = "0x40003DE")]
		private UxmlBoolAttributeDescription m_IncludeObsoleteValues; //Field offset: 0xA8

		[Address(RVA = "0x1C2D700", Offset = "0x1C2D700", Length = "0x84")]
		[Token(Token = "0x6000642")]
		public UxmlTraits() { }

		[Address(RVA = "0x1C2D4C0", Offset = "0x1C2D4C0", Length = "0x240")]
		[Token(Token = "0x6000641")]
		public virtual void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc) { }

	}

	[Token(Token = "0x40003D0")]
	internal static readonly BindingId textProperty; //Field offset: 0x0
	[Token(Token = "0x40003D7")]
	public static readonly string ussClassName; //Field offset: 0x98
	[Token(Token = "0x40003D8")]
	public static readonly string textUssClassName; //Field offset: 0xA0
	[Token(Token = "0x40003D9")]
	public static readonly string arrowUssClassName; //Field offset: 0xA8
	[Token(Token = "0x40003DA")]
	public static readonly string labelUssClassName; //Field offset: 0xB0
	[Token(Token = "0x40003DB")]
	public static readonly string inputUssClassName; //Field offset: 0xB8
	[FieldOffset(Offset = "0x538")]
	[Token(Token = "0x40003D1")]
	private Type m_EnumType; //Field offset: 0x538
	[FieldOffset(Offset = "0x540")]
	[Token(Token = "0x40003D2")]
	private bool m_IncludeObsoleteValues; //Field offset: 0x540
	[FieldOffset(Offset = "0x548")]
	[Token(Token = "0x40003D3")]
	private TextElement m_TextElement; //Field offset: 0x548
	[FieldOffset(Offset = "0x550")]
	[Token(Token = "0x40003D4")]
	private VisualElement m_ArrowElement; //Field offset: 0x550
	[FieldOffset(Offset = "0x558")]
	[Token(Token = "0x40003D5")]
	private EnumData m_EnumData; //Field offset: 0x558
	[FieldOffset(Offset = "0x598")]
	[Token(Token = "0x40003D6")]
	internal Func<IGenericMenu> createMenuCallback; //Field offset: 0x598

	[Token(Token = "0x170000E5")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal bool includeObsoleteValues
	{
		[Address(RVA = "0x1C2C3AC", Offset = "0x1C2C3AC", Length = "0x8")]
		[Token(Token = "0x600062C")]
		internal get { } //Length: 8
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170000E6")]
	public string text
	{
		[Address(RVA = "0x1C2C3B4", Offset = "0x1C2C3B4", Length = "0x20")]
		[Token(Token = "0x600062D")]
		 get { } //Length: 32
	}

	[Address(RVA = "0x1C2D2D8", Offset = "0x1C2D2D8", Length = "0x19C")]
	[Token(Token = "0x600063E")]
	private static EnumField() { }

	[Address(RVA = "0x1C2C560", Offset = "0x1C2C560", Length = "0xC")]
	[Token(Token = "0x600062F")]
	public EnumField() { }

	[Address(RVA = "0x1C2C56C", Offset = "0x1C2C56C", Length = "0x374")]
	[Token(Token = "0x6000630")]
	public EnumField(string label, Enum defaultValue = null) { }

	[Address(RVA = "0x1C2D474", Offset = "0x1C2D474", Length = "0x4")]
	[CompilerGenerated]
	[Token(Token = "0x600063F")]
	private void <ShowMenu>b__42_0(object contentView) { }

	[Address(RVA = "0x1C2D0E4", Offset = "0x1C2D0E4", Length = "0x50")]
	[Token(Token = "0x600063C")]
	private void ChangeValueFromMenu(object menuItem) { }

	[Address(RVA = "0x1C2CD4C", Offset = "0x1C2CD4C", Length = "0x84")]
	[Token(Token = "0x6000638")]
	private bool ContainsPointer(int pointerId) { }

	[Address(RVA = "0x1C2C3AC", Offset = "0x1C2C3AC", Length = "0x8")]
	[Token(Token = "0x600062C")]
	internal bool get_includeObsoleteValues() { }

	[Address(RVA = "0x1C2C3B4", Offset = "0x1C2C3B4", Length = "0x20")]
	[Token(Token = "0x600062D")]
	public string get_text() { }

	[Address(RVA = "0x1C2C558", Offset = "0x1C2C558", Length = "0x8")]
	[Token(Token = "0x6000631")]
	public void Init(Enum defaultValue) { }

	[Address(RVA = "0x1C2C8E0", Offset = "0x1C2C8E0", Length = "0x108")]
	[Token(Token = "0x6000632")]
	public void Init(Enum defaultValue, bool includeObsoleteValues) { }

	[Address(RVA = "0x1C2C3D4", Offset = "0x1C2C3D4", Length = "0x184")]
	[Token(Token = "0x600062E")]
	private void Initialize(Enum defaultValue) { }

	[Address(RVA = "0x1C2CDD0", Offset = "0x1C2CDD0", Length = "0x24")]
	[Token(Token = "0x600063A")]
	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	[Address(RVA = "0x1C2CC68", Offset = "0x1C2CC68", Length = "0x58")]
	[Token(Token = "0x6000636")]
	private void OnPointerDownEvent(PointerDownEvent evt) { }

	[Address(RVA = "0x1C2CCC0", Offset = "0x1C2CCC0", Length = "0x8C")]
	[Token(Token = "0x6000637")]
	private void OnPointerMoveEvent(PointerMoveEvent evt) { }

	[Address(RVA = "0x1C2C9E8", Offset = "0x1C2C9E8", Length = "0xE4")]
	[Token(Token = "0x6000633")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void PopulateDataFromType(Type enumType) { }

	[Address(RVA = "0xF13ED4", Offset = "0xF13ED4", Length = "0x150")]
	[Token(Token = "0x6000639")]
	private void ProcessPointerDown(PointerEventBase<T> evt) { }

	[Address(RVA = "0x1C2CB98", Offset = "0x1C2CB98", Length = "0xD0")]
	[Token(Token = "0x6000634")]
	public virtual void SetValueWithoutNotify(Enum newValue) { }

	[Address(RVA = "0x1C2CDF4", Offset = "0x1C2CDF4", Length = "0x2F0")]
	[Token(Token = "0x600063B")]
	internal void ShowMenu() { }

	[Address(RVA = "0x1C2D134", Offset = "0x1C2D134", Length = "0x1A4")]
	[Token(Token = "0x600063D")]
	protected virtual void UpdateMixedValueContent() { }

	[Address(RVA = "0x1C2CACC", Offset = "0x1C2CACC", Length = "0xCC")]
	[Token(Token = "0x6000635")]
	private void UpdateValueLabel(Enum value) { }

}

