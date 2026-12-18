namespace UnityEngine.UIElements;

[Token(Token = "0x200029F")]
internal class UIRAtlasAllocator : IDisposable
{
	[Token(Token = "0x20002A2")]
	private class AreaNode
	{
		[CompilerGenerated]
		[Token(Token = "0x20002A3")]
		private sealed class <>c
		{
			[Token(Token = "0x4000A94")]
			public static readonly <>c <>9; //Field offset: 0x0

			[Address(RVA = "0x1CC1A58", Offset = "0x1CC1A58", Length = "0x5C")]
			[Token(Token = "0x600126A")]
			private static <>c() { }

			[Address(RVA = "0x1CC1AB4", Offset = "0x1CC1AB4", Length = "0x8")]
			[Token(Token = "0x600126B")]
			public <>c() { }

			[Address(RVA = "0x1CC1ABC", Offset = "0x1CC1ABC", Length = "0x54")]
			[Token(Token = "0x600126C")]
			internal AreaNode <.cctor>b__9_0() { }

		}

		[Token(Token = "0x4000A90")]
		private static ObjectPool<AreaNode> s_Pool; //Field offset: 0x0
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A91")]
		public RectInt rect; //Field offset: 0x10
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A92")]
		public AreaNode previous; //Field offset: 0x20
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000A93")]
		public AreaNode next; //Field offset: 0x28

		[Address(RVA = "0x1CC1948", Offset = "0x1CC1948", Length = "0x110")]
		[Token(Token = "0x6001269")]
		private static AreaNode() { }

		[Address(RVA = "0x1CC1940", Offset = "0x1CC1940", Length = "0x8")]
		[Token(Token = "0x6001268")]
		public AreaNode() { }

		[Address(RVA = "0x1CC0E70", Offset = "0x1CC0E70", Length = "0xA0")]
		[Token(Token = "0x6001264")]
		public static AreaNode Acquire(RectInt rect) { }

		[Address(RVA = "0x1CC1618", Offset = "0x1CC1618", Length = "0xAC")]
		[Token(Token = "0x6001267")]
		public void AddAfter(AreaNode previous) { }

		[Address(RVA = "0x1CC0AD4", Offset = "0x1CC0AD4", Length = "0x80")]
		[Token(Token = "0x6001265")]
		public void Release() { }

		[Address(RVA = "0x1CC15FC", Offset = "0x1CC15FC", Length = "0x1C")]
		[Token(Token = "0x6001266")]
		public void RemoveFromChain() { }

	}

	[Token(Token = "0x20002A0")]
	private class Row
	{
		[CompilerGenerated]
		[Token(Token = "0x20002A1")]
		private sealed class <>c
		{
			[Token(Token = "0x4000A8F")]
			public static readonly <>c <>9; //Field offset: 0x0

			[Address(RVA = "0x1CC1888", Offset = "0x1CC1888", Length = "0x5C")]
			[Token(Token = "0x6001261")]
			private static <>c() { }

			[Address(RVA = "0x1CC18E4", Offset = "0x1CC18E4", Length = "0x8")]
			[Token(Token = "0x6001262")]
			public <>c() { }

			[Address(RVA = "0x1CC18EC", Offset = "0x1CC18EC", Length = "0x54")]
			[Token(Token = "0x6001263")]
			internal Row <.cctor>b__21_0() { }

		}

		[Token(Token = "0x4000A89")]
		private static ObjectPool<Row> s_Pool; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000A8A")]
		private int <offsetX>k__BackingField; //Field offset: 0x10
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000A8B")]
		private int <offsetY>k__BackingField; //Field offset: 0x14
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000A8C")]
		private int <width>k__BackingField; //Field offset: 0x18
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000A8D")]
		private int <height>k__BackingField; //Field offset: 0x1C
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000A8E")]
		public int Cursor; //Field offset: 0x20

		[Token(Token = "0x17000383")]
		private int height
		{
			[Address(RVA = "0x1CC1768", Offset = "0x1CC1768", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600125C")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000380")]
		public private int offsetX
		{
			[Address(RVA = "0x1CC1738", Offset = "0x1CC1738", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001256")]
			 get { } //Length: 8
			[Address(RVA = "0x1CC1740", Offset = "0x1CC1740", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001257")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000381")]
		public private int offsetY
		{
			[Address(RVA = "0x1CC1748", Offset = "0x1CC1748", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001258")]
			 get { } //Length: 8
			[Address(RVA = "0x1CC1750", Offset = "0x1CC1750", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6001259")]
			private set { } //Length: 8
		}

		[Token(Token = "0x17000382")]
		public private int width
		{
			[Address(RVA = "0x1CC1758", Offset = "0x1CC1758", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600125A")]
			 get { } //Length: 8
			[Address(RVA = "0x1CC1760", Offset = "0x1CC1760", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x600125B")]
			private set { } //Length: 8
		}

		[Address(RVA = "0x1CC1778", Offset = "0x1CC1778", Length = "0x110")]
		[Token(Token = "0x6001260")]
		private static Row() { }

		[Address(RVA = "0x1CC1770", Offset = "0x1CC1770", Length = "0x8")]
		[Token(Token = "0x600125F")]
		public Row() { }

		[Address(RVA = "0x1CC1548", Offset = "0x1CC1548", Length = "0xB4")]
		[Token(Token = "0x600125D")]
		public static Row Acquire(int offsetX, int offsetY, int width, int height) { }

		[Address(RVA = "0x1CC1738", Offset = "0x1CC1738", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001256")]
		public int get_offsetX() { }

		[Address(RVA = "0x1CC1748", Offset = "0x1CC1748", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001258")]
		public int get_offsetY() { }

		[Address(RVA = "0x1CC1758", Offset = "0x1CC1758", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600125A")]
		public int get_width() { }

		[Address(RVA = "0x1CC0A44", Offset = "0x1CC0A44", Length = "0x90")]
		[Token(Token = "0x600125E")]
		public void Release() { }

		[Address(RVA = "0x1CC1768", Offset = "0x1CC1768", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600125C")]
		private void set_height(int value) { }

		[Address(RVA = "0x1CC1740", Offset = "0x1CC1740", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001257")]
		private void set_offsetX(int value) { }

		[Address(RVA = "0x1CC1750", Offset = "0x1CC1750", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001259")]
		private void set_offsetY(int value) { }

		[Address(RVA = "0x1CC1760", Offset = "0x1CC1760", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600125B")]
		private void set_width(int value) { }

	}

	[Token(Token = "0x4000A87")]
	private static ProfilerMarker s_MarkerTryAllocate; //Field offset: 0x0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000A7C")]
	private readonly int <maxAtlasSize>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x14")]
	[Token(Token = "0x4000A7D")]
	private readonly int <maxImageWidth>k__BackingField; //Field offset: 0x14
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000A7E")]
	private readonly int <maxImageHeight>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x1C")]
	[Token(Token = "0x4000A7F")]
	private int <virtualWidth>k__BackingField; //Field offset: 0x1C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000A80")]
	private int <virtualHeight>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000A81")]
	private int <physicalWidth>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000A82")]
	private int <physicalHeight>k__BackingField; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000A83")]
	private AreaNode m_FirstUnpartitionedArea; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000A84")]
	private Row[] m_OpenRows; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000A85")]
	private int m_1SidePadding; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x4000A86")]
	private int m_2SidePadding; //Field offset: 0x44
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x4000A88")]
	private bool <disposed>k__BackingField; //Field offset: 0x48

	[Token(Token = "0x1700037F")]
	protected private bool disposed
	{
		[Address(RVA = "0x1CC0938", Offset = "0x1CC0938", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600124C")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC0940", Offset = "0x1CC0940", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600124D")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000378")]
	public int maxAtlasSize
	{
		[Address(RVA = "0x1CC08E0", Offset = "0x1CC08E0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001241")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700037A")]
	public int maxImageHeight
	{
		[Address(RVA = "0x1CC08F0", Offset = "0x1CC08F0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001243")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000379")]
	public int maxImageWidth
	{
		[Address(RVA = "0x1CC08E8", Offset = "0x1CC08E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001242")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700037E")]
	public private int physicalHeight
	{
		[Address(RVA = "0x1CC0928", Offset = "0x1CC0928", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600124A")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC0930", Offset = "0x1CC0930", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600124B")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700037D")]
	public private int physicalWidth
	{
		[Address(RVA = "0x1CC0918", Offset = "0x1CC0918", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001248")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC0920", Offset = "0x1CC0920", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001249")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700037C")]
	public private int virtualHeight
	{
		[Address(RVA = "0x1CC0908", Offset = "0x1CC0908", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001246")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC0910", Offset = "0x1CC0910", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001247")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700037B")]
	public private int virtualWidth
	{
		[Address(RVA = "0x1CC08F8", Offset = "0x1CC08F8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001244")]
		 get { } //Length: 8
		[Address(RVA = "0x1CC0900", Offset = "0x1CC0900", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6001245")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1CC16C4", Offset = "0x1CC16C4", Length = "0x74")]
	[Token(Token = "0x6001255")]
	private static UIRAtlasAllocator() { }

	[Address(RVA = "0x1CC0C94", Offset = "0x1CC0C94", Length = "0x1DC")]
	[Token(Token = "0x6001251")]
	public UIRAtlasAllocator(int initialAtlasSize, int maxAtlasSize, int sidePadding = 1) { }

	[Address(RVA = "0x1CC0F10", Offset = "0x1CC0F10", Length = "0xF0")]
	[Token(Token = "0x6001254")]
	private void BuildAreas() { }

	[Address(RVA = "0x1CC09B4", Offset = "0x1CC09B4", Length = "0x90")]
	[Token(Token = "0x600124F")]
	protected override void Dispose(bool disposing) { }

	[Address(RVA = "0x1CC0948", Offset = "0x1CC0948", Length = "0x6C")]
	[Token(Token = "0x600124E")]
	public override void Dispose() { }

	[Address(RVA = "0x1CC0938", Offset = "0x1CC0938", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600124C")]
	protected bool get_disposed() { }

	[Address(RVA = "0x1CC08E0", Offset = "0x1CC08E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001241")]
	public int get_maxAtlasSize() { }

	[Address(RVA = "0x1CC08F0", Offset = "0x1CC08F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001243")]
	public int get_maxImageHeight() { }

	[Address(RVA = "0x1CC08E8", Offset = "0x1CC08E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001242")]
	public int get_maxImageWidth() { }

	[Address(RVA = "0x1CC0928", Offset = "0x1CC0928", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600124A")]
	public int get_physicalHeight() { }

	[Address(RVA = "0x1CC0918", Offset = "0x1CC0918", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001248")]
	public int get_physicalWidth() { }

	[Address(RVA = "0x1CC0908", Offset = "0x1CC0908", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001246")]
	public int get_virtualHeight() { }

	[Address(RVA = "0x1CC08F8", Offset = "0x1CC08F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001244")]
	public int get_virtualWidth() { }

	[Address(RVA = "0x1CC0B54", Offset = "0x1CC0B54", Length = "0x140")]
	[Token(Token = "0x6001250")]
	private static int GetLog2OfNextPower(int n) { }

	[Address(RVA = "0x1CC0940", Offset = "0x1CC0940", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600124D")]
	private void set_disposed(bool value) { }

	[Address(RVA = "0x1CC0930", Offset = "0x1CC0930", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600124B")]
	private void set_physicalHeight(int value) { }

	[Address(RVA = "0x1CC0920", Offset = "0x1CC0920", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001249")]
	private void set_physicalWidth(int value) { }

	[Address(RVA = "0x1CC0910", Offset = "0x1CC0910", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001247")]
	private void set_virtualHeight(int value) { }

	[Address(RVA = "0x1CC0900", Offset = "0x1CC0900", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6001245")]
	private void set_virtualWidth(int value) { }

	[Address(RVA = "0x1CC1000", Offset = "0x1CC1000", Length = "0x3BC")]
	[Token(Token = "0x6001252")]
	public bool TryAllocate(int width, int height, out RectInt location) { }

	[Address(RVA = "0x1CC13BC", Offset = "0x1CC13BC", Length = "0x18C")]
	[Token(Token = "0x6001253")]
	private bool TryPartitionArea(AreaNode areaNode, int rowIndex, int rowHeight, int minWidth) { }

}

