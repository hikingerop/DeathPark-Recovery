namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x2000079")]
public abstract class BasePopupField : BaseField<TValueType>
{
	[CompilerGenerated]
	[Token(Token = "0x200007B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000293")]
		public static readonly <>c<TValueType, TValueChoice> <>9; //Field offset: 0x0
		[Token(Token = "0x4000294")]
		public static EventCallback<MouseDownEvent> <>9__28_0; //Field offset: 0x0

		[Address(RVA = "0xF68EB8", Offset = "0xF68EB8", Length = "0xD8")]
		[Token(Token = "0x6000477")]
		private static <>c() { }

		[Address(RVA = "0xF68F90", Offset = "0xF68F90", Length = "0x8")]
		[Token(Token = "0x6000478")]
		public <>c() { }

		[Address(RVA = "0xF68F98", Offset = "0xF68F98", Length = "0x5C")]
		[Token(Token = "0x6000479")]
		internal void <.ctor>b__28_0(MouseDownEvent e) { }

	}

	[Token(Token = "0x200007A")]
	private class PopupTextElement : TextElement
	{

		[Address(RVA = "0x103312C", Offset = "0x103312C", Length = "0x58")]
		[Token(Token = "0x6000476")]
		public PopupTextElement() { }

		[Address(RVA = "0x1033080", Offset = "0x1033080", Length = "0xAC")]
		[Token(Token = "0x6000475")]
		protected private virtual Vector2 DoMeasure(float desiredWidth, MeasureMode widthMode, float desiredHeight, MeasureMode heightMode) { }

	}

	[Token(Token = "0x4000283")]
	internal static readonly BindingId choicesProperty; //Field offset: 0x0
	[Token(Token = "0x4000284")]
	internal static readonly BindingId textProperty; //Field offset: 0x0
	[Token(Token = "0x400028E")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x400028F")]
	public static readonly string textUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000290")]
	public static readonly string arrowUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000291")]
	public static readonly string labelUssClassName; //Field offset: 0x0
	[Token(Token = "0x4000292")]
	public static readonly string inputUssClassName; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000285")]
	internal List<TValueChoice> m_Choices; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000286")]
	private TextElement m_TextElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000287")]
	private VisualElement m_ArrowElement; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000288")]
	private IVisualElementScheduledItem m_ScheduledShowMenuItem; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000289")]
	internal Func<TValueChoice, String> m_FormatSelectedValueCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400028A")]
	internal Func<TValueChoice, String> m_FormatListItemCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400028B")]
	internal Func<IGenericMenu> createMenuCallback; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400028C")]
	internal IGenericMenu m_GenericMenu; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x400028D")]
	internal bool m_AutoCloseMenu; //Field offset: 0x0

	[CreateProperty]
	[Token(Token = "0x170000A4")]
	public override List<TValueChoice> choices
	{
		[Address(RVA = "0xF94418", Offset = "0xF94418", Length = "0x28")]
		[Token(Token = "0x6000467")]
		 get { } //Length: 40
		[Address(RVA = "0xF94440", Offset = "0xF94440", Length = "0x1B0")]
		[Token(Token = "0x6000468")]
		 set { } //Length: 432
	}

	[CreateProperty(ReadOnly = True)]
	[Token(Token = "0x170000A5")]
	public string text
	{
		[Address(RVA = "0xF947B8", Offset = "0xF947B8", Length = "0x3C")]
		[Token(Token = "0x600046A")]
		 get { } //Length: 60
	}

	[Token(Token = "0x170000A3")]
	protected TextElement textElement
	{
		[Address(RVA = "0xF943F0", Offset = "0xF943F0", Length = "0x28")]
		[Token(Token = "0x6000463")]
		 get { } //Length: 40
	}

	[Address(RVA = "0xF9552C", Offset = "0xF9552C", Length = "0x4F4")]
	[Token(Token = "0x6000474")]
	private static BasePopupField`2() { }

	[Address(RVA = "0xF947F4", Offset = "0xF947F4", Length = "0x714")]
	[Token(Token = "0x600046B")]
	internal BasePopupField`2(string label) { }

	[Token(Token = "0x6000466")]
	internal abstract void AddMenuItems(IGenericMenu menu) { }

	[Address(RVA = "0xF95040", Offset = "0xF95040", Length = "0x64")]
	[Token(Token = "0x600046F")]
	private bool ContainsPointer(int pointerId) { }

	[Address(RVA = "0xF94418", Offset = "0xF94418", Length = "0x28")]
	[Token(Token = "0x6000467")]
	public override List<TValueChoice> get_choices() { }

	[Address(RVA = "0xF947B8", Offset = "0xF947B8", Length = "0x3C")]
	[Token(Token = "0x600046A")]
	public string get_text() { }

	[Address(RVA = "0xF943F0", Offset = "0xF943F0", Length = "0x28")]
	[Token(Token = "0x6000463")]
	protected TextElement get_textElement() { }

	[Token(Token = "0x6000465")]
	internal abstract string GetListItemToDisplay(TValueType item) { }

	[Token(Token = "0x6000464")]
	internal abstract string GetValueToDisplay() { }

	[Address(RVA = "0xF950A4", Offset = "0xF950A4", Length = "0x30")]
	[Token(Token = "0x6000471")]
	private void OnNavigationSubmit(NavigationSubmitEvent evt) { }

	[Address(RVA = "0xF94F08", Offset = "0xF94F08", Length = "0x10")]
	[Token(Token = "0x600046C")]
	private void OnPointerDownEvent(PointerDownEvent evt) { }

	[Address(RVA = "0xF94FB0", Offset = "0xF94FB0", Length = "0x90")]
	[Token(Token = "0x600046E")]
	private void OnPointerMoveEvent(PointerMoveEvent evt) { }

	[Address(RVA = "0xF94F18", Offset = "0xF94F18", Length = "0x98")]
	[Token(Token = "0x600046D")]
	private void OnPointerUpEvent(PointerUpEvent evt) { }

	[Address(RVA = "0xEEC5C0", Offset = "0xEEC5C0", Length = "0x180")]
	[Token(Token = "0x6000470")]
	private void ProcessPointerDown(PointerEventBase<T> evt) { }

	[Address(RVA = "0xF94440", Offset = "0xF94440", Length = "0x1B0")]
	[Token(Token = "0x6000468")]
	public override void set_choices(List<TValueChoice> value) { }

	[Address(RVA = "0xF945F0", Offset = "0xF945F0", Length = "0x1C8")]
	[Token(Token = "0x6000469")]
	public virtual void SetValueWithoutNotify(TValueType newValue) { }

	[Address(RVA = "0xF950D4", Offset = "0xF950D4", Length = "0x248")]
	[Token(Token = "0x6000472")]
	internal void ShowMenu() { }

	[Address(RVA = "0xF9531C", Offset = "0xF9531C", Length = "0x210")]
	[Token(Token = "0x6000473")]
	protected virtual void UpdateMixedValueContent() { }

}

