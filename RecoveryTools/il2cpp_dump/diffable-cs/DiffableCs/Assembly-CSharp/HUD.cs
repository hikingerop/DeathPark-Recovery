//Type is in global namespace

[Token(Token = "0x200016A")]
public class HUD : MonoBehaviour
{
	[CompilerGenerated]
	[Token(Token = "0x200016B")]
	private sealed class <>c
	{
		[Token(Token = "0x4000607")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000608")]
		public static Func<InventoryCell, Boolean> <>9__40_0; //Field offset: 0x8
		[Token(Token = "0x4000609")]
		public static Func<ItemDragAndDropHandler, String> <>9__40_1; //Field offset: 0x10
		[Token(Token = "0x400060A")]
		public static Func<ItemData, Boolean> <>9__51_0; //Field offset: 0x18
		[Token(Token = "0x400060B")]
		public static Func<ItemData, Boolean> <>9__55_1; //Field offset: 0x20

		[Address(RVA = "0xE4E034", Offset = "0xE4E034", Length = "0x5C")]
		[Token(Token = "0x60006F3")]
		private static <>c() { }

		[Address(RVA = "0xE4E090", Offset = "0xE4E090", Length = "0x8")]
		[Token(Token = "0x60006F4")]
		public <>c() { }

		[Address(RVA = "0xE4E120", Offset = "0xE4E120", Length = "0x54")]
		[Token(Token = "0x60006F8")]
		internal bool <OnAfterTakeItem>b__55_1(ItemData x) { }

		[Address(RVA = "0xE4E0CC", Offset = "0xE4E0CC", Length = "0x54")]
		[Token(Token = "0x60006F7")]
		internal bool <ShowHiddenItem>b__51_0(ItemData x) { }

		[Address(RVA = "0xE4E098", Offset = "0xE4E098", Length = "0x1C")]
		[Token(Token = "0x60006F5")]
		internal bool <UpdateInventory>b__40_0(InventoryCell x) { }

		[Address(RVA = "0xE4E0B4", Offset = "0xE4E0B4", Length = "0x18")]
		[Token(Token = "0x60006F6")]
		internal string <UpdateInventory>b__40_1(ItemDragAndDropHandler x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200016C")]
	private sealed class <>c__DisplayClass55_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400060C")]
		public string secondItemName; //Field offset: 0x10

		[Address(RVA = "0xE4D74C", Offset = "0xE4D74C", Length = "0x8")]
		[Token(Token = "0x60006F9")]
		public <>c__DisplayClass55_0() { }

		[Address(RVA = "0xE4E174", Offset = "0xE4E174", Length = "0x20")]
		[Token(Token = "0x60006FA")]
		internal bool <OnAfterTakeItem>b__0(InventoryCell x) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200016D")]
	private sealed class <MovePanel>d__37 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400060D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400060E")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400060F")]
		public HUD <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000610")]
		private float <elapsed>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000611")]
		private float <duration>5__3; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000612")]
		private RectTransform <inventoryRect>5__4; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000613")]
		private RectTransform <eventMessageRect>5__5; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000614")]
		private Vector2 <startInventory>5__6; //Field offset: 0x40
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x4000615")]
		private Vector2 <endInventory>5__7; //Field offset: 0x48
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x4000616")]
		private Vector2 <startEventMessage>5__8; //Field offset: 0x50
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x4000617")]
		private Vector2 <endEventMessage>5__9; //Field offset: 0x58

		[Token(Token = "0x1700012C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4E598", Offset = "0xE4E598", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x60006FE")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700012D")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE4E5D8", Offset = "0xE4E5D8", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000700")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE4B570", Offset = "0xE4B570", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x60006FB")]
		public <MovePanel>d__37(int <>1__state) { }

		[Address(RVA = "0xE4E198", Offset = "0xE4E198", Length = "0x400")]
		[Token(Token = "0x60006FD")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4E598", Offset = "0xE4E598", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x60006FE")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE4E5D8", Offset = "0xE4E5D8", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000700")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE4E5A0", Offset = "0xE4E5A0", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x60006FF")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE4E194", Offset = "0xE4E194", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x60006FC")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200016E")]
	private sealed class <ShowGhostAdsAfterText>d__45 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000618")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000619")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400061A")]
		public HUD <>4__this; //Field offset: 0x20

		[Token(Token = "0x1700012E")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4E78C", Offset = "0xE4E78C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000704")]
			private get { } //Length: 8
		}

		[Token(Token = "0x1700012F")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE4E7CC", Offset = "0xE4E7CC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000706")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE4CEC0", Offset = "0xE4CEC0", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000701")]
		public <ShowGhostAdsAfterText>d__45(int <>1__state) { }

		[Address(RVA = "0xE4E5E4", Offset = "0xE4E5E4", Length = "0x1A8")]
		[Token(Token = "0x6000703")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4E78C", Offset = "0xE4E78C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000704")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE4E7CC", Offset = "0xE4E7CC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000706")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE4E794", Offset = "0xE4E794", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000705")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE4E5E0", Offset = "0xE4E5E0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000702")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200016F")]
	private sealed class <ShowGoldPanel>d__53 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400061B")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400061C")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400061D")]
		public HUD <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400061E")]
		public int coins; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400061F")]
		private Image <goldImage>5__2; //Field offset: 0x30
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000620")]
		private Text <goldCount>5__3; //Field offset: 0x38
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000621")]
		private float <speed>5__4; //Field offset: 0x40
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000622")]
		private float <counter>5__5; //Field offset: 0x44

		[Token(Token = "0x17000130")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4ECE4", Offset = "0xE4ECE4", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600070A")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000131")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE4ED24", Offset = "0xE4ED24", Length = "0x58")]
			[DebuggerHidden]
			[Token(Token = "0x600070C")]
			private get { } //Length: 88
		}

		[Address(RVA = "0xE4D3E8", Offset = "0xE4D3E8", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000707")]
		public <ShowGoldPanel>d__53(int <>1__state) { }

		[Address(RVA = "0xE4E7D8", Offset = "0xE4E7D8", Length = "0x50C")]
		[Token(Token = "0x6000709")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4ECE4", Offset = "0xE4ECE4", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600070A")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE4ED24", Offset = "0xE4ED24", Length = "0x58")]
		[DebuggerHidden]
		[Token(Token = "0x600070C")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE4ECEC", Offset = "0xE4ECEC", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600070B")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE4E7D4", Offset = "0xE4E7D4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000708")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000170")]
	private sealed class <ShowHiddenItem>d__51 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000623")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000624")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000625")]
		public HUD <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000626")]
		public HiddenObject item; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000627")]
		private Text <eventText>5__2; //Field offset: 0x30

		[Token(Token = "0x17000132")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4F4FC", Offset = "0xE4F4FC", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000710")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000133")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE4F53C", Offset = "0xE4F53C", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000712")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE4ED7C", Offset = "0xE4ED7C", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x600070D")]
		public <ShowHiddenItem>d__51(int <>1__state) { }

		[Address(RVA = "0xE4EDA8", Offset = "0xE4EDA8", Length = "0x6A8")]
		[Token(Token = "0x600070F")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4F4FC", Offset = "0xE4F4FC", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000710")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE4F53C", Offset = "0xE4F53C", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000712")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE4F504", Offset = "0xE4F504", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000711")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE4EDA4", Offset = "0xE4EDA4", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600070E")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000171")]
	private sealed class <ShowItem>d__49 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000628")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000629")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400062A")]
		public HUD <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400062B")]
		public InventoryCell item; //Field offset: 0x28
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400062C")]
		private Text <eventText>5__2; //Field offset: 0x30

		[Token(Token = "0x17000134")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4FA40", Offset = "0xE4FA40", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000716")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000135")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE4FA80", Offset = "0xE4FA80", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x6000718")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE4F544", Offset = "0xE4F544", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000713")]
		public <ShowItem>d__49(int <>1__state) { }

		[Address(RVA = "0xE4F570", Offset = "0xE4F570", Length = "0x4D0")]
		[Token(Token = "0x6000715")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4FA40", Offset = "0xE4FA40", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000716")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE4FA80", Offset = "0xE4FA80", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x6000718")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE4FA48", Offset = "0xE4FA48", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x6000717")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE4F56C", Offset = "0xE4F56C", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x6000714")]
		private override void System.IDisposable.Dispose() { }

	}

	[CompilerGenerated]
	[Token(Token = "0x2000172")]
	private sealed class <StartIceEffect>d__57 : IEnumerator<Object>, IEnumerator, IDisposable
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400062D")]
		private int <>1__state; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400062E")]
		private object <>2__current; //Field offset: 0x18
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400062F")]
		public HUD <>4__this; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000630")]
		private float <step>5__2; //Field offset: 0x28
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x4000631")]
		private float <time>5__3; //Field offset: 0x2C
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x4000632")]
		private float <cutoff>5__4; //Field offset: 0x30
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000633")]
		private float <curCutoff>5__5; //Field offset: 0x34

		[Token(Token = "0x17000136")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.Current
		{
			[Address(RVA = "0xE4FE18", Offset = "0xE4FE18", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600071C")]
			private get { } //Length: 8
		}

		[Token(Token = "0x17000137")]
		private override object System.Collections.IEnumerator.Current
		{
			[Address(RVA = "0xE4FE58", Offset = "0xE4FE58", Length = "0x8")]
			[DebuggerHidden]
			[Token(Token = "0x600071E")]
			private get { } //Length: 8
		}

		[Address(RVA = "0xE4FA88", Offset = "0xE4FA88", Length = "0x28")]
		[DebuggerHidden]
		[Token(Token = "0x6000719")]
		public <StartIceEffect>d__57(int <>1__state) { }

		[Address(RVA = "0xE4FAB4", Offset = "0xE4FAB4", Length = "0x264")]
		[Token(Token = "0x600071B")]
		private override bool MoveNext() { }

		[Address(RVA = "0xE4FE18", Offset = "0xE4FE18", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600071C")]
		private override object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

		[Address(RVA = "0xE4FE58", Offset = "0xE4FE58", Length = "0x8")]
		[DebuggerHidden]
		[Token(Token = "0x600071E")]
		private override object System.Collections.IEnumerator.get_Current() { }

		[Address(RVA = "0xE4FE20", Offset = "0xE4FE20", Length = "0x38")]
		[DebuggerHidden]
		[Token(Token = "0x600071D")]
		private override void System.Collections.IEnumerator.Reset() { }

		[Address(RVA = "0xE4FAB0", Offset = "0xE4FAB0", Length = "0x4")]
		[DebuggerHidden]
		[Token(Token = "0x600071A")]
		private override void System.IDisposable.Dispose() { }

	}

	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005E6")]
	private readonly int _slotsCount; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005E7")]
	private InventoryButton _inventoryButton; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40005E8")]
	private Button _topArrow; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40005E9")]
	private Button _leftArrow; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40005EA")]
	private Button _rightArrow; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40005EB")]
	private Canvas _hudCanvas; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40005EC")]
	private GameObject _blood; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40005ED")]
	private GameObject _ice; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40005EE")]
	private Material _iceMaterial; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40005EF")]
	private int _startItemIndex; //Field offset: 0x68
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x40005F0")]
	private bool _isVisiblePanel; //Field offset: 0x6C
	[FieldOffset(Offset = "0x6D")]
	[Token(Token = "0x40005F1")]
	private bool _isQuitting; //Field offset: 0x6D
	[FieldOffset(Offset = "0x6E")]
	[Token(Token = "0x40005F2")]
	private bool _isFreezing; //Field offset: 0x6E
	[FieldOffset(Offset = "0x6F")]
	[Token(Token = "0x40005F3")]
	private bool _panelIsMoving; //Field offset: 0x6F
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40005F4")]
	private bool _resumeAfterItem; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40005F5")]
	private Coroutine _showGold; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40005F6")]
	public Transform inventory; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40005F7")]
	public Transform mobileControl; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40005F8")]
	public Canvas buttonsCanvas; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40005F9")]
	public Transform eventMessage; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x40005FA")]
	public GameObject itemView; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x40005FB")]
	public Image itemImage; //Field offset: 0xA8
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x40005FC")]
	public Text itemMessage; //Field offset: 0xB0
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x40005FD")]
	public Button itemResumeButton; //Field offset: 0xB8
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x40005FE")]
	public PerkPanel perkPanel; //Field offset: 0xC0
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x40005FF")]
	public GameObject centerPoint; //Field offset: 0xC8
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000600")]
	public GameObject aim; //Field offset: 0xD0
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000601")]
	public Image takePoint; //Field offset: 0xD8
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000602")]
	public GameObject hintTraining; //Field offset: 0xE0
	[FieldOffset(Offset = "0xE8")]
	[Token(Token = "0x4000603")]
	public GameObject goldPanel; //Field offset: 0xE8
	[FieldOffset(Offset = "0xF0")]
	[Token(Token = "0x4000604")]
	public GameObject coinPanel; //Field offset: 0xF0
	[FieldOffset(Offset = "0xF8")]
	[Token(Token = "0x4000605")]
	public GameObject ghostAds; //Field offset: 0xF8
	[FieldOffset(Offset = "0x100")]
	[Token(Token = "0x4000606")]
	public float deathTime; //Field offset: 0x100

	[Address(RVA = "0xE4DFF4", Offset = "0xE4DFF4", Length = "0x18")]
	[Token(Token = "0x60006F1")]
	public HUD() { }

	[Address(RVA = "0xE4E00C", Offset = "0xE4E00C", Length = "0x28")]
	[CompilerGenerated]
	[Token(Token = "0x60006F2")]
	private bool <ShowGhostAdsAfterText>b__45_0() { }

	[Address(RVA = "0xE4B3D8", Offset = "0xE4B3D8", Length = "0x108")]
	[Token(Token = "0x60006D2")]
	private void InventoryItemAdded(object sender, InventoryEventArgs e) { }

	[Address(RVA = "0xE4B4E0", Offset = "0xE4B4E0", Length = "0x4")]
	[Token(Token = "0x60006D3")]
	private void InventoryItemRemoved(object sender, InventoryEventArgs e) { }

	[Address(RVA = "0xE4B598", Offset = "0xE4B598", Length = "0xAC")]
	[Token(Token = "0x60006D6")]
	private void LeftArrowOnClick() { }

	[Address(RVA = "0xE4B510", Offset = "0xE4B510", Length = "0x60")]
	[IteratorStateMachine(typeof(<MovePanel>d__37))]
	[Token(Token = "0x60006D5")]
	private IEnumerator MovePanel() { }

	[Address(RVA = "0xE4D41C", Offset = "0xE4D41C", Length = "0x330")]
	[Token(Token = "0x60006E7")]
	private void OnAfterTakeItem(InventoryCell item) { }

	[Address(RVA = "0xE4B6F0", Offset = "0xE4B6F0", Length = "0xC")]
	[Token(Token = "0x60006D9")]
	private void OnApplicationQuit() { }

	[Address(RVA = "0xE4C28C", Offset = "0xE4C28C", Length = "0xBB4")]
	[Token(Token = "0x60006DB")]
	private void OnDisable() { }

	[Address(RVA = "0xE4B6FC", Offset = "0xE4B6FC", Length = "0xB90")]
	[Token(Token = "0x60006DA")]
	private void OnEnable() { }

	[Address(RVA = "0xE4D9AC", Offset = "0xE4D9AC", Length = "0x124")]
	[Token(Token = "0x60006EB")]
	private void OnExtraLife() { }

	[Address(RVA = "0xE4D754", Offset = "0xE4D754", Length = "0x70")]
	[Token(Token = "0x60006E8")]
	private void OnFreezing(bool isFreezing) { }

	[Address(RVA = "0xE4DAD0", Offset = "0xE4DAD0", Length = "0x80")]
	[Token(Token = "0x60006EC")]
	private void OnPlayerDies() { }

	[Address(RVA = "0xE4D410", Offset = "0xE4D410", Length = "0xC")]
	[Token(Token = "0x60006E6")]
	private void OnResumeClick() { }

	[Address(RVA = "0xE4DB6C", Offset = "0xE4DB6C", Length = "0x18")]
	[Token(Token = "0x60006EE")]
	private void OnShowPerks() { }

	[Address(RVA = "0xE4D264", Offset = "0xE4D264", Length = "0x114")]
	[Token(Token = "0x60006E4")]
	private void OnTakeGold(int coins) { }

	[Address(RVA = "0xE4D1D0", Offset = "0xE4D1D0", Length = "0x20")]
	[Token(Token = "0x60006E2")]
	private void OnTakeHiddenItem(HiddenObject item) { }

	[Address(RVA = "0xE4D094", Offset = "0xE4D094", Length = "0x20")]
	[Token(Token = "0x60006DF")]
	private void OnTakeItem(InventoryCell item) { }

	[Address(RVA = "0xE4D82C", Offset = "0xE4D82C", Length = "0x180")]
	[Token(Token = "0x60006EA")]
	private void OnTentAttack() { }

	[Address(RVA = "0xE4DB50", Offset = "0xE4DB50", Length = "0x1C")]
	[Token(Token = "0x60006ED")]
	private void OnVictory(FinalType final) { }

	[Address(RVA = "0xE4DF6C", Offset = "0xE4DF6C", Length = "0x88")]
	[Token(Token = "0x60006F0")]
	private void OnVisibleAttackButton(bool isVisible) { }

	[Address(RVA = "0xE4D128", Offset = "0xE4D128", Length = "0xA8")]
	[Token(Token = "0x60006E0")]
	private void OnVisibleCircle(bool isVisible) { }

	[Address(RVA = "0xE4DB84", Offset = "0xE4DB84", Length = "0x3E8")]
	[Token(Token = "0x60006EF")]
	private void OnVisibleHintTraining(bool isVisible) { }

	[Address(RVA = "0xE4CEE8", Offset = "0xE4CEE8", Length = "0x1AC")]
	[Token(Token = "0x60006DE")]
	private void OnVisibleHUD(bool isVisible) { }

	[Address(RVA = "0xE4B644", Offset = "0xE4B644", Length = "0xAC")]
	[Token(Token = "0x60006D7")]
	private void RightArrowOnClick() { }

	[Address(RVA = "0xE4CE40", Offset = "0xE4CE40", Length = "0x20")]
	[Token(Token = "0x60006DC")]
	private void ShowGhostAds() { }

	[Address(RVA = "0xE4CE60", Offset = "0xE4CE60", Length = "0x60")]
	[IteratorStateMachine(typeof(<ShowGhostAdsAfterText>d__45))]
	[Token(Token = "0x60006DD")]
	private IEnumerator ShowGhostAdsAfterText() { }

	[Address(RVA = "0xE4D378", Offset = "0xE4D378", Length = "0x70")]
	[IteratorStateMachine(typeof(<ShowGoldPanel>d__53))]
	[Token(Token = "0x60006E5")]
	private IEnumerator ShowGoldPanel(int coins) { }

	[Address(RVA = "0xE4D1F0", Offset = "0xE4D1F0", Length = "0x74")]
	[IteratorStateMachine(typeof(<ShowHiddenItem>d__51))]
	[Token(Token = "0x60006E3")]
	private IEnumerator ShowHiddenItem(HiddenObject item) { }

	[Address(RVA = "0xE4D0B4", Offset = "0xE4D0B4", Length = "0x74")]
	[IteratorStateMachine(typeof(<ShowItem>d__49))]
	[Token(Token = "0x60006E1")]
	private IEnumerator ShowItem(InventoryCell item) { }

	[Address(RVA = "0xE4AB4C", Offset = "0xE4AB4C", Length = "0x4C0")]
	[Token(Token = "0x60006D1")]
	private void Start() { }

	[Address(RVA = "0xE4D7C4", Offset = "0xE4D7C4", Length = "0x68")]
	[IteratorStateMachine(typeof(<StartIceEffect>d__57))]
	[Token(Token = "0x60006E9")]
	private IEnumerator StartIceEffect() { }

	[Address(RVA = "0xE4B4E4", Offset = "0xE4B4E4", Length = "0x2C")]
	[Token(Token = "0x60006D4")]
	private void TopArrowOnSwipe() { }

	[Address(RVA = "0xE4B00C", Offset = "0xE4B00C", Length = "0x3CC")]
	[Token(Token = "0x60006D8")]
	private void UpdateInventory() { }

}

