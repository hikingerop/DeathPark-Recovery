namespace UnityEngine.UIElements;

[Token(Token = "0x200010A")]
internal class ColumnLayout
{
	[CompilerGenerated]
	[Token(Token = "0x200010B")]
	private sealed class <>c__DisplayClass54_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400054A")]
		public float totalColumnWidth; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400054B")]
		public ColumnLayout <>4__this; //Field offset: 0x18

		[Address(RVA = "0x1C451AC", Offset = "0x1C451AC", Length = "0x8")]
		[Token(Token = "0x6000870")]
		public <>c__DisplayClass54_0() { }

		[Address(RVA = "0x1C464DC", Offset = "0x1C464DC", Length = "0x34")]
		[Token(Token = "0x6000871")]
		internal void <RecomputeToMaxWidthProportionally>b__1(Column c) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x200010C")]
	private sealed class <>c__DisplayClass55_0
	{
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400054C")]
		public float totalColumnsWidth; //Field offset: 0x10
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400054D")]
		public ColumnLayout <>4__this; //Field offset: 0x18

		[Address(RVA = "0x1C452D4", Offset = "0x1C452D4", Length = "0x8")]
		[Token(Token = "0x6000872")]
		public <>c__DisplayClass55_0() { }

		[Address(RVA = "0x1C46510", Offset = "0x1C46510", Length = "0x34")]
		[Token(Token = "0x6000873")]
		internal void <RecomputeToMinWidthProportionally>b__1(Column c) { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000534")]
	private List<Column> m_StretchableColumns; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000535")]
	private List<Column> m_FixedColumns; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000536")]
	private List<Column> m_RelativeWidthColumns; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000537")]
	private List<Column> m_MixedWidthColumns; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000538")]
	private Columns m_Columns; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000539")]
	private float m_ColumnsWidth; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400053A")]
	private bool m_ColumnsWidthDirty; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400053B")]
	private float m_MaxColumnsWidth; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400053C")]
	private float m_MinColumnsWidth; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400053D")]
	private bool m_IsDirty; //Field offset: 0x48
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400053E")]
	private float m_PreviousWidth; //Field offset: 0x4C
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x400053F")]
	private float m_LayoutWidth; //Field offset: 0x50
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x4000540")]
	private bool m_DragResizeInPreviewMode; //Field offset: 0x54
	[FieldOffset(Offset = "0x55")]
	[Token(Token = "0x4000541")]
	private bool m_DragResizing; //Field offset: 0x55
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x4000542")]
	private float m_DragStartPos; //Field offset: 0x58
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000543")]
	private float m_DragLastPos; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000544")]
	private float m_DragInitialColumnWidth; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000545")]
	private List<Column> m_DragStretchableColumns; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000546")]
	private List<Column> m_DragRelativeColumns; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000547")]
	private List<Column> m_DragFixedColumns; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000548")]
	private Dictionary<Column, Single> m_PreviewDesiredWidths; //Field offset: 0x80
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000549")]
	private Action layoutRequested; //Field offset: 0x88

	[Token(Token = "0x14000017")]
	public event Action layoutRequested
	{
		[Address(RVA = "0x1C41E38", Offset = "0x1C41E38", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600084C")]
		 add { } //Length: 156
		[Address(RVA = "0x1C41ED4", Offset = "0x1C41ED4", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600084D")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x17000167")]
	public Columns columns
	{
		[Address(RVA = "0x1C41A60", Offset = "0x1C41A60", Length = "0x8")]
		[Token(Token = "0x6000845")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000168")]
	public float columnsWidth
	{
		[Address(RVA = "0x1C41A68", Offset = "0x1C41A68", Length = "0x2FC")]
		[Token(Token = "0x6000846")]
		 get { } //Length: 764
	}

	[Token(Token = "0x1700016D")]
	public bool hasRelativeWidthColumns
	{
		[Address(RVA = "0x1C41DCC", Offset = "0x1C41DCC", Length = "0x6C")]
		[Token(Token = "0x600084B")]
		 get { } //Length: 108
	}

	[Token(Token = "0x1700016C")]
	public bool hasStretchableColumns
	{
		[Address(RVA = "0x1C41D7C", Offset = "0x1C41D7C", Length = "0x50")]
		[Token(Token = "0x600084A")]
		 get { } //Length: 80
	}

	[Token(Token = "0x17000169")]
	public float layoutWidth
	{
		[Address(RVA = "0x1C41D64", Offset = "0x1C41D64", Length = "0x8")]
		[Token(Token = "0x6000847")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700016B")]
	public float maxColumnsWidth
	{
		[Address(RVA = "0x1C41D74", Offset = "0x1C41D74", Length = "0x8")]
		[Token(Token = "0x6000849")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700016A")]
	public float minColumnsWidth
	{
		[Address(RVA = "0x1C41D6C", Offset = "0x1C41D6C", Length = "0x8")]
		[Token(Token = "0x6000848")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C41F70", Offset = "0x1C41F70", Length = "0x280")]
	[Token(Token = "0x600084E")]
	public ColumnLayout(Columns columns) { }

	[Address(RVA = "0x1C4633C", Offset = "0x1C4633C", Length = "0x68")]
	[CompilerGenerated]
	[Token(Token = "0x600086C")]
	private int <DoLayout>b__50_0(Column c1, Column c2) { }

	[Address(RVA = "0x1C463A4", Offset = "0x1C463A4", Length = "0x68")]
	[CompilerGenerated]
	[Token(Token = "0x600086D")]
	private int <DoLayout>b__50_1(Column c1, Column c2) { }

	[Address(RVA = "0x1C4640C", Offset = "0x1C4640C", Length = "0x68")]
	[CompilerGenerated]
	[Token(Token = "0x600086E")]
	private int <RecomputeToMaxWidthProportionally>b__54_0(Column c1, Column c2) { }

	[Address(RVA = "0x1C46474", Offset = "0x1C46474", Length = "0x68")]
	[CompilerGenerated]
	[Token(Token = "0x600086F")]
	private int <RecomputeToMinWidthProportionally>b__55_0(Column c1, Column c2) { }

	[Address(RVA = "0x1C41E38", Offset = "0x1C41E38", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600084C")]
	public void add_layoutRequested(Action value) { }

	[Address(RVA = "0x1C45788", Offset = "0x1C45788", Length = "0x380")]
	[Token(Token = "0x6000864")]
	internal void BeginDragResize(Column column, float pos, bool previewMode) { }

	[Address(RVA = "0x1C4266C", Offset = "0x1C4266C", Length = "0x14C")]
	[Token(Token = "0x600086B")]
	private void ClearCache() { }

	[Address(RVA = "0x1C4262C", Offset = "0x1C4262C", Length = "0x40")]
	[Token(Token = "0x600084F")]
	public void Dirty() { }

	[Address(RVA = "0x1C44658", Offset = "0x1C44658", Length = "0x150")]
	[Token(Token = "0x600085B")]
	private void DistributeExcess(List<Column> stretchableColumns, List<Column> fixedColumns, List<Column> relativeWidthColumns, ref float delta, bool resizeToFit, bool dragResize) { }

	[Address(RVA = "0x1C444DC", Offset = "0x1C444DC", Length = "0x17C")]
	[Token(Token = "0x600085A")]
	private void DistributeOverflow(List<Column> stretchableColumns, List<Column> fixedColumns, List<Column> relativeWidthColumns, ref float delta, bool resizeToFit, bool dragResize) { }

	[Address(RVA = "0x1C431E4", Offset = "0x1C431E4", Length = "0xEA8")]
	[Token(Token = "0x6000858")]
	public void DoLayout(float width) { }

	[Address(RVA = "0x1C45C04", Offset = "0x1C45C04", Length = "0x27C")]
	[Token(Token = "0x6000867")]
	public void DragResize(Column column, float pos) { }

	[Address(RVA = "0x1C45E80", Offset = "0x1C45E80", Length = "0x4BC")]
	[Token(Token = "0x6000868")]
	internal void EndDragResize(Column column, bool cancelled) { }

	[Address(RVA = "0x1C41A60", Offset = "0x1C41A60", Length = "0x8")]
	[Token(Token = "0x6000845")]
	public Columns get_columns() { }

	[Address(RVA = "0x1C41A68", Offset = "0x1C41A68", Length = "0x2FC")]
	[Token(Token = "0x6000846")]
	public float get_columnsWidth() { }

	[Address(RVA = "0x1C41DCC", Offset = "0x1C41DCC", Length = "0x6C")]
	[Token(Token = "0x600084B")]
	public bool get_hasRelativeWidthColumns() { }

	[Address(RVA = "0x1C41D7C", Offset = "0x1C41D7C", Length = "0x50")]
	[Token(Token = "0x600084A")]
	public bool get_hasStretchableColumns() { }

	[Address(RVA = "0x1C41D64", Offset = "0x1C41D64", Length = "0x8")]
	[Token(Token = "0x6000847")]
	public float get_layoutWidth() { }

	[Address(RVA = "0x1C41D74", Offset = "0x1C41D74", Length = "0x8")]
	[Token(Token = "0x6000849")]
	public float get_maxColumnsWidth() { }

	[Address(RVA = "0x1C41D6C", Offset = "0x1C41D6C", Length = "0x8")]
	[Token(Token = "0x6000848")]
	public float get_minColumnsWidth() { }

	[Address(RVA = "0x1C45B08", Offset = "0x1C45B08", Length = "0xFC")]
	[Token(Token = "0x6000865")]
	public float GetDesiredPosition(Column column) { }

	[Address(RVA = "0x1C44430", Offset = "0x1C44430", Length = "0xAC")]
	[Token(Token = "0x6000866")]
	public float GetDesiredWidth(Column c) { }

	[Address(RVA = "0x1C431D4", Offset = "0x1C431D4", Length = "0x10")]
	[Token(Token = "0x6000857")]
	private static bool IsClamped(float value, float min, float max) { }

	[Address(RVA = "0x1C429E0", Offset = "0x1C429E0", Length = "0x310")]
	[Token(Token = "0x6000855")]
	private void MakeRoomForColumn(Column column) { }

	[Address(RVA = "0x1C42298", Offset = "0x1C42298", Length = "0xE4")]
	[Token(Token = "0x6000850")]
	private void OnColumnAdded(Column column, int index) { }

	[Address(RVA = "0x1C428B8", Offset = "0x1C428B8", Length = "0x128")]
	[Token(Token = "0x6000854")]
	private void OnColumnChanged(Column column, ColumnDataType type) { }

	[Address(RVA = "0x1C427B8", Offset = "0x1C427B8", Length = "0xE4")]
	[Token(Token = "0x6000851")]
	private void OnColumnRemoved(Column column) { }

	[Address(RVA = "0x1C4289C", Offset = "0x1C4289C", Length = "0x4")]
	[Token(Token = "0x6000852")]
	private void OnColumnReordered(Column column, int from, int to) { }

	[Address(RVA = "0x1C431C8", Offset = "0x1C431C8", Length = "0xC")]
	[Token(Token = "0x6000856")]
	private void OnColumnResized(Column column) { }

	[Address(RVA = "0x1C447A8", Offset = "0x1C447A8", Length = "0x12C")]
	[Token(Token = "0x600085E")]
	private float RecomputeToDesiredWidth(List<Column> columns, float distributedDelta, bool setDesiredWidthOnly, bool distributeOverflow) { }

	[Address(RVA = "0x1C452DC", Offset = "0x1C452DC", Length = "0x1B4")]
	[Token(Token = "0x600085F")]
	private float RecomputeToDesiredWidth(Column column, float distributedDelta, bool setDesiredWidthOnly, bool distributeOverflow) { }

	[Address(RVA = "0x1C45020", Offset = "0x1C45020", Length = "0x18C")]
	[Token(Token = "0x6000861")]
	private float RecomputeToMaxWidth(List<Column> columns, float distributedDelta, bool setDesiredWidthOnly = false) { }

	[Address(RVA = "0x1C44D54", Offset = "0x1C44D54", Length = "0x2CC")]
	[Token(Token = "0x600085C")]
	private float RecomputeToMaxWidthProportionally(List<Column> columns, float distributedDelta, bool setDesiredWidthOnly = false) { }

	[Address(RVA = "0x1C44BBC", Offset = "0x1C44BBC", Length = "0x198")]
	[Token(Token = "0x6000860")]
	private float RecomputeToMinWidth(List<Column> columns, float distributedDelta, bool setDesiredWidthOnly = false) { }

	[Address(RVA = "0x1C448D4", Offset = "0x1C448D4", Length = "0x2E8")]
	[Token(Token = "0x600085D")]
	private float RecomputeToMinWidthProportionally(List<Column> columns, float distributedDelta, bool setDesiredWidthOnly = false) { }

	[Address(RVA = "0x1C41ED4", Offset = "0x1C41ED4", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600084D")]
	public void remove_layoutRequested(Action value) { }

	[Address(RVA = "0x1C428A0", Offset = "0x1C428A0", Length = "0x18")]
	[Token(Token = "0x6000853")]
	private bool RequiresLayoutUpdate(ColumnDataType type) { }

	[Address(RVA = "0x1C451B4", Offset = "0x1C451B4", Length = "0x120")]
	[Token(Token = "0x6000863")]
	private void ResizeColumn(Column column, float width, bool setDesiredWidthOnly = false) { }

	[Address(RVA = "0x1C45490", Offset = "0x1C45490", Length = "0x2F8")]
	[Token(Token = "0x6000862")]
	public void ResizeToFit(float width) { }

	[Address(RVA = "0x1C430E0", Offset = "0x1C430E0", Length = "0xE8")]
	[Token(Token = "0x6000859")]
	public void StretchResizeColumns(List<Column> stretchableColumns, List<Column> fixedColumns, List<Column> relativeWidthColumns, ref float delta, bool resizeToFit, bool dragResize) { }

	[Address(RVA = "0x1C42CF0", Offset = "0x1C42CF0", Length = "0x3F0")]
	[Token(Token = "0x6000869")]
	private void UpdateCache() { }

	[Address(RVA = "0x1C4408C", Offset = "0x1C4408C", Length = "0x304")]
	[Token(Token = "0x600086A")]
	private void UpdateMinAndMaxColumnsWidth() { }

}

