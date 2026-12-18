namespace UnityEngine.UI;

[AddComponentMenu("UI/Legacy/Dropdown", 102)]
[RequireComponent(typeof(RectTransform))]
[Token(Token = "0x2000015")]
public class Dropdown : Selectable, IPointerClickHandler, IEventSystemHandler, ISubmitHandler, ICancelHandler
{
	[CompilerGenerated]
	[Token(Token = "0x200001A")]
	private sealed class <>c__DisplayClass63_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005A")]
		public DropdownItem item; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005B")]
		public Dropdown <>4__this; //Field offset: 0x18

		[Address(RVA = "0x1B145D8", Offset = "0x1B145D8", Length = "0x8")]
		[Token(Token = "0x60000BB")]
		public <>c__DisplayClass63_0() { }

		[Address(RVA = "0x1B15590", Offset = "0x1B15590", Length = "0x24")]
		[Token(Token = "0x60000BC")]
		internal void <Show>b__0(bool x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200001B")]
	private sealed class <DelayedDestroyDropdownList>d__75 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400005C")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400005D")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400005E")]
		public float delay; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400005F")]
		public Dropdown <>4__this; //Field offset: 0x28

		[Token(Token = "0x17000026")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0x1B15664", Offset = "0x1B15664", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000C0")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000027")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0x1B156A4", Offset = "0x1B156A4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60000C2")]
			private get { } //Length: 8
		}

		[Address(RVA = "0x1B15204", Offset = "0x1B15204", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60000BD")]
		public <DelayedDestroyDropdownList>d__75(int <>1__state) { }

		[Address(RVA = "0x1B155B8", Offset = "0x1B155B8", Length = "0xAC")]
		[Token(Token = "0x60000BF")]
		private override bool MoveNext() { }

		[Address(RVA = "0x1B15664", Offset = "0x1B15664", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000C0")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0x1B156A4", Offset = "0x1B156A4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60000C2")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0x1B1566C", Offset = "0x1B1566C", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60000C1")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0x1B155B4", Offset = "0x1B155B4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60000BE")]
		private override void System.IDisposable.Dispose() { }

	}

	[Token(Token = "0x2000019")]
	internal class DropdownEvent : UnityEvent<Int32>
	{

		[Address(RVA = "0x1B12ABC", Offset = "0x1B12ABC", Length = "0x48")]
		[Token(Token = "0x60000BA")]
		public DropdownEvent() { }

	}

	[Token(Token = "0x2000016")]
	private class DropdownItem : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, ICancelHandler
	{
		[FieldOffset(Offset = "0x20")]
		[SerializeField]
		[Token(Token = "0x4000053")]
		private Text m_Text; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[SerializeField]
		[Token(Token = "0x4000054")]
		private Image m_Image; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[SerializeField]
		[Token(Token = "0x4000055")]
		private RectTransform m_RectTransform; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[SerializeField]
		[Token(Token = "0x4000056")]
		private Toggle m_Toggle; //Field offset: 0x38

		[Token(Token = "0x17000020")]
		public Image image
		{
			[Address(RVA = "0x1B153E0", Offset = "0x1B153E0", Length = "0x8")]
			[Token(Token = "0x60000A6")]
			 get { } //Length: 8
			[Address(RVA = "0x1B153E8", Offset = "0x1B153E8", Length = "0x8")]
			[Token(Token = "0x60000A7")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000021")]
		public RectTransform rectTransform
		{
			[Address(RVA = "0x1B153F0", Offset = "0x1B153F0", Length = "0x8")]
			[Token(Token = "0x60000A8")]
			 get { } //Length: 8
			[Address(RVA = "0x1B153F8", Offset = "0x1B153F8", Length = "0x8")]
			[Token(Token = "0x60000A9")]
			 set { } //Length: 8
		}

		[Token(Token = "0x1700001F")]
		public Text text
		{
			[Address(RVA = "0x1B153D0", Offset = "0x1B153D0", Length = "0x8")]
			[Token(Token = "0x60000A4")]
			 get { } //Length: 8
			[Address(RVA = "0x1B153D8", Offset = "0x1B153D8", Length = "0x8")]
			[Token(Token = "0x60000A5")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000022")]
		public Toggle toggle
		{
			[Address(RVA = "0x1B15400", Offset = "0x1B15400", Length = "0x8")]
			[Token(Token = "0x60000AA")]
			 get { } //Length: 8
			[Address(RVA = "0x1B15408", Offset = "0x1B15408", Length = "0x8")]
			[Token(Token = "0x60000AB")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1B1552C", Offset = "0x1B1552C", Length = "0x8")]
		[Token(Token = "0x60000AE")]
		public DropdownItem() { }

		[Address(RVA = "0x1B153E0", Offset = "0x1B153E0", Length = "0x8")]
		[Token(Token = "0x60000A6")]
		public Image get_image() { }

		[Address(RVA = "0x1B153F0", Offset = "0x1B153F0", Length = "0x8")]
		[Token(Token = "0x60000A8")]
		public RectTransform get_rectTransform() { }

		[Address(RVA = "0x1B153D0", Offset = "0x1B153D0", Length = "0x8")]
		[Token(Token = "0x60000A4")]
		public Text get_text() { }

		[Address(RVA = "0x1B15400", Offset = "0x1B15400", Length = "0x8")]
		[Token(Token = "0x60000AA")]
		public Toggle get_toggle() { }

		[Address(RVA = "0x1B1548C", Offset = "0x1B1548C", Length = "0xA0")]
		[Token(Token = "0x60000AD")]
		public override void OnCancel(BaseEventData eventData) { }

		[Address(RVA = "0x1B15410", Offset = "0x1B15410", Length = "0x7C")]
		[Token(Token = "0x60000AC")]
		public override void OnPointerEnter(PointerEventData eventData) { }

		[Address(RVA = "0x1B153E8", Offset = "0x1B153E8", Length = "0x8")]
		[Token(Token = "0x60000A7")]
		public void set_image(Image value) { }

		[Address(RVA = "0x1B153F8", Offset = "0x1B153F8", Length = "0x8")]
		[Token(Token = "0x60000A9")]
		public void set_rectTransform(RectTransform value) { }

		[Address(RVA = "0x1B153D8", Offset = "0x1B153D8", Length = "0x8")]
		[Token(Token = "0x60000A5")]
		public void set_text(Text value) { }

		[Address(RVA = "0x1B15408", Offset = "0x1B15408", Length = "0x8")]
		[Token(Token = "0x60000AB")]
		public void set_toggle(Toggle value) { }

	}

	[Token(Token = "0x2000017")]
	internal class OptionData
	{
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x4000057")]
		private string m_Text; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[SerializeField]
		[Token(Token = "0x4000058")]
		private Sprite m_Image; //Field offset: 0x18

		[Token(Token = "0x17000024")]
		public Sprite image
		{
			[Address(RVA = "0x1B15544", Offset = "0x1B15544", Length = "0x8")]
			[Token(Token = "0x60000B1")]
			 get { } //Length: 8
			[Address(RVA = "0x1B1554C", Offset = "0x1B1554C", Length = "0x8")]
			[Token(Token = "0x60000B2")]
			 set { } //Length: 8
		}

		[Token(Token = "0x17000023")]
		public string text
		{
			[Address(RVA = "0x1B15534", Offset = "0x1B15534", Length = "0x8")]
			[Token(Token = "0x60000AF")]
			 get { } //Length: 8
			[Address(RVA = "0x1B1553C", Offset = "0x1B1553C", Length = "0x8")]
			[Token(Token = "0x60000B0")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1B11AD4", Offset = "0x1B11AD4", Length = "0x8")]
		[Token(Token = "0x60000B3")]
		public OptionData() { }

		[Address(RVA = "0x1B13060", Offset = "0x1B13060", Length = "0x28")]
		[Token(Token = "0x60000B4")]
		public OptionData(string text) { }

		[Address(RVA = "0x1B1319C", Offset = "0x1B1319C", Length = "0x28")]
		[Token(Token = "0x60000B5")]
		public OptionData(Sprite image) { }

		[Address(RVA = "0x1B15554", Offset = "0x1B15554", Length = "0x2C")]
		[Token(Token = "0x60000B6")]
		public OptionData(string text, Sprite image) { }

		[Address(RVA = "0x1B15544", Offset = "0x1B15544", Length = "0x8")]
		[Token(Token = "0x60000B1")]
		public Sprite get_image() { }

		[Address(RVA = "0x1B15534", Offset = "0x1B15534", Length = "0x8")]
		[Token(Token = "0x60000AF")]
		public string get_text() { }

		[Address(RVA = "0x1B1554C", Offset = "0x1B1554C", Length = "0x8")]
		[Token(Token = "0x60000B2")]
		public void set_image(Sprite value) { }

		[Address(RVA = "0x1B1553C", Offset = "0x1B1553C", Length = "0x8")]
		[Token(Token = "0x60000B0")]
		public void set_text(string value) { }

	}

	[Token(Token = "0x2000018")]
	internal class OptionDataList
	{
		[FieldOffset(Offset = "0x10")]
		[SerializeField]
		[Token(Token = "0x4000059")]
		private List<OptionData> m_Options; //Field offset: 0x10

		[Token(Token = "0x17000025")]
		public List<OptionData> options
		{
			[Address(RVA = "0x1B15580", Offset = "0x1B15580", Length = "0x8")]
			[Token(Token = "0x60000B7")]
			 get { } //Length: 8
			[Address(RVA = "0x1B15588", Offset = "0x1B15588", Length = "0x8")]
			[Token(Token = "0x60000B8")]
			 set { } //Length: 8
		}

		[Address(RVA = "0x1B12A3C", Offset = "0x1B12A3C", Length = "0x80")]
		[Token(Token = "0x60000B9")]
		public OptionDataList() { }

		[Address(RVA = "0x1B15580", Offset = "0x1B15580", Length = "0x8")]
		[Token(Token = "0x60000B7")]
		public List<OptionData> get_options() { }

		[Address(RVA = "0x1B15588", Offset = "0x1B15588", Length = "0x8")]
		[Token(Token = "0x60000B8")]
		public void set_options(List<OptionData> value) { }

	}

	[Token(Token = "0x4000051")]
	private const int kHighSortingLayer = 30000; //Field offset: 0x0
	[Token(Token = "0x4000052")]
	private static OptionData s_NoOptionData; //Field offset: 0x0
	[FieldOffset(Offset = "0x100")]
	[SerializeField]
	[Token(Token = "0x4000043")]
	private RectTransform m_Template; //Field offset: 0x100
	[FieldOffset(Offset = "0x108")]
	[SerializeField]
	[Token(Token = "0x4000044")]
	private Text m_CaptionText; //Field offset: 0x108
	[FieldOffset(Offset = "0x110")]
	[SerializeField]
	[Token(Token = "0x4000045")]
	private Image m_CaptionImage; //Field offset: 0x110
	[FieldOffset(Offset = "0x118")]
	[SerializeField]
	[Space]
	[Token(Token = "0x4000046")]
	private Text m_ItemText; //Field offset: 0x118
	[FieldOffset(Offset = "0x120")]
	[SerializeField]
	[Token(Token = "0x4000047")]
	private Image m_ItemImage; //Field offset: 0x120
	[FieldOffset(Offset = "0x128")]
	[SerializeField]
	[Space]
	[Token(Token = "0x4000048")]
	private int m_Value; //Field offset: 0x128
	[FieldOffset(Offset = "0x130")]
	[SerializeField]
	[Space]
	[Token(Token = "0x4000049")]
	private OptionDataList m_Options; //Field offset: 0x130
	[FieldOffset(Offset = "0x138")]
	[SerializeField]
	[Space]
	[Token(Token = "0x400004A")]
	private DropdownEvent m_OnValueChanged; //Field offset: 0x138
	[FieldOffset(Offset = "0x140")]
	[SerializeField]
	[Token(Token = "0x400004B")]
	private float m_AlphaFadeSpeed; //Field offset: 0x140
	[FieldOffset(Offset = "0x148")]
	[Token(Token = "0x400004C")]
	private GameObject m_Dropdown; //Field offset: 0x148
	[FieldOffset(Offset = "0x150")]
	[Token(Token = "0x400004D")]
	private GameObject m_Blocker; //Field offset: 0x150
	[FieldOffset(Offset = "0x158")]
	[Token(Token = "0x400004E")]
	private List<DropdownItem> m_Items; //Field offset: 0x158
	[FieldOffset(Offset = "0x160")]
	[Token(Token = "0x400004F")]
	private TweenRunner<FloatTween> m_AlphaTweenRunner; //Field offset: 0x160
	[FieldOffset(Offset = "0x168")]
	[Token(Token = "0x4000050")]
	private bool validTemplate; //Field offset: 0x168

	[Token(Token = "0x1700001D")]
	public float alphaFadeSpeed
	{
		[Address(RVA = "0x1B127D8", Offset = "0x1B127D8", Length = "0x8")]
		[Token(Token = "0x6000080")]
		 get { } //Length: 8
		[Address(RVA = "0x1B127E0", Offset = "0x1B127E0", Length = "0x8")]
		[Token(Token = "0x6000081")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000018")]
	public Image captionImage
	{
		[Address(RVA = "0x1B12788", Offset = "0x1B12788", Length = "0x8")]
		[Token(Token = "0x6000076")]
		 get { } //Length: 8
		[Address(RVA = "0x1B12790", Offset = "0x1B12790", Length = "0x8")]
		[Token(Token = "0x6000077")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000017")]
	public Text captionText
	{
		[Address(RVA = "0x1B12780", Offset = "0x1B12780", Length = "0x8")]
		[Token(Token = "0x6000074")]
		 get { } //Length: 8
		[Address(RVA = "0x1B11AAC", Offset = "0x1B11AAC", Length = "0x8")]
		[Token(Token = "0x6000075")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001A")]
	public Image itemImage
	{
		[Address(RVA = "0x1B127A0", Offset = "0x1B127A0", Length = "0x8")]
		[Token(Token = "0x600007A")]
		 get { } //Length: 8
		[Address(RVA = "0x1B127A8", Offset = "0x1B127A8", Length = "0x8")]
		[Token(Token = "0x600007B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000019")]
	public Text itemText
	{
		[Address(RVA = "0x1B12798", Offset = "0x1B12798", Length = "0x8")]
		[Token(Token = "0x6000078")]
		 get { } //Length: 8
		[Address(RVA = "0x1B11AB4", Offset = "0x1B11AB4", Length = "0x8")]
		[Token(Token = "0x6000079")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001C")]
	public DropdownEvent onValueChanged
	{
		[Address(RVA = "0x1B127C8", Offset = "0x1B127C8", Length = "0x8")]
		[Token(Token = "0x600007E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B127D0", Offset = "0x1B127D0", Length = "0x8")]
		[Token(Token = "0x600007F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001B")]
	public List<OptionData> options
	{
		[Address(RVA = "0x1B11ABC", Offset = "0x1B11ABC", Length = "0x18")]
		[Token(Token = "0x600007C")]
		 get { } //Length: 24
		[Address(RVA = "0x1B127B0", Offset = "0x1B127B0", Length = "0x18")]
		[Token(Token = "0x600007D")]
		 set { } //Length: 24
	}

	[Token(Token = "0x17000016")]
	public RectTransform template
	{
		[Address(RVA = "0x1B12778", Offset = "0x1B12778", Length = "0x8")]
		[Token(Token = "0x6000072")]
		 get { } //Length: 8
		[Address(RVA = "0x1B11AA4", Offset = "0x1B11AA4", Length = "0x8")]
		[Token(Token = "0x6000073")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700001E")]
	public int value
	{
		[Address(RVA = "0x1B127E8", Offset = "0x1B127E8", Length = "0x8")]
		[Token(Token = "0x6000082")]
		 get { } //Length: 8
		[Address(RVA = "0x1B127F0", Offset = "0x1B127F0", Length = "0x8")]
		[Token(Token = "0x6000083")]
		 set { } //Length: 8
	}

	[Address(RVA = "0x1B15360", Offset = "0x1B15360", Length = "0x70")]
	[Token(Token = "0x60000A3")]
	private static Dropdown() { }

	[Address(RVA = "0x1B12938", Offset = "0x1B12938", Length = "0x104")]
	[Token(Token = "0x6000086")]
	protected Dropdown() { }

	[Address(RVA = "0x1B145E0", Offset = "0x1B145E0", Length = "0x2A4")]
	[Token(Token = "0x600009B")]
	private DropdownItem AddItem(OptionData data, bool selected, DropdownItem itemTemplate, List<DropdownItem> items) { }

	[Address(RVA = "0x1B13088", Offset = "0x1B13088", Length = "0x114")]
	[Token(Token = "0x600008D")]
	public void AddOptions(List<Sprite> options) { }

	[Address(RVA = "0x1B12F4C", Offset = "0x1B12F4C", Length = "0x114")]
	[Token(Token = "0x600008C")]
	public void AddOptions(List<String> options) { }

	[Address(RVA = "0x1B12EE4", Offset = "0x1B12EE4", Length = "0x68")]
	[Token(Token = "0x600008B")]
	public void AddOptions(List<OptionData> options) { }

	[Address(RVA = "0x1B14884", Offset = "0x1B14884", Length = "0x110")]
	[Token(Token = "0x600009D")]
	private void AlphaFadeList(float duration, float start, float end) { }

	[Address(RVA = "0x1B15058", Offset = "0x1B15058", Length = "0x8C")]
	[Token(Token = "0x600009C")]
	private void AlphaFadeList(float duration, float alpha) { }

	[Address(RVA = "0x1B12B04", Offset = "0x1B12B04", Length = "0xFC")]
	[Token(Token = "0x6000087")]
	protected virtual void Awake() { }

	[Address(RVA = "0x1B131C4", Offset = "0x1B131C4", Length = "0xA8")]
	[Token(Token = "0x600008E")]
	public void ClearOptions() { }

	[Address(RVA = "0x1B14994", Offset = "0x1B14994", Length = "0x538")]
	[Token(Token = "0x6000095")]
	protected override GameObject CreateBlocker(Canvas rootCanvas) { }

	[Address(RVA = "0x1B14F24", Offset = "0x1B14F24", Length = "0x6C")]
	[Token(Token = "0x6000097")]
	protected override GameObject CreateDropdownList(GameObject template) { }

	[Address(RVA = "0x1B14FE8", Offset = "0x1B14FE8", Length = "0x6C")]
	[Token(Token = "0x6000099")]
	protected override DropdownItem CreateItem(DropdownItem itemTemplate) { }

	[Address(RVA = "0x1B15194", Offset = "0x1B15194", Length = "0x70")]
	[IteratorStateMachine(typeof(<DelayedDestroyDropdownList>d__75))]
	[Token(Token = "0x60000A0")]
	private IEnumerator DelayedDestroyDropdownList(float delay) { }

	[Address(RVA = "0x1B14ECC", Offset = "0x1B14ECC", Length = "0x58")]
	[Token(Token = "0x6000096")]
	protected override void DestroyBlocker(GameObject blocker) { }

	[Address(RVA = "0x1B14F90", Offset = "0x1B14F90", Length = "0x58")]
	[Token(Token = "0x6000098")]
	protected override void DestroyDropdownList(GameObject dropdownList) { }

	[Address(RVA = "0x1B15054", Offset = "0x1B15054", Length = "0x4")]
	[Token(Token = "0x600009A")]
	protected override void DestroyItem(DropdownItem item) { }

	[Address(RVA = "0x1B127D8", Offset = "0x1B127D8", Length = "0x8")]
	[Token(Token = "0x6000080")]
	public float get_alphaFadeSpeed() { }

	[Address(RVA = "0x1B12788", Offset = "0x1B12788", Length = "0x8")]
	[Token(Token = "0x6000076")]
	public Image get_captionImage() { }

	[Address(RVA = "0x1B12780", Offset = "0x1B12780", Length = "0x8")]
	[Token(Token = "0x6000074")]
	public Text get_captionText() { }

	[Address(RVA = "0x1B127A0", Offset = "0x1B127A0", Length = "0x8")]
	[Token(Token = "0x600007A")]
	public Image get_itemImage() { }

	[Address(RVA = "0x1B12798", Offset = "0x1B12798", Length = "0x8")]
	[Token(Token = "0x6000078")]
	public Text get_itemText() { }

	[Address(RVA = "0x1B127C8", Offset = "0x1B127C8", Length = "0x8")]
	[Token(Token = "0x600007E")]
	public DropdownEvent get_onValueChanged() { }

	[Address(RVA = "0x1B11ABC", Offset = "0x1B11ABC", Length = "0x18")]
	[Token(Token = "0x600007C")]
	public List<OptionData> get_options() { }

	[Address(RVA = "0x1B12778", Offset = "0x1B12778", Length = "0x8")]
	[Token(Token = "0x6000072")]
	public RectTransform get_template() { }

	[Address(RVA = "0x1B127E8", Offset = "0x1B127E8", Length = "0x8")]
	[Token(Token = "0x6000082")]
	public int get_value() { }

	[Address(RVA = "0xF13160", Offset = "0xF13160", Length = "0xB0")]
	[Token(Token = "0x6000090")]
	private static T GetOrAddComponent(GameObject go) { }

	[Address(RVA = "0x1B144DC", Offset = "0x1B144DC", Length = "0xFC")]
	[Token(Token = "0x600009F")]
	public void Hide() { }

	[Address(RVA = "0x1B12D30", Offset = "0x1B12D30", Length = "0x1B4")]
	[Token(Token = "0x60000A1")]
	private void ImmediateDestroyDropdownList() { }

	[Address(RVA = "0x1B144D8", Offset = "0x1B144D8", Length = "0x4")]
	[Token(Token = "0x6000093")]
	public override void OnCancel(BaseEventData eventData) { }

	[Address(RVA = "0x1B12C9C", Offset = "0x1B12C9C", Length = "0x94")]
	[Token(Token = "0x6000089")]
	protected virtual void OnDisable() { }

	[Address(RVA = "0x1B13918", Offset = "0x1B13918", Length = "0x4")]
	[Token(Token = "0x6000091")]
	public override void OnPointerClick(PointerEventData eventData) { }

	[Address(RVA = "0x1B1522C", Offset = "0x1B1522C", Length = "0x134")]
	[Token(Token = "0x60000A2")]
	private void OnSelectItem(Toggle toggle) { }

	[Address(RVA = "0x1B144D4", Offset = "0x1B144D4", Length = "0x4")]
	[Token(Token = "0x6000092")]
	public override void OnSubmit(BaseEventData eventData) { }

	[Address(RVA = "0x1B11ADC", Offset = "0x1B11ADC", Length = "0x1E0")]
	[Token(Token = "0x600008A")]
	public void RefreshShownValue() { }

	[Address(RVA = "0x1B127F8", Offset = "0x1B127F8", Length = "0x138")]
	[Token(Token = "0x6000085")]
	private void Set(int value, bool sendCallback = true) { }

	[Address(RVA = "0x1B127E0", Offset = "0x1B127E0", Length = "0x8")]
	[Token(Token = "0x6000081")]
	public void set_alphaFadeSpeed(float value) { }

	[Address(RVA = "0x1B12790", Offset = "0x1B12790", Length = "0x8")]
	[Token(Token = "0x6000077")]
	public void set_captionImage(Image value) { }

	[Address(RVA = "0x1B11AAC", Offset = "0x1B11AAC", Length = "0x8")]
	[Token(Token = "0x6000075")]
	public void set_captionText(Text value) { }

	[Address(RVA = "0x1B127A8", Offset = "0x1B127A8", Length = "0x8")]
	[Token(Token = "0x600007B")]
	public void set_itemImage(Image value) { }

	[Address(RVA = "0x1B11AB4", Offset = "0x1B11AB4", Length = "0x8")]
	[Token(Token = "0x6000079")]
	public void set_itemText(Text value) { }

	[Address(RVA = "0x1B127D0", Offset = "0x1B127D0", Length = "0x8")]
	[Token(Token = "0x600007F")]
	public void set_onValueChanged(DropdownEvent value) { }

	[Address(RVA = "0x1B127B0", Offset = "0x1B127B0", Length = "0x18")]
	[Token(Token = "0x600007D")]
	public void set_options(List<OptionData> value) { }

	[Address(RVA = "0x1B11AA4", Offset = "0x1B11AA4", Length = "0x8")]
	[Token(Token = "0x6000073")]
	public void set_template(RectTransform value) { }

	[Address(RVA = "0x1B127F0", Offset = "0x1B127F0", Length = "0x8")]
	[Token(Token = "0x6000083")]
	public void set_value(int value) { }

	[Address(RVA = "0x1B150E4", Offset = "0x1B150E4", Length = "0xB0")]
	[Token(Token = "0x600009E")]
	private void SetAlpha(float alpha) { }

	[Address(RVA = "0x1B1326C", Offset = "0x1B1326C", Length = "0x6AC")]
	[Token(Token = "0x600008F")]
	private void SetupTemplate(Canvas rootCanvas) { }

	[Address(RVA = "0x1B12930", Offset = "0x1B12930", Length = "0x8")]
	[Token(Token = "0x6000084")]
	public void SetValueWithoutNotify(int input) { }

	[Address(RVA = "0x1B1391C", Offset = "0x1B1391C", Length = "0xBB8")]
	[Token(Token = "0x6000094")]
	public void Show() { }

	[Address(RVA = "0x1B12C00", Offset = "0x1B12C00", Length = "0x9C")]
	[Token(Token = "0x6000088")]
	protected virtual void Start() { }

}

