namespace UnityEngine.UI;

[AddComponentMenu("UI/Legacy/Input Field", 103)]
[Token(Token = "0x200002E")]
public class InputField : Selectable, IUpdateSelectedHandler, IEventSystemHandler, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler, ISubmitHandler, ICanvasElement, ILayoutElement
{
	[CompilerGenerated]
	[Token(Token = "0x2000038")]
	private sealed class <CaretBlink>d__172 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000120")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000121")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000122")]
		public InputField <>4__this; //Field offset: 0x20

		[Token(Token = "0x17000094")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1CE30F4", Offset = "0x1CE30F4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600023C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000095")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1CE3134", Offset = "0x1CE3134", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600023E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1CDBDC0", Offset = "0x1CDBDC0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000239")]
		public <CaretBlink>d__172(int <>1__state) { }

		[Address(RVA = "0x1CE2FF0", Offset = "0x1CE2FF0", Length = "0x104")]
		[Token(Token = "0x600023B")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1CE30F4", Offset = "0x1CE30F4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600023C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1CE3134", Offset = "0x1CE3134", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600023E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1CE30FC", Offset = "0x1CE30FC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600023D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1CE2FEC", Offset = "0x1CE2FEC", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600023A")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000039")]
	private sealed class <MouseDragOutsideRect>d__196 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000123")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000124")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000125")]
		public PointerEventData eventData; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000126")]
		public InputField <>4__this; //Field offset: 0x28

		[Token(Token = "0x17000096")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1CE33A8", Offset = "0x1CE33A8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000242")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000097")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1CE33E8", Offset = "0x1CE33E8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000244")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1CDE78C", Offset = "0x1CDE78C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600023F")]
		public <MouseDragOutsideRect>d__196(int <>1__state) { }

		[Address(RVA = "0x1CE3140", Offset = "0x1CE3140", Length = "0x268")]
		[Token(Token = "0x6000241")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1CE33A8", Offset = "0x1CE33A8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000242")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1CE33E8", Offset = "0x1CE33E8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000244")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1CE33B0", Offset = "0x1CE33B0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000243")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1CE313C", Offset = "0x1CE313C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000240")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000031")]
	internal enum CharacterValidation
	{
		None = 0,
		Integer = 1,
		Decimal = 2,
		Alphanumeric = 3,
		Name = 4,
		EmailAddress = 5,
	}

	[Token(Token = "0x200002F")]
	internal enum ContentType
	{
		Standard = 0,
		Autocorrected = 1,
		IntegerNumber = 2,
		DecimalNumber = 3,
		Alphanumeric = 4,
		Name = 5,
		EmailAddress = 6,
		Password = 7,
		Pin = 8,
		Custom = 9,
	}

	[Token(Token = "0x2000037")]
	internal enum EditState
	{
		Continue = 0,
		Finish = 1,
	}

	[Token(Token = "0x2000035")]
	internal class EndEditEvent : UnityEvent<String>
	{

		[Address(RVA = "0x1CD9B6C", Offset = "0x1CD9B6C", Length = "0x48")]
		[Token(Token = "0x6000237")]
		public EndEditEvent() { }

	}

	[Token(Token = "0x2000030")]
	internal enum InputType
	{
		Standard = 0,
		AutoCorrect = 1,
		Password = 2,
	}

	[Token(Token = "0x2000032")]
	internal enum LineType
	{
		SingleLine = 0,
		MultiLineSubmit = 1,
		MultiLineNewline = 2,
	}

	[Token(Token = "0x2000036")]
	internal class OnChangeEvent : UnityEvent<String>
	{

		[Address(RVA = "0x1CD9BB4", Offset = "0x1CD9BB4", Length = "0x48")]
		[Token(Token = "0x6000238")]
		public OnChangeEvent() { }

	}

	[Token(Token = "0x2000033")]
	internal sealed class OnValidateInput : MulticastDelegate
	{

		[Address(RVA = "0x1CDA230", Offset = "0x1CDA230", Length = "0xA0")]
		[Token(Token = "0x6000232")]
		public OnValidateInput(object object, IntPtr method) { }

		[Address(RVA = "0x1CE2F40", Offset = "0x1CE2F40", Length = "0x84")]
		[Token(Token = "0x6000234")]
		public override IAsyncResult BeginInvoke(string text, int charIndex, char addedChar, AsyncCallback callback, object object) { }

		[Address(RVA = "0x1CE2FC4", Offset = "0x1CE2FC4", Length = "0x28")]
		[Token(Token = "0x6000235")]
		public override char EndInvoke(IAsyncResult result) { }

		[Address(RVA = "0x1CE2F2C", Offset = "0x1CE2F2C", Length = "0x14")]
		[Token(Token = "0x6000233")]
		public override char Invoke(string text, int charIndex, char addedChar) { }

	}

	[Token(Token = "0x2000034")]
	internal class SubmitEvent : UnityEvent<String>
	{

		[Address(RVA = "0x1CD9B24", Offset = "0x1CD9B24", Length = "0x48")]
		[Token(Token = "0x6000236")]
		public SubmitEvent() { }

	}

	[Token(Token = "0x4000102")]
	private const int k_MaxTextLength = 16382; //Field offset: 0x0
	[Token(Token = "0x40000CC")]
	private static readonly Char[] kSeparators; //Field offset: 0x0
	[Token(Token = "0x4000100")]
	private const string kOculusQuestDeviceModel = "Oculus Quest"; //Field offset: 0x0
	[Token(Token = "0x40000FF")]
	private const string kEmailSpecialCharacters = "!#$%&'*+-/=?^_`{|}~"; //Field offset: 0x0
	[Token(Token = "0x40000F2")]
	private const float kVScrollSpeed = 0.1; //Field offset: 0x0
	[Token(Token = "0x40000F1")]
	private const float kHScrollSpeed = 0.05; //Field offset: 0x0
	[Token(Token = "0x40000CD")]
	private static bool s_IsQuestDeviceEvaluated; //Field offset: 0x8
	[Token(Token = "0x40000CE")]
	private static bool s_IsQuestDevice; //Field offset: 0x9
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x40000CB")]
	protected TouchScreenKeyboard m_Keyboard; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[FormerlySerializedAs("text")]
	[SerializeField]
	[Token(Token = "0x40000CF")]
	protected Text m_TextComponent; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	[Token(Token = "0x40000D0")]
	protected Graphic m_Placeholder; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	[Token(Token = "0x40000D1")]
	private ContentType m_ContentType; //Field offset: 0x118
	[FieldOffset(Offset = "0x11C")]
	[FormerlySerializedAs("inputType")]
	[SerializeField]
	[Token(Token = "0x40000D2")]
	private InputType m_InputType; //Field offset: 0x11C
	[FieldOffset(Offset = "0x120")]
	[FormerlySerializedAs("asteriskChar")]
	[SerializeField]
	[Token(Token = "0x40000D3")]
	private char m_AsteriskChar; //Field offset: 0x120
	[FieldOffset(Offset = "0x124")]
	[FormerlySerializedAs("keyboardType")]
	[SerializeField]
	[Token(Token = "0x40000D4")]
	private TouchScreenKeyboardType m_KeyboardType; //Field offset: 0x124
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[Token(Token = "0x40000D5")]
	private LineType m_LineType; //Field offset: 0x128
	[FieldOffset(Offset = "0x12C")]
	[FormerlySerializedAs("hideMobileInput")]
	[SerializeField]
	[Token(Token = "0x40000D6")]
	private bool m_HideMobileInput; //Field offset: 0x12C
	[FieldOffset(Offset = "0x130")]
	[FormerlySerializedAs("validation")]
	[SerializeField]
	[Token(Token = "0x40000D7")]
	private CharacterValidation m_CharacterValidation; //Field offset: 0x130
	[FieldOffset(Offset = "0x134")]
	[FormerlySerializedAs("characterLimit")]
	[SerializeField]
	[Token(Token = "0x40000D8")]
	private int m_CharacterLimit; //Field offset: 0x134
	[FieldOffset(Offset = "0x138")]
	[FormerlySerializedAs("onSubmit")]
	[FormerlySerializedAs("m_OnSubmit")]
	[FormerlySerializedAs("m_EndEdit")]
	[FormerlySerializedAs("m_OnEndEdit")]
	[SerializeField]
	[Token(Token = "0x40000D9")]
	private SubmitEvent m_OnSubmit; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	[Token(Token = "0x40000DA")]
	private EndEditEvent m_OnDidEndEdit; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[FormerlySerializedAs("onValueChange")]
	[FormerlySerializedAs("m_OnValueChange")]
	[SerializeField]
	[Token(Token = "0x40000DB")]
	private OnChangeEvent m_OnValueChanged; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[FormerlySerializedAs("onValidateInput")]
	[SerializeField]
	[Token(Token = "0x40000DC")]
	private OnValidateInput m_OnValidateInput; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[FormerlySerializedAs("selectionColor")]
	[SerializeField]
	[Token(Token = "0x40000DD")]
	private Color m_CaretColor; //Field offset: 0x158
	[FieldOffset(Offset = "0x168")]
	[SerializeField]
	[Token(Token = "0x40000DE")]
	private bool m_CustomCaretColor; //Field offset: 0x168
	[FieldOffset(Offset = "0x16C")]
	[SerializeField]
	[Token(Token = "0x40000DF")]
	private Color m_SelectionColor; //Field offset: 0x16C
	[FieldOffset(Offset = "0x180")]
	[FormerlySerializedAs("mValue")]
	[Multiline]
	[SerializeField]
	[Token(Token = "0x40000E0")]
	protected string m_Text; //Field offset: 0x180
	[FieldOffset(Offset = "0x188")]
	[Range(0, 4)]
	[SerializeField]
	[Token(Token = "0x40000E1")]
	private float m_CaretBlinkRate; //Field offset: 0x188
	[FieldOffset(Offset = "0x18C")]
	[Range(1, 5)]
	[SerializeField]
	[Token(Token = "0x40000E2")]
	private int m_CaretWidth; //Field offset: 0x18C
	[FieldOffset(Offset = "0x190")]
	[SerializeField]
	[Token(Token = "0x40000E3")]
	private bool m_ReadOnly; //Field offset: 0x190
	[FieldOffset(Offset = "0x191")]
	[SerializeField]
	[Token(Token = "0x40000E4")]
	private bool m_ShouldActivateOnSelect; //Field offset: 0x191
	[FieldOffset(Offset = "0x194")]
	[Token(Token = "0x40000E5")]
	protected int m_CaretPosition; //Field offset: 0x194
	[FieldOffset(Offset = "0x198")]
	[Token(Token = "0x40000E6")]
	protected int m_CaretSelectPosition; //Field offset: 0x198
	[FieldOffset(Offset = "0x1A0")]
	[Token(Token = "0x40000E7")]
	private RectTransform caretRectTrans; //Field offset: 0x1A0
	[FieldOffset(Offset = "0x1A8")]
	[Token(Token = "0x40000E8")]
	protected UIVertex[] m_CursorVerts; //Field offset: 0x1A8
	[FieldOffset(Offset = "0x1B0")]
	[Token(Token = "0x40000E9")]
	private TextGenerator m_InputTextCache; //Field offset: 0x1B0
	[FieldOffset(Offset = "0x1B8")]
	[Token(Token = "0x40000EA")]
	private CanvasRenderer m_CachedInputRenderer; //Field offset: 0x1B8
	[FieldOffset(Offset = "0x1C0")]
	[Token(Token = "0x40000EB")]
	private bool m_PreventFontCallback; //Field offset: 0x1C0
	[FieldOffset(Offset = "0x1C8")]
	[Token(Token = "0x40000EC")]
	protected Mesh m_Mesh; //Field offset: 0x1C8
	[FieldOffset(Offset = "0x1D0")]
	[Token(Token = "0x40000ED")]
	private bool m_AllowInput; //Field offset: 0x1D0
	[FieldOffset(Offset = "0x1D1")]
	[Token(Token = "0x40000EE")]
	private bool m_ShouldActivateNextUpdate; //Field offset: 0x1D1
	[FieldOffset(Offset = "0x1D2")]
	[Token(Token = "0x40000EF")]
	private bool m_UpdateDrag; //Field offset: 0x1D2
	[FieldOffset(Offset = "0x1D3")]
	[Token(Token = "0x40000F0")]
	private bool m_DragPositionOutOfBounds; //Field offset: 0x1D3
	[FieldOffset(Offset = "0x1D4")]
	[Token(Token = "0x40000F3")]
	protected bool m_CaretVisible; //Field offset: 0x1D4
	[FieldOffset(Offset = "0x1D8")]
	[Token(Token = "0x40000F4")]
	private Coroutine m_BlinkCoroutine; //Field offset: 0x1D8
	[FieldOffset(Offset = "0x1E0")]
	[Token(Token = "0x40000F5")]
	private float m_BlinkStartTime; //Field offset: 0x1E0
	[FieldOffset(Offset = "0x1E4")]
	[Token(Token = "0x40000F6")]
	protected int m_DrawStart; //Field offset: 0x1E4
	[FieldOffset(Offset = "0x1E8")]
	[Token(Token = "0x40000F7")]
	protected int m_DrawEnd; //Field offset: 0x1E8
	[FieldOffset(Offset = "0x1F0")]
	[Token(Token = "0x40000F8")]
	private Coroutine m_DragCoroutine; //Field offset: 0x1F0
	[FieldOffset(Offset = "0x1F8")]
	[Token(Token = "0x40000F9")]
	private string m_OriginalText; //Field offset: 0x1F8
	[FieldOffset(Offset = "0x200")]
	[Token(Token = "0x40000FA")]
	private bool m_WasCanceled; //Field offset: 0x200
	[FieldOffset(Offset = "0x201")]
	[Token(Token = "0x40000FB")]
	private bool m_HasDoneFocusTransition; //Field offset: 0x201
	[FieldOffset(Offset = "0x208")]
	[Token(Token = "0x40000FC")]
	private WaitForSecondsRealtime m_WaitForSecondsRealtime; //Field offset: 0x208
	[FieldOffset(Offset = "0x210")]
	[Token(Token = "0x40000FD")]
	private bool m_TouchKeyboardAllowsInPlaceEditing; //Field offset: 0x210
	[FieldOffset(Offset = "0x211")]
	[Token(Token = "0x40000FE")]
	private bool m_IsCompositionActive; //Field offset: 0x211
	[FieldOffset(Offset = "0x218")]
	[Token(Token = "0x4000101")]
	private Event m_ProcessingEvent; //Field offset: 0x218

	[Token(Token = "0x17000084")]
	public char asteriskChar
	{
		[Address(RVA = "0x1CDB370", Offset = "0x1CDB370", Length = "0x8")]
		[Token(Token = "0x60001C2")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDB378", Offset = "0x1CDB378", Length = "0x6C")]
		[Token(Token = "0x60001C3")]
		 set { } //Length: 108
	}

	[Token(Token = "0x1700006A")]
	protected TextGenerator cachedInputTextGenerator
	{
		[Address(RVA = "0x1CD9D40", Offset = "0x1CD9D40", Length = "0x64")]
		[Token(Token = "0x6000190")]
		 get { } //Length: 100
	}

	[Token(Token = "0x1700006F")]
	public float caretBlinkRate
	{
		[Address(RVA = "0x1CDA75C", Offset = "0x1CDA75C", Length = "0x8")]
		[Token(Token = "0x600019A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDA764", Offset = "0x1CDA764", Length = "0x74")]
		[Token(Token = "0x600019B")]
		 set { } //Length: 116
	}

	[Token(Token = "0x17000073")]
	public Color caretColor
	{
		[Address(RVA = "0x1CDABE0", Offset = "0x1CDABE0", Length = "0x44")]
		[Token(Token = "0x60001A2")]
		 get { } //Length: 68
		[Address(RVA = "0x1CDAC24", Offset = "0x1CDAC24", Length = "0x2C")]
		[Token(Token = "0x60001A3")]
		 set { } //Length: 44
	}

	[Token(Token = "0x17000089")]
	public int caretPosition
	{
		[Address(RVA = "0x1CDB500", Offset = "0x1CDB500", Length = "0x24")]
		[Token(Token = "0x60001CB")]
		 get { } //Length: 36
		[Address(RVA = "0x1CDB524", Offset = "0x1CDB524", Length = "0x28")]
		[Token(Token = "0x60001CC")]
		 set { } //Length: 40
	}

	[Token(Token = "0x17000086")]
	protected int caretPositionInternal
	{
		[Address(RVA = "0x1CDB420", Offset = "0x1CDB420", Length = "0x24")]
		[Token(Token = "0x60001C6")]
		 get { } //Length: 36
		[Address(RVA = "0x1CDB444", Offset = "0x1CDB444", Length = "0x34")]
		[Token(Token = "0x60001C7")]
		 set { } //Length: 52
	}

	[Token(Token = "0x17000087")]
	protected int caretSelectPositionInternal
	{
		[Address(RVA = "0x1CDB478", Offset = "0x1CDB478", Length = "0x24")]
		[Token(Token = "0x60001C8")]
		 get { } //Length: 36
		[Address(RVA = "0x1CDB49C", Offset = "0x1CDB49C", Length = "0x34")]
		[Token(Token = "0x60001C9")]
		 set { } //Length: 52
	}

	[Token(Token = "0x17000070")]
	public int caretWidth
	{
		[Address(RVA = "0x1CDA82C", Offset = "0x1CDA82C", Length = "0x8")]
		[Token(Token = "0x600019C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDA834", Offset = "0x1CDA834", Length = "0x6C")]
		[Token(Token = "0x600019D")]
		 set { } //Length: 108
	}

	[Token(Token = "0x1700007B")]
	public int characterLimit
	{
		[Address(RVA = "0x1CDAE40", Offset = "0x1CDAE40", Length = "0x8")]
		[Token(Token = "0x60001B2")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDAE48", Offset = "0x1CDAE48", Length = "0xB4")]
		[Token(Token = "0x60001B3")]
		 set { } //Length: 180
	}

	[Token(Token = "0x17000081")]
	public CharacterValidation characterValidation
	{
		[Address(RVA = "0x1CDB2C8", Offset = "0x1CDB2C8", Length = "0x8")]
		[Token(Token = "0x60001BD")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDB2D0", Offset = "0x1CDB2D0", Length = "0x7C")]
		[Token(Token = "0x60001BE")]
		 set { } //Length: 124
	}

	[Token(Token = "0x1700008C")]
	private static string clipboard
	{
		[Address(RVA = "0x1CDC044", Offset = "0x1CDC044", Length = "0x50")]
		[Token(Token = "0x60001DD")]
		private get { } //Length: 80
		[Address(RVA = "0x1CDC094", Offset = "0x1CDC094", Length = "0x58")]
		[Token(Token = "0x60001DE")]
		private set { } //Length: 88
	}

	[Token(Token = "0x17000068")]
	private string compositionString
	{
		[Address(RVA = "0x1CD9908", Offset = "0x1CD9908", Length = "0x94")]
		[Token(Token = "0x600018D")]
		private get { } //Length: 148
	}

	[Token(Token = "0x1700007C")]
	public ContentType contentType
	{
		[Address(RVA = "0x1CDAEFC", Offset = "0x1CDAEFC", Length = "0x8")]
		[Token(Token = "0x60001B4")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDAF04", Offset = "0x1CDAF04", Length = "0x6C")]
		[Token(Token = "0x60001B5")]
		 set { } //Length: 108
	}

	[Token(Token = "0x17000074")]
	public bool customCaretColor
	{
		[Address(RVA = "0x1CDAC50", Offset = "0x1CDAC50", Length = "0x8")]
		[Token(Token = "0x60001A4")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDAC58", Offset = "0x1CDAC58", Length = "0x1C")]
		[Token(Token = "0x60001A5")]
		 set { } //Length: 28
	}

	[Token(Token = "0x17000092")]
	public override float flexibleHeight
	{
		[Address(RVA = "0x1CE2E74", Offset = "0x1CE2E74", Length = "0x8")]
		[Token(Token = "0x600022E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008F")]
	public override float flexibleWidth
	{
		[Address(RVA = "0x1CE2D2C", Offset = "0x1CE2D2C", Length = "0x8")]
		[Token(Token = "0x600022B")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000088")]
	private bool hasSelection
	{
		[Address(RVA = "0x1CDB4D0", Offset = "0x1CDB4D0", Length = "0x30")]
		[Token(Token = "0x60001CA")]
		private get { } //Length: 48
	}

	[Token(Token = "0x17000067")]
	private BaseInput input
	{
		[Address(RVA = "0x1CD97F8", Offset = "0x1CD97F8", Length = "0x110")]
		[Token(Token = "0x600018C")]
		private get { } //Length: 272
	}

	[Token(Token = "0x1700007E")]
	public InputType inputType
	{
		[Address(RVA = "0x1CDB1A0", Offset = "0x1CDB1A0", Length = "0x8")]
		[Token(Token = "0x60001B8")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDB1A8", Offset = "0x1CDB1A8", Length = "0x7C")]
		[Token(Token = "0x60001B9")]
		 set { } //Length: 124
	}

	[Token(Token = "0x1700006E")]
	public bool isFocused
	{
		[Address(RVA = "0x1CDA754", Offset = "0x1CDA754", Length = "0x8")]
		[Token(Token = "0x6000199")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000080")]
	public TouchScreenKeyboardType keyboardType
	{
		[Address(RVA = "0x1CDB244", Offset = "0x1CDB244", Length = "0x8")]
		[Token(Token = "0x60001BB")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDB24C", Offset = "0x1CDB24C", Length = "0x7C")]
		[Token(Token = "0x60001BC")]
		 set { } //Length: 124
	}

	[Token(Token = "0x17000093")]
	public override int layoutPriority
	{
		[Address(RVA = "0x1CE2E7C", Offset = "0x1CE2E7C", Length = "0x8")]
		[Token(Token = "0x600022F")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700007D")]
	public LineType lineType
	{
		[Address(RVA = "0x1CDB078", Offset = "0x1CDB078", Length = "0x8")]
		[Token(Token = "0x60001B6")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDB080", Offset = "0x1CDB080", Length = "0xB8")]
		[Token(Token = "0x60001B7")]
		 set { } //Length: 184
	}

	[Token(Token = "0x17000069")]
	protected Mesh mesh
	{
		[Address(RVA = "0x1CD9CA0", Offset = "0x1CD9CA0", Length = "0xA0")]
		[Token(Token = "0x600018F")]
		 get { } //Length: 160
	}

	[Token(Token = "0x17000090")]
	public override float minHeight
	{
		[Address(RVA = "0x1CE2D34", Offset = "0x1CE2D34", Length = "0x8")]
		[Token(Token = "0x600022C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700008D")]
	public override float minWidth
	{
		[Address(RVA = "0x1CE2BD8", Offset = "0x1CE2BD8", Length = "0x8")]
		[Token(Token = "0x6000229")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000083")]
	public bool multiLine
	{
		[Address(RVA = "0x1CDB35C", Offset = "0x1CDB35C", Length = "0x14")]
		[Token(Token = "0x60001C1")]
		 get { } //Length: 20
	}

	[Token(Token = "0x17000076")]
	public EndEditEvent onEndEdit
	{
		[Address(RVA = "0x1CDACB4", Offset = "0x1CDACB4", Length = "0x8")]
		[Token(Token = "0x60001A8")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDACBC", Offset = "0x1CDACBC", Length = "0x58")]
		[Token(Token = "0x60001A9")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000077")]
	public SubmitEvent onSubmit
	{
		[Address(RVA = "0x1CDAD14", Offset = "0x1CDAD14", Length = "0x8")]
		[Token(Token = "0x60001AA")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDAD1C", Offset = "0x1CDAD1C", Length = "0x58")]
		[Token(Token = "0x60001AB")]
		 set { } //Length: 88
	}

	[Token(Token = "0x1700007A")]
	public OnValidateInput onValidateInput
	{
		[Address(RVA = "0x1CDADE0", Offset = "0x1CDADE0", Length = "0x8")]
		[Token(Token = "0x60001B0")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDADE8", Offset = "0x1CDADE8", Length = "0x58")]
		[Token(Token = "0x60001B1")]
		 set { } //Length: 88
	}

	[Obsolete("onValueChange has been renamed to onValueChanged")]
	[Token(Token = "0x17000078")]
	public OnChangeEvent onValueChange
	{
		[Address(RVA = "0x1CDAD74", Offset = "0x1CDAD74", Length = "0x8")]
		[Token(Token = "0x60001AC")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDAD7C", Offset = "0x1CDAD7C", Length = "0x4")]
		[Token(Token = "0x60001AD")]
		 set { } //Length: 4
	}

	[Token(Token = "0x17000079")]
	public OnChangeEvent onValueChanged
	{
		[Address(RVA = "0x1CDADD8", Offset = "0x1CDADD8", Length = "0x8")]
		[Token(Token = "0x60001AE")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDAD80", Offset = "0x1CDAD80", Length = "0x58")]
		[Token(Token = "0x60001AF")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000072")]
	public Graphic placeholder
	{
		[Address(RVA = "0x1CDAB80", Offset = "0x1CDAB80", Length = "0x8")]
		[Token(Token = "0x60001A0")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDAB88", Offset = "0x1CDAB88", Length = "0x58")]
		[Token(Token = "0x60001A1")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000091")]
	public override float preferredHeight
	{
		[Address(RVA = "0x1CE2D3C", Offset = "0x1CE2D3C", Length = "0x138")]
		[Token(Token = "0x600022D")]
		 get { } //Length: 312
	}

	[Token(Token = "0x1700008E")]
	public override float preferredWidth
	{
		[Address(RVA = "0x1CE2BE0", Offset = "0x1CE2BE0", Length = "0x14C")]
		[Token(Token = "0x600022A")]
		 get { } //Length: 332
	}

	[Token(Token = "0x17000082")]
	public bool readOnly
	{
		[Address(RVA = "0x1CDB34C", Offset = "0x1CDB34C", Length = "0x8")]
		[Token(Token = "0x60001BF")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDB354", Offset = "0x1CDB354", Length = "0x8")]
		[Token(Token = "0x60001C0")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700008A")]
	public int selectionAnchorPosition
	{
		[Address(RVA = "0x1CDB5FC", Offset = "0x1CDB5FC", Length = "0x24")]
		[Token(Token = "0x60001CD")]
		 get { } //Length: 36
		[Address(RVA = "0x1CDB54C", Offset = "0x1CDB54C", Length = "0x58")]
		[Token(Token = "0x60001CE")]
		 set { } //Length: 88
	}

	[Token(Token = "0x17000075")]
	public Color selectionColor
	{
		[Address(RVA = "0x1CDAC74", Offset = "0x1CDAC74", Length = "0x14")]
		[Token(Token = "0x60001A6")]
		 get { } //Length: 20
		[Address(RVA = "0x1CDAC88", Offset = "0x1CDAC88", Length = "0x2C")]
		[Token(Token = "0x60001A7")]
		 set { } //Length: 44
	}

	[Token(Token = "0x1700008B")]
	public int selectionFocusPosition
	{
		[Address(RVA = "0x1CDB620", Offset = "0x1CDB620", Length = "0x24")]
		[Token(Token = "0x60001CF")]
		 get { } //Length: 36
		[Address(RVA = "0x1CDB5A4", Offset = "0x1CDB5A4", Length = "0x58")]
		[Token(Token = "0x60001D0")]
		 set { } //Length: 88
	}

	[Token(Token = "0x1700006C")]
	public override bool shouldActivateOnSelect
	{
		[Address(RVA = "0x1CD9E98", Offset = "0x1CD9E98", Length = "0x70")]
		[Token(Token = "0x6000194")]
		 get { } //Length: 112
		[Address(RVA = "0x1CD9E90", Offset = "0x1CD9E90", Length = "0x8")]
		[Token(Token = "0x6000193")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700006B")]
	public bool shouldHideMobileInput
	{
		[Address(RVA = "0x1CD9E08", Offset = "0x1CD9E08", Length = "0x88")]
		[Token(Token = "0x6000192")]
		 get { } //Length: 136
		[Address(RVA = "0x1CD9DA4", Offset = "0x1CD9DA4", Length = "0x64")]
		[Token(Token = "0x6000191")]
		 set { } //Length: 100
	}

	[Token(Token = "0x1700006D")]
	public string text
	{
		[Address(RVA = "0x1CD9F08", Offset = "0x1CD9F08", Length = "0x8")]
		[Token(Token = "0x6000195")]
		 get { } //Length: 8
		[Address(RVA = "0x1CD9F10", Offset = "0x1CD9F10", Length = "0x8")]
		[Token(Token = "0x6000196")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000071")]
	public Text textComponent
	{
		[Address(RVA = "0x1CDA8F8", Offset = "0x1CDA8F8", Length = "0x8")]
		[Token(Token = "0x600019E")]
		 get { } //Length: 8
		[Address(RVA = "0x1CDA900", Offset = "0x1CDA900", Length = "0x280")]
		[Token(Token = "0x600019F")]
		 set { } //Length: 640
	}

	[Token(Token = "0x1700007F")]
	public TouchScreenKeyboard touchScreenKeyboard
	{
		[Address(RVA = "0x1CDB23C", Offset = "0x1CDB23C", Length = "0x8")]
		[Token(Token = "0x60001BA")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000085")]
	public bool wasCanceled
	{
		[Address(RVA = "0x1CDB3E4", Offset = "0x1CDB3E4", Length = "0x8")]
		[Token(Token = "0x60001C4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1CE2E84", Offset = "0x1CE2E84", Length = "0xA0")]
	[Token(Token = "0x6000230")]
	private static InputField() { }

	[Address(RVA = "0x1CD999C", Offset = "0x1CD999C", Length = "0x188")]
	[Token(Token = "0x600018E")]
	protected InputField() { }

	[Address(RVA = "0x1CE29B8", Offset = "0x1CE29B8", Length = "0x120")]
	[Token(Token = "0x600021B")]
	public void ActivateInputField() { }

	[Address(RVA = "0x1CDCAC8", Offset = "0x1CDCAC8", Length = "0x328")]
	[Token(Token = "0x600021C")]
	private void ActivateInputFieldInternal() { }

	[Address(RVA = "0x1CE03A8", Offset = "0x1CE03A8", Length = "0xBC")]
	[Token(Token = "0x6000208")]
	protected override void Append(string input) { }

	[Address(RVA = "0x1CE0464", Offset = "0x1CE0464", Length = "0x264")]
	[Token(Token = "0x6000209")]
	protected override void Append(char input) { }

	[Address(RVA = "0x1CDCDF0", Offset = "0x1CDCDF0", Length = "0x500")]
	[Token(Token = "0x6000215")]
	private void AssignPositioningIfNeeded() { }

	[Address(RVA = "0x1CDB644", Offset = "0x1CDB644", Length = "0xC0")]
	[Token(Token = "0x60001D1")]
	protected virtual void Awake() { }

	[Address(RVA = "0x1CDEDE8", Offset = "0x1CDEDE8", Length = "0x110")]
	[Token(Token = "0x6000201")]
	private void Backspace() { }

	[Address(RVA = "0x1CE2BD0", Offset = "0x1CE2BD0", Length = "0x4")]
	[Token(Token = "0x6000227")]
	public override void CalculateLayoutInputHorizontal() { }

	[Address(RVA = "0x1CE2BD4", Offset = "0x1CE2BD4", Length = "0x4")]
	[Token(Token = "0x6000228")]
	public override void CalculateLayoutInputVertical() { }

	[Address(RVA = "0x1CDBD60", Offset = "0x1CDBD60", Length = "0x60")]
	[IteratorStateMachine(typeof(<CaretBlink>d__172))]
	[Token(Token = "0x60001D5")]
	private IEnumerator CaretBlink() { }

	[Address(RVA = "0x1CDB3EC", Offset = "0x1CDB3EC", Length = "0x34")]
	[Token(Token = "0x60001C5")]
	protected void ClampPos(ref int pos) { }

	[Address(RVA = "0x1CE2880", Offset = "0x1CE2880", Length = "0x138")]
	[Token(Token = "0x6000218")]
	private void CreateCursorVerts() { }

	[Address(RVA = "0x1CDBB80", Offset = "0x1CDBB80", Length = "0x17C")]
	[Token(Token = "0x600021F")]
	public void DeactivateInputField() { }

	[Address(RVA = "0x1CDF040", Offset = "0x1CDF040", Length = "0x1B0")]
	[Token(Token = "0x60001FF")]
	private void Delete() { }

	[Address(RVA = "0x1CDF830", Offset = "0x1CDF830", Length = "0x110")]
	[Token(Token = "0x60001F8")]
	private int DetermineCharacterLine(int charPos, TextGenerator generator) { }

	[Address(RVA = "0x1CE2BA4", Offset = "0x1CE2BA4", Length = "0x2C")]
	[Token(Token = "0x6000226")]
	protected virtual void DoStateTransition(SelectionState state, bool instant) { }

	[Address(RVA = "0x1CDAF70", Offset = "0x1CDAF70", Length = "0x108")]
	[Token(Token = "0x6000222")]
	private void EnforceContentType() { }

	[Address(RVA = "0x1CD9BFC", Offset = "0x1CD9BFC", Length = "0xA4")]
	[Token(Token = "0x6000223")]
	private void EnforceTextHOverflow() { }

	[Address(RVA = "0x1CDF6D4", Offset = "0x1CDF6D4", Length = "0xBC")]
	[Token(Token = "0x60001F4")]
	private int FindtNextWordBegin() { }

	[Address(RVA = "0x1CDF790", Offset = "0x1CDF790", Length = "0xA0")]
	[Token(Token = "0x60001F6")]
	private int FindtPrevWordBegin() { }

	[Address(RVA = "0x1CE13C8", Offset = "0x1CE13C8", Length = "0x4")]
	[Token(Token = "0x600020F")]
	public void ForceLabelUpdate() { }

	[Address(RVA = "0x1CDEEF8", Offset = "0x1CDEEF8", Length = "0xA4")]
	[Token(Token = "0x6000200")]
	private void ForwardSpace() { }

	[Address(RVA = "0x1CE1A38", Offset = "0x1CE1A38", Length = "0x714")]
	[Token(Token = "0x6000217")]
	private void GenerateCaret(VertexHelper vbo, Vector2 roundingOffset) { }

	[Address(RVA = "0x1CE214C", Offset = "0x1CE214C", Length = "0x734")]
	[Token(Token = "0x6000219")]
	private void GenerateHighlight(VertexHelper vbo, Vector2 roundingOffset) { }

	[Address(RVA = "0x1CDB370", Offset = "0x1CDB370", Length = "0x8")]
	[Token(Token = "0x60001C2")]
	public char get_asteriskChar() { }

	[Address(RVA = "0x1CD9D40", Offset = "0x1CD9D40", Length = "0x64")]
	[Token(Token = "0x6000190")]
	protected TextGenerator get_cachedInputTextGenerator() { }

	[Address(RVA = "0x1CDA75C", Offset = "0x1CDA75C", Length = "0x8")]
	[Token(Token = "0x600019A")]
	public float get_caretBlinkRate() { }

	[Address(RVA = "0x1CDABE0", Offset = "0x1CDABE0", Length = "0x44")]
	[Token(Token = "0x60001A2")]
	public Color get_caretColor() { }

	[Address(RVA = "0x1CDB500", Offset = "0x1CDB500", Length = "0x24")]
	[Token(Token = "0x60001CB")]
	public int get_caretPosition() { }

	[Address(RVA = "0x1CDB420", Offset = "0x1CDB420", Length = "0x24")]
	[Token(Token = "0x60001C6")]
	protected int get_caretPositionInternal() { }

	[Address(RVA = "0x1CDB478", Offset = "0x1CDB478", Length = "0x24")]
	[Token(Token = "0x60001C8")]
	protected int get_caretSelectPositionInternal() { }

	[Address(RVA = "0x1CDA82C", Offset = "0x1CDA82C", Length = "0x8")]
	[Token(Token = "0x600019C")]
	public int get_caretWidth() { }

	[Address(RVA = "0x1CDAE40", Offset = "0x1CDAE40", Length = "0x8")]
	[Token(Token = "0x60001B2")]
	public int get_characterLimit() { }

	[Address(RVA = "0x1CDB2C8", Offset = "0x1CDB2C8", Length = "0x8")]
	[Token(Token = "0x60001BD")]
	public CharacterValidation get_characterValidation() { }

	[Address(RVA = "0x1CDC044", Offset = "0x1CDC044", Length = "0x50")]
	[Token(Token = "0x60001DD")]
	private static string get_clipboard() { }

	[Address(RVA = "0x1CD9908", Offset = "0x1CD9908", Length = "0x94")]
	[Token(Token = "0x600018D")]
	private string get_compositionString() { }

	[Address(RVA = "0x1CDAEFC", Offset = "0x1CDAEFC", Length = "0x8")]
	[Token(Token = "0x60001B4")]
	public ContentType get_contentType() { }

	[Address(RVA = "0x1CDAC50", Offset = "0x1CDAC50", Length = "0x8")]
	[Token(Token = "0x60001A4")]
	public bool get_customCaretColor() { }

	[Address(RVA = "0x1CE2E74", Offset = "0x1CE2E74", Length = "0x8")]
	[Token(Token = "0x600022E")]
	public override float get_flexibleHeight() { }

	[Address(RVA = "0x1CE2D2C", Offset = "0x1CE2D2C", Length = "0x8")]
	[Token(Token = "0x600022B")]
	public override float get_flexibleWidth() { }

	[Address(RVA = "0x1CDB4D0", Offset = "0x1CDB4D0", Length = "0x30")]
	[Token(Token = "0x60001CA")]
	private bool get_hasSelection() { }

	[Address(RVA = "0x1CD97F8", Offset = "0x1CD97F8", Length = "0x110")]
	[Token(Token = "0x600018C")]
	private BaseInput get_input() { }

	[Address(RVA = "0x1CDB1A0", Offset = "0x1CDB1A0", Length = "0x8")]
	[Token(Token = "0x60001B8")]
	public InputType get_inputType() { }

	[Address(RVA = "0x1CDA754", Offset = "0x1CDA754", Length = "0x8")]
	[Token(Token = "0x6000199")]
	public bool get_isFocused() { }

	[Address(RVA = "0x1CDB244", Offset = "0x1CDB244", Length = "0x8")]
	[Token(Token = "0x60001BB")]
	public TouchScreenKeyboardType get_keyboardType() { }

	[Address(RVA = "0x1CE2E7C", Offset = "0x1CE2E7C", Length = "0x8")]
	[Token(Token = "0x600022F")]
	public override int get_layoutPriority() { }

	[Address(RVA = "0x1CDB078", Offset = "0x1CDB078", Length = "0x8")]
	[Token(Token = "0x60001B6")]
	public LineType get_lineType() { }

	[Address(RVA = "0x1CD9CA0", Offset = "0x1CD9CA0", Length = "0xA0")]
	[Token(Token = "0x600018F")]
	protected Mesh get_mesh() { }

	[Address(RVA = "0x1CE2D34", Offset = "0x1CE2D34", Length = "0x8")]
	[Token(Token = "0x600022C")]
	public override float get_minHeight() { }

	[Address(RVA = "0x1CE2BD8", Offset = "0x1CE2BD8", Length = "0x8")]
	[Token(Token = "0x6000229")]
	public override float get_minWidth() { }

	[Address(RVA = "0x1CDB35C", Offset = "0x1CDB35C", Length = "0x14")]
	[Token(Token = "0x60001C1")]
	public bool get_multiLine() { }

	[Address(RVA = "0x1CDACB4", Offset = "0x1CDACB4", Length = "0x8")]
	[Token(Token = "0x60001A8")]
	public EndEditEvent get_onEndEdit() { }

	[Address(RVA = "0x1CDAD14", Offset = "0x1CDAD14", Length = "0x8")]
	[Token(Token = "0x60001AA")]
	public SubmitEvent get_onSubmit() { }

	[Address(RVA = "0x1CDADE0", Offset = "0x1CDADE0", Length = "0x8")]
	[Token(Token = "0x60001B0")]
	public OnValidateInput get_onValidateInput() { }

	[Address(RVA = "0x1CDAD74", Offset = "0x1CDAD74", Length = "0x8")]
	[Token(Token = "0x60001AC")]
	public OnChangeEvent get_onValueChange() { }

	[Address(RVA = "0x1CDADD8", Offset = "0x1CDADD8", Length = "0x8")]
	[Token(Token = "0x60001AE")]
	public OnChangeEvent get_onValueChanged() { }

	[Address(RVA = "0x1CDAB80", Offset = "0x1CDAB80", Length = "0x8")]
	[Token(Token = "0x60001A0")]
	public Graphic get_placeholder() { }

	[Address(RVA = "0x1CE2D3C", Offset = "0x1CE2D3C", Length = "0x138")]
	[Token(Token = "0x600022D")]
	public override float get_preferredHeight() { }

	[Address(RVA = "0x1CE2BE0", Offset = "0x1CE2BE0", Length = "0x14C")]
	[Token(Token = "0x600022A")]
	public override float get_preferredWidth() { }

	[Address(RVA = "0x1CDB34C", Offset = "0x1CDB34C", Length = "0x8")]
	[Token(Token = "0x60001BF")]
	public bool get_readOnly() { }

	[Address(RVA = "0x1CDB5FC", Offset = "0x1CDB5FC", Length = "0x24")]
	[Token(Token = "0x60001CD")]
	public int get_selectionAnchorPosition() { }

	[Address(RVA = "0x1CDAC74", Offset = "0x1CDAC74", Length = "0x14")]
	[Token(Token = "0x60001A6")]
	public Color get_selectionColor() { }

	[Address(RVA = "0x1CDB620", Offset = "0x1CDB620", Length = "0x24")]
	[Token(Token = "0x60001CF")]
	public int get_selectionFocusPosition() { }

	[Address(RVA = "0x1CD9E98", Offset = "0x1CD9E98", Length = "0x70")]
	[Token(Token = "0x6000194")]
	public override bool get_shouldActivateOnSelect() { }

	[Address(RVA = "0x1CD9E08", Offset = "0x1CD9E08", Length = "0x88")]
	[Token(Token = "0x6000192")]
	public bool get_shouldHideMobileInput() { }

	[Address(RVA = "0x1CD9F08", Offset = "0x1CD9F08", Length = "0x8")]
	[Token(Token = "0x6000195")]
	public string get_text() { }

	[Address(RVA = "0x1CDA8F8", Offset = "0x1CDA8F8", Length = "0x8")]
	[Token(Token = "0x600019E")]
	public Text get_textComponent() { }

	[Address(RVA = "0x1CDB23C", Offset = "0x1CDB23C", Length = "0x8")]
	[Token(Token = "0x60001BA")]
	public TouchScreenKeyboard get_touchScreenKeyboard() { }

	[Address(RVA = "0x1CDB3E4", Offset = "0x1CDB3E4", Length = "0x8")]
	[Token(Token = "0x60001C4")]
	public bool get_wasCanceled() { }

	[Address(RVA = "0x1CDE03C", Offset = "0x1CDE03C", Length = "0x294")]
	[Token(Token = "0x60001E8")]
	protected int GetCharacterIndexFromPosition(Vector2 pos) { }

	[Address(RVA = "0x1CDC254", Offset = "0x1CDC254", Length = "0xB4")]
	[Token(Token = "0x60001E2")]
	private RangeInt GetInternalSelection() { }

	[Address(RVA = "0x1CDE2D0", Offset = "0x1CDE2D0", Length = "0x164")]
	[Token(Token = "0x600020D")]
	private static int GetLineEndPosition(TextGenerator gen, int line) { }

	[Address(RVA = "0x1CE1278", Offset = "0x1CE1278", Length = "0x150")]
	[Token(Token = "0x600020C")]
	private static int GetLineStartPosition(TextGenerator gen, int line) { }

	[Address(RVA = "0x1CDEF9C", Offset = "0x1CDEF9C", Length = "0xA4")]
	[Token(Token = "0x60001F3")]
	private string GetSelectedString() { }

	[Address(RVA = "0x1CDDE2C", Offset = "0x1CDDE2C", Length = "0x210")]
	[Token(Token = "0x60001E7")]
	private int GetUnclampedCharacterLineFromPosition(Vector2 pos, TextGenerator generator) { }

	[Address(RVA = "0x1CE17FC", Offset = "0x1CE17FC", Length = "0x4")]
	[Token(Token = "0x6000213")]
	public override void GraphicUpdateComplete() { }

	[Address(RVA = "0x1CDC1A4", Offset = "0x1CDC1A4", Length = "0x30")]
	[Token(Token = "0x60001E0")]
	private bool InPlaceEditing() { }

	[Address(RVA = "0x1CDC1D4", Offset = "0x1CDC1D4", Length = "0x80")]
	[Token(Token = "0x60001E1")]
	private bool InPlaceEditingChanged() { }

	[Address(RVA = "0x1CE0224", Offset = "0x1CE0224", Length = "0x104")]
	[Token(Token = "0x6000202")]
	private void Insert(char c) { }

	[Address(RVA = "0x1CE120C", Offset = "0x1CE120C", Length = "0x6C")]
	[Token(Token = "0x600020B")]
	private bool IsSelectionVisible() { }

	[Address(RVA = "0x1CDF4D8", Offset = "0x1CDF4D8", Length = "0x70")]
	[Token(Token = "0x60001F0")]
	private bool IsValidChar(char c) { }

	[Address(RVA = "0x1CDE9D8", Offset = "0x1CDE9D8", Length = "0x410")]
	[Token(Token = "0x60001EF")]
	protected EditState KeyPressed(Event evt) { }

	[Address(RVA = "0x1CDC4C8", Offset = "0x1CDC4C8", Length = "0x600")]
	[Token(Token = "0x60001E5")]
	protected override void LateUpdate() { }

	[Address(RVA = "0x1CE17F8", Offset = "0x1CE17F8", Length = "0x4")]
	[Token(Token = "0x6000212")]
	public override void LayoutComplete() { }

	[Address(RVA = "0x1CDFC98", Offset = "0x1CDFC98", Length = "0x2B4")]
	[Token(Token = "0x60001FA")]
	private int LineDownCharacterPosition(int originalPos, bool goToLastChar) { }

	[Address(RVA = "0x1CDF940", Offset = "0x1CDF940", Length = "0x358")]
	[Token(Token = "0x60001F9")]
	private int LineUpCharacterPosition(int originalPos, bool goToFirstChar) { }

	[Address(RVA = "0x1CDA8A0", Offset = "0x1CDA8A0", Length = "0x58")]
	[Token(Token = "0x6000210")]
	private void MarkGeometryAsDirty() { }

	[Address(RVA = "0x1CDE434", Offset = "0x1CDE434", Length = "0xD8")]
	[Token(Token = "0x60001E9")]
	private bool MayDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CDE720", Offset = "0x1CDE720", Length = "0x6C")]
	[IteratorStateMachine(typeof(<MouseDragOutsideRect>d__196))]
	[Token(Token = "0x60001EC")]
	private IEnumerator MouseDragOutsideRect(PointerEventData eventData) { }

	[Address(RVA = "0x1CDF4D0", Offset = "0x1CDF4D0", Length = "0x8")]
	[Token(Token = "0x60001FB")]
	private void MoveDown(bool shift) { }

	[Address(RVA = "0x1CDFF4C", Offset = "0x1CDFF4C", Length = "0x160")]
	[Token(Token = "0x60001FC")]
	private void MoveDown(bool shift, bool goToLastChar) { }

	[Address(RVA = "0x1CDF238", Offset = "0x1CDF238", Length = "0x148")]
	[Token(Token = "0x60001F7")]
	private void MoveLeft(bool shift, bool ctrl) { }

	[Address(RVA = "0x1CDF380", Offset = "0x1CDF380", Length = "0x148")]
	[Token(Token = "0x60001F5")]
	private void MoveRight(bool shift, bool ctrl) { }

	[Address(RVA = "0x1CDBF68", Offset = "0x1CDBF68", Length = "0x60")]
	[Token(Token = "0x60001DB")]
	public void MoveTextEnd(bool shift) { }

	[Address(RVA = "0x1CDBFC8", Offset = "0x1CDBFC8", Length = "0x7C")]
	[Token(Token = "0x60001DC")]
	public void MoveTextStart(bool shift) { }

	[Address(RVA = "0x1CDF4C8", Offset = "0x1CDF4C8", Length = "0x8")]
	[Token(Token = "0x60001FD")]
	private void MoveUp(bool shift) { }

	[Address(RVA = "0x1CE00AC", Offset = "0x1CE00AC", Length = "0x178")]
	[Token(Token = "0x60001FE")]
	private void MoveUp(bool shift, bool goToFirstChar) { }

	[Address(RVA = "0x1CDE50C", Offset = "0x1CDE50C", Length = "0x20")]
	[Token(Token = "0x60001EA")]
	public override void OnBeginDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CE2B30", Offset = "0x1CE2B30", Length = "0x2C")]
	[Token(Token = "0x6000220")]
	public virtual void OnDeselect(BaseEventData eventData) { }

	[Address(RVA = "0x1CDBCFC", Offset = "0x1CDBCFC", Length = "0x64")]
	[Token(Token = "0x60001D4")]
	protected virtual void OnDestroy() { }

	[Address(RVA = "0x1CDB958", Offset = "0x1CDB958", Length = "0x228")]
	[Token(Token = "0x60001D3")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1CDE52C", Offset = "0x1CDE52C", Length = "0x1F4")]
	[Token(Token = "0x60001EB")]
	public override void OnDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CDB704", Offset = "0x1CDB704", Length = "0x254")]
	[Token(Token = "0x60001D2")]
	protected virtual void OnEnable() { }

	[Address(RVA = "0x1CDE7B4", Offset = "0x1CDE7B4", Length = "0x1C")]
	[Token(Token = "0x60001ED")]
	public override void OnEndDrag(PointerEventData eventData) { }

	[Address(RVA = "0x1CE1800", Offset = "0x1CE1800", Length = "0x238")]
	[Token(Token = "0x6000216")]
	private void OnFillVBO(Mesh vbo) { }

	[Address(RVA = "0x1CDBF2C", Offset = "0x1CDBF2C", Length = "0x4")]
	[Token(Token = "0x60001D9")]
	protected void OnFocus() { }

	[Address(RVA = "0x1CE2B14", Offset = "0x1CE2B14", Length = "0x1C")]
	[Token(Token = "0x600021E")]
	public override void OnPointerClick(PointerEventData eventData) { }

	[Address(RVA = "0x1CDE7D0", Offset = "0x1CDE7D0", Length = "0x208")]
	[Token(Token = "0x60001EE")]
	public virtual void OnPointerDown(PointerEventData eventData) { }

	[Address(RVA = "0x1CE2AD8", Offset = "0x1CE2AD8", Length = "0x3C")]
	[Token(Token = "0x600021D")]
	public virtual void OnSelect(BaseEventData eventData) { }

	[Address(RVA = "0x1CE2B5C", Offset = "0x1CE2B5C", Length = "0x48")]
	[Token(Token = "0x6000221")]
	public override void OnSubmit(BaseEventData eventData) { }

	[Address(RVA = "0x1CDF54C", Offset = "0x1CDF54C", Length = "0x188")]
	[Token(Token = "0x60001F2")]
	public override void OnUpdateSelected(BaseEventData eventData) { }

	[Address(RVA = "0x1CDF548", Offset = "0x1CDF548", Length = "0x4")]
	[Token(Token = "0x60001F1")]
	public void ProcessEvent(Event e) { }

	[Address(RVA = "0x1CE13CC", Offset = "0x1CE13CC", Length = "0x10")]
	[Token(Token = "0x6000211")]
	public override void Rebuild(CanvasUpdate update) { }

	[Address(RVA = "0x1CDDA88", Offset = "0x1CDDA88", Length = "0x3A4")]
	[Obsolete("This function is no longer used. Please use RectTransformUtility.ScreenPointToLocalPointInRectangle() instead.")]
	[Token(Token = "0x60001E6")]
	public Vector2 ScreenToLocal(Vector2 screen) { }

	[Address(RVA = "0x1CDBF30", Offset = "0x1CDBF30", Length = "0x38")]
	[Token(Token = "0x60001DA")]
	protected void SelectAll() { }

	[Address(RVA = "0x1CE0328", Offset = "0x1CE0328", Length = "0x80")]
	[Token(Token = "0x6000206")]
	protected void SendOnEndEdit() { }

	[Address(RVA = "0x1CDD2F0", Offset = "0x1CDD2F0", Length = "0x80")]
	[Token(Token = "0x6000207")]
	protected void SendOnSubmit() { }

	[Address(RVA = "0x1CDA2D0", Offset = "0x1CDA2D0", Length = "0x80")]
	[Token(Token = "0x6000205")]
	private void SendOnValueChanged() { }

	[Address(RVA = "0x1CDDA70", Offset = "0x1CDDA70", Length = "0x18")]
	[Token(Token = "0x6000204")]
	private void SendOnValueChangedAndUpdateLabel() { }

	[Address(RVA = "0x1CDB378", Offset = "0x1CDB378", Length = "0x6C")]
	[Token(Token = "0x60001C3")]
	public void set_asteriskChar(char value) { }

	[Address(RVA = "0x1CDA764", Offset = "0x1CDA764", Length = "0x74")]
	[Token(Token = "0x600019B")]
	public void set_caretBlinkRate(float value) { }

	[Address(RVA = "0x1CDAC24", Offset = "0x1CDAC24", Length = "0x2C")]
	[Token(Token = "0x60001A3")]
	public void set_caretColor(Color value) { }

	[Address(RVA = "0x1CDB524", Offset = "0x1CDB524", Length = "0x28")]
	[Token(Token = "0x60001CC")]
	public void set_caretPosition(int value) { }

	[Address(RVA = "0x1CDB444", Offset = "0x1CDB444", Length = "0x34")]
	[Token(Token = "0x60001C7")]
	protected void set_caretPositionInternal(int value) { }

	[Address(RVA = "0x1CDB49C", Offset = "0x1CDB49C", Length = "0x34")]
	[Token(Token = "0x60001C9")]
	protected void set_caretSelectPositionInternal(int value) { }

	[Address(RVA = "0x1CDA834", Offset = "0x1CDA834", Length = "0x6C")]
	[Token(Token = "0x600019D")]
	public void set_caretWidth(int value) { }

	[Address(RVA = "0x1CDAE48", Offset = "0x1CDAE48", Length = "0xB4")]
	[Token(Token = "0x60001B3")]
	public void set_characterLimit(int value) { }

	[Address(RVA = "0x1CDB2D0", Offset = "0x1CDB2D0", Length = "0x7C")]
	[Token(Token = "0x60001BE")]
	public void set_characterValidation(CharacterValidation value) { }

	[Address(RVA = "0x1CDC094", Offset = "0x1CDC094", Length = "0x58")]
	[Token(Token = "0x60001DE")]
	private static void set_clipboard(string value) { }

	[Address(RVA = "0x1CDAF04", Offset = "0x1CDAF04", Length = "0x6C")]
	[Token(Token = "0x60001B5")]
	public void set_contentType(ContentType value) { }

	[Address(RVA = "0x1CDAC58", Offset = "0x1CDAC58", Length = "0x1C")]
	[Token(Token = "0x60001A5")]
	public void set_customCaretColor(bool value) { }

	[Address(RVA = "0x1CDB1A8", Offset = "0x1CDB1A8", Length = "0x7C")]
	[Token(Token = "0x60001B9")]
	public void set_inputType(InputType value) { }

	[Address(RVA = "0x1CDB24C", Offset = "0x1CDB24C", Length = "0x7C")]
	[Token(Token = "0x60001BC")]
	public void set_keyboardType(TouchScreenKeyboardType value) { }

	[Address(RVA = "0x1CDB080", Offset = "0x1CDB080", Length = "0xB8")]
	[Token(Token = "0x60001B7")]
	public void set_lineType(LineType value) { }

	[Address(RVA = "0x1CDACBC", Offset = "0x1CDACBC", Length = "0x58")]
	[Token(Token = "0x60001A9")]
	public void set_onEndEdit(EndEditEvent value) { }

	[Address(RVA = "0x1CDAD1C", Offset = "0x1CDAD1C", Length = "0x58")]
	[Token(Token = "0x60001AB")]
	public void set_onSubmit(SubmitEvent value) { }

	[Address(RVA = "0x1CDADE8", Offset = "0x1CDADE8", Length = "0x58")]
	[Token(Token = "0x60001B1")]
	public void set_onValidateInput(OnValidateInput value) { }

	[Address(RVA = "0x1CDAD7C", Offset = "0x1CDAD7C", Length = "0x4")]
	[Token(Token = "0x60001AD")]
	public void set_onValueChange(OnChangeEvent value) { }

	[Address(RVA = "0x1CDAD80", Offset = "0x1CDAD80", Length = "0x58")]
	[Token(Token = "0x60001AF")]
	public void set_onValueChanged(OnChangeEvent value) { }

	[Address(RVA = "0x1CDAB88", Offset = "0x1CDAB88", Length = "0x58")]
	[Token(Token = "0x60001A1")]
	public void set_placeholder(Graphic value) { }

	[Address(RVA = "0x1CDB354", Offset = "0x1CDB354", Length = "0x8")]
	[Token(Token = "0x60001C0")]
	public void set_readOnly(bool value) { }

	[Address(RVA = "0x1CDB54C", Offset = "0x1CDB54C", Length = "0x58")]
	[Token(Token = "0x60001CE")]
	public void set_selectionAnchorPosition(int value) { }

	[Address(RVA = "0x1CDAC88", Offset = "0x1CDAC88", Length = "0x2C")]
	[Token(Token = "0x60001A7")]
	public void set_selectionColor(Color value) { }

	[Address(RVA = "0x1CDB5A4", Offset = "0x1CDB5A4", Length = "0x58")]
	[Token(Token = "0x60001D0")]
	public void set_selectionFocusPosition(int value) { }

	[Address(RVA = "0x1CD9E90", Offset = "0x1CD9E90", Length = "0x8")]
	[Token(Token = "0x6000193")]
	public override void set_shouldActivateOnSelect(bool value) { }

	[Address(RVA = "0x1CD9DA4", Offset = "0x1CD9DA4", Length = "0x64")]
	[Token(Token = "0x6000191")]
	public void set_shouldHideMobileInput(bool value) { }

	[Address(RVA = "0x1CD9F10", Offset = "0x1CD9F10", Length = "0x8")]
	[Token(Token = "0x6000196")]
	public void set_text(string value) { }

	[Address(RVA = "0x1CDA900", Offset = "0x1CDA900", Length = "0x280")]
	[Token(Token = "0x600019F")]
	public void set_textComponent(Text value) { }

	[Address(RVA = "0x1CDA7D8", Offset = "0x1CDA7D8", Length = "0x54")]
	[Token(Token = "0x60001D7")]
	private void SetCaretActive() { }

	[Address(RVA = "0x1CDBDE8", Offset = "0x1CDBDE8", Length = "0x34")]
	[Token(Token = "0x60001D6")]
	private void SetCaretVisible() { }

	[Address(RVA = "0x1CE06C8", Offset = "0x1CE06C8", Length = "0xB44")]
	[Token(Token = "0x600020E")]
	private void SetDrawRangeToContainCaretPosition(int caretPos) { }

	[Address(RVA = "0x1CD9F18", Offset = "0x1CD9F18", Length = "0x310")]
	[Token(Token = "0x6000198")]
	private void SetText(string value, bool sendCallback = true) { }

	[Address(RVA = "0x1CDA228", Offset = "0x1CDA228", Length = "0x8")]
	[Token(Token = "0x6000197")]
	public void SetTextWithoutNotify(string input) { }

	[Address(RVA = "0x1CDB224", Offset = "0x1CDB224", Length = "0x18")]
	[Token(Token = "0x6000225")]
	private void SetToCustom() { }

	[Address(RVA = "0x1CDB138", Offset = "0x1CDB138", Length = "0x68")]
	[Token(Token = "0x6000224")]
	private void SetToCustomIfContentTypeIsNot(ContentType[] allowedContentTypes) { }

	[Address(RVA = "0x1CDC0EC", Offset = "0x1CDC0EC", Length = "0xB8")]
	[Token(Token = "0x60001DF")]
	private bool TouchScreenKeyboardShouldBeUsed() { }

	[Address(RVA = "0x1CE2F24", Offset = "0x1CE2F24", Length = "0x8")]
	[Token(Token = "0x6000231")]
	private override Transform UnityEngine.UI.ICanvasElement.get_transform() { }

	[Address(RVA = "0x1CDC3D0", Offset = "0x1CDC3D0", Length = "0xF8")]
	[Token(Token = "0x60001E4")]
	private void UpdateCaretFromKeyboard() { }

	[Address(RVA = "0x1CDBE1C", Offset = "0x1CDBE1C", Length = "0x110")]
	[Token(Token = "0x60001D8")]
	private void UpdateCaretMaterial() { }

	[Address(RVA = "0x1CE13DC", Offset = "0x1CE13DC", Length = "0x41C")]
	[Token(Token = "0x6000214")]
	private void UpdateGeometry() { }

	[Address(RVA = "0x1CDC308", Offset = "0x1CDC308", Length = "0xC8")]
	[Token(Token = "0x60001E3")]
	private void UpdateKeyboardCaret() { }

	[Address(RVA = "0x1CDA350", Offset = "0x1CDA350", Length = "0x404")]
	[Token(Token = "0x600020A")]
	protected void UpdateLabel() { }

	[Address(RVA = "0x1CDF1F0", Offset = "0x1CDF1F0", Length = "0x48")]
	[Token(Token = "0x6000203")]
	private void UpdateTouchKeyboardFromEditChanges() { }

	[Address(RVA = "0x1CDD370", Offset = "0x1CDD370", Length = "0x700")]
	[Token(Token = "0x600021A")]
	protected char Validate(string text, int pos, char ch) { }

}

