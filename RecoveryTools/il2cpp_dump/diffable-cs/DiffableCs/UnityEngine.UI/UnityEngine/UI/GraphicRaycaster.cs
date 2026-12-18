namespace UnityEngine.UI;

[AddComponentMenu("Event/Graphic Raycaster")]
[RequireComponent(typeof(Canvas))]
[Token(Token = "0x200001F")]
public class GraphicRaycaster : BaseRaycaster
{
	[CompilerGenerated]
	[Token(Token = "0x2000021")]
	private sealed class <>c
	{
		[Token(Token = "0x4000090")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x4000091")]
		public static Comparison<Graphic> <>9__27_0; //Field offset: 0x8

		[Address(RVA = "0x1B1AA40", Offset = "0x1B1AA40", Length = "0x5C")]
		[Token(Token = "0x600012F")]
		private static <>c() { }

		[Address(RVA = "0x1B1AA9C", Offset = "0x1B1AA9C", Length = "0x8")]
		[Token(Token = "0x6000130")]
		public <>c() { }

		[Address(RVA = "0x1B1AAA4", Offset = "0x1B1AAA4", Length = "0x4C")]
		[Token(Token = "0x6000131")]
		internal int <Raycast>b__27_0(Graphic g1, Graphic g2) { }

	}

	[Token(Token = "0x2000020")]
	internal enum BlockingObjects
	{
		None = 0,
		TwoD = 1,
		ThreeD = 2,
		All = 3,
	}

	[Token(Token = "0x4000084")]
	protected const int kNoEventMaskSet = -1; //Field offset: 0x0
	[Token(Token = "0x400008A")]
	private static readonly List<Graphic> s_SortedGraphics; //Field offset: 0x0
	[FieldOffset(Offset = "0x28")]
	[FormerlySerializedAs("ignoreReversedGraphics")]
	[SerializeField]
	[Token(Token = "0x4000085")]
	private bool m_IgnoreReversedGraphics; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[FormerlySerializedAs("blockingObjects")]
	[SerializeField]
	[Token(Token = "0x4000086")]
	private BlockingObjects m_BlockingObjects; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000087")]
	protected LayerMask m_BlockingMask; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000088")]
	private Canvas m_Canvas; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000089")]
	private List<Graphic> m_RaycastResults; //Field offset: 0x40

	[Token(Token = "0x17000047")]
	public LayerMask blockingMask
	{
		[Address(RVA = "0x1B197A0", Offset = "0x1B197A0", Length = "0x8")]
		[Token(Token = "0x6000127")]
		 get { } //Length: 8
		[Address(RVA = "0x1B197A8", Offset = "0x1B197A8", Length = "0x8")]
		[Token(Token = "0x6000128")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000046")]
	public BlockingObjects blockingObjects
	{
		[Address(RVA = "0x1B19790", Offset = "0x1B19790", Length = "0x8")]
		[Token(Token = "0x6000125")]
		 get { } //Length: 8
		[Address(RVA = "0x1B19798", Offset = "0x1B19798", Length = "0x8")]
		[Token(Token = "0x6000126")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000048")]
	private Canvas canvas
	{
		[Address(RVA = "0x1B19688", Offset = "0x1B19688", Length = "0xA4")]
		[Token(Token = "0x600012A")]
		private get { } //Length: 164
	}

	[Token(Token = "0x17000049")]
	public virtual Camera eventCamera
	{
		[Address(RVA = "0x1B1A8EC", Offset = "0x1B1A8EC", Length = "0xC8")]
		[Token(Token = "0x600012C")]
		 get { } //Length: 200
	}

	[Token(Token = "0x17000045")]
	public bool ignoreReversedGraphics
	{
		[Address(RVA = "0x1B19780", Offset = "0x1B19780", Length = "0x8")]
		[Token(Token = "0x6000123")]
		 get { } //Length: 8
		[Address(RVA = "0x1B19788", Offset = "0x1B19788", Length = "0x8")]
		[Token(Token = "0x6000124")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000044")]
	public virtual int renderOrderPriority
	{
		[Address(RVA = "0x1B1972C", Offset = "0x1B1972C", Length = "0x54")]
		[Token(Token = "0x6000122")]
		 get { } //Length: 84
	}

	[Token(Token = "0x17000043")]
	public virtual int sortOrderPriority
	{
		[Address(RVA = "0x1B19640", Offset = "0x1B19640", Length = "0x48")]
		[Token(Token = "0x6000121")]
		 get { } //Length: 72
	}

	[Address(RVA = "0x1B1A9B4", Offset = "0x1B1A9B4", Length = "0x8C")]
	[Token(Token = "0x600012E")]
	private static GraphicRaycaster() { }

	[Address(RVA = "0x1B197B0", Offset = "0x1B197B0", Length = "0x98")]
	[Token(Token = "0x6000129")]
	protected GraphicRaycaster() { }

	[Address(RVA = "0x1B197A0", Offset = "0x1B197A0", Length = "0x8")]
	[Token(Token = "0x6000127")]
	public LayerMask get_blockingMask() { }

	[Address(RVA = "0x1B19790", Offset = "0x1B19790", Length = "0x8")]
	[Token(Token = "0x6000125")]
	public BlockingObjects get_blockingObjects() { }

	[Address(RVA = "0x1B19688", Offset = "0x1B19688", Length = "0xA4")]
	[Token(Token = "0x600012A")]
	private Canvas get_canvas() { }

	[Address(RVA = "0x1B1A8EC", Offset = "0x1B1A8EC", Length = "0xC8")]
	[Token(Token = "0x600012C")]
	public virtual Camera get_eventCamera() { }

	[Address(RVA = "0x1B19780", Offset = "0x1B19780", Length = "0x8")]
	[Token(Token = "0x6000123")]
	public bool get_ignoreReversedGraphics() { }

	[Address(RVA = "0x1B1972C", Offset = "0x1B1972C", Length = "0x54")]
	[Token(Token = "0x6000122")]
	public virtual int get_renderOrderPriority() { }

	[Address(RVA = "0x1B19640", Offset = "0x1B19640", Length = "0x48")]
	[Token(Token = "0x6000121")]
	public virtual int get_sortOrderPriority() { }

	[Address(RVA = "0x1B19848", Offset = "0x1B19848", Length = "0xAD0")]
	[Token(Token = "0x600012B")]
	public virtual void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList) { }

	[Address(RVA = "0x1B1A3D4", Offset = "0x1B1A3D4", Length = "0x518")]
	[Token(Token = "0x600012D")]
	private static void Raycast(Canvas canvas, Camera eventCamera, Vector2 pointerPosition, IList<Graphic> foundGraphics, List<Graphic> results) { }

	[Address(RVA = "0x1B197A8", Offset = "0x1B197A8", Length = "0x8")]
	[Token(Token = "0x6000128")]
	public void set_blockingMask(LayerMask value) { }

	[Address(RVA = "0x1B19798", Offset = "0x1B19798", Length = "0x8")]
	[Token(Token = "0x6000126")]
	public void set_blockingObjects(BlockingObjects value) { }

	[Address(RVA = "0x1B19788", Offset = "0x1B19788", Length = "0x8")]
	[Token(Token = "0x6000124")]
	public void set_ignoreReversedGraphics(bool value) { }

}

