namespace UnityEngine.UIElements;

[Token(Token = "0x2000067")]
internal class ReusableCollectionItem
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40001E8")]
	private VisualElement <bindableElement>k__BackingField; //Field offset: 0x10
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40001E9")]
	private ValueAnimation<StyleValues> <animator>k__BackingField; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40001EA")]
	private int <index>k__BackingField; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x40001EB")]
	private int <id>k__BackingField; //Field offset: 0x24
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40001EC")]
	private bool <isDragGhost>k__BackingField; //Field offset: 0x28
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x40001ED")]
	private Action<ReusableCollectionItem> onGeometryChanged; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x40001EE")]
	protected EventCallback<GeometryChangedEvent> m_GeometryChangedEventCallback; //Field offset: 0x38
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x40001EF")]
	private Action<ReusableCollectionItem> onDestroy; //Field offset: 0x40

	[Token(Token = "0x1400000D")]
	internal event Action<ReusableCollectionItem> onDestroy
	{
		[Address(RVA = "0x1B471F4", Offset = "0x1B471F4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600039A")]
		internal add { } //Length: 176
		[Address(RVA = "0x1B472A4", Offset = "0x1B472A4", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x600039B")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x1400000C")]
	public event Action<ReusableCollectionItem> onGeometryChanged
	{
		[Address(RVA = "0x1B47094", Offset = "0x1B47094", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000398")]
		 add { } //Length: 176
		[Address(RVA = "0x1B47144", Offset = "0x1B47144", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000399")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000078")]
	public ValueAnimation<StyleValues> animator
	{
		[Address(RVA = "0x1B47054", Offset = "0x1B47054", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000390")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4705C", Offset = "0x1B4705C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000391")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000077")]
	public VisualElement bindableElement
	{
		[Address(RVA = "0x1B47044", Offset = "0x1B47044", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600038E")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4704C", Offset = "0x1B4704C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600038F")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700007A")]
	public int id
	{
		[Address(RVA = "0x1B47074", Offset = "0x1B47074", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000394")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4707C", Offset = "0x1B4707C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000395")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000079")]
	public int index
	{
		[Address(RVA = "0x1B47064", Offset = "0x1B47064", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000392")]
		 get { } //Length: 8
		[Address(RVA = "0x1B4706C", Offset = "0x1B4706C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000393")]
		 set { } //Length: 8
	}

	[Token(Token = "0x1700007B")]
	internal bool isDragGhost
	{
		[Address(RVA = "0x1B47084", Offset = "0x1B47084", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000396")]
		internal get { } //Length: 8
		[Address(RVA = "0x1B4708C", Offset = "0x1B4708C", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000397")]
		private set { } //Length: 8
	}

	[Token(Token = "0x17000076")]
	public override VisualElement rootElement
	{
		[Address(RVA = "0x1B4703C", Offset = "0x1B4703C", Length = "0x8")]
		[Token(Token = "0x600038D")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1B47354", Offset = "0x1B47354", Length = "0x78")]
	[Token(Token = "0x600039C")]
	public ReusableCollectionItem() { }

	[Address(RVA = "0x1B471F4", Offset = "0x1B471F4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600039A")]
	internal void add_onDestroy(Action<ReusableCollectionItem> value) { }

	[Address(RVA = "0x1B47094", Offset = "0x1B47094", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000398")]
	public void add_onGeometryChanged(Action<ReusableCollectionItem> value) { }

	[Address(RVA = "0x1B4759C", Offset = "0x1B4759C", Length = "0x20")]
	[Token(Token = "0x60003A0")]
	public override void DestroyElement() { }

	[Address(RVA = "0x1B47490", Offset = "0x1B47490", Length = "0x10C")]
	[Token(Token = "0x600039F")]
	public override void DetachElement() { }

	[Address(RVA = "0x1B47054", Offset = "0x1B47054", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000390")]
	public ValueAnimation<StyleValues> get_animator() { }

	[Address(RVA = "0x1B47044", Offset = "0x1B47044", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600038E")]
	public VisualElement get_bindableElement() { }

	[Address(RVA = "0x1B47074", Offset = "0x1B47074", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000394")]
	public int get_id() { }

	[Address(RVA = "0x1B47064", Offset = "0x1B47064", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000392")]
	public int get_index() { }

	[Address(RVA = "0x1B47084", Offset = "0x1B47084", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000396")]
	internal bool get_isDragGhost() { }

	[Address(RVA = "0x1B4703C", Offset = "0x1B4703C", Length = "0x8")]
	[Token(Token = "0x600038D")]
	public override VisualElement get_rootElement() { }

	[Address(RVA = "0x1B473CC", Offset = "0x1B473CC", Length = "0x8")]
	[Token(Token = "0x600039D")]
	public override void Init(VisualElement item) { }

	[Address(RVA = "0x1B47890", Offset = "0x1B47890", Length = "0x70")]
	[Token(Token = "0x60003A3")]
	protected override void OnGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1B473D4", Offset = "0x1B473D4", Length = "0xBC")]
	[Token(Token = "0x600039E")]
	public override void PreAttachElement() { }

	[Address(RVA = "0x1B472A4", Offset = "0x1B472A4", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x600039B")]
	internal void remove_onDestroy(Action<ReusableCollectionItem> value) { }

	[Address(RVA = "0x1B47144", Offset = "0x1B47144", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000399")]
	public void remove_onGeometryChanged(Action<ReusableCollectionItem> value) { }

	[Address(RVA = "0x1B4705C", Offset = "0x1B4705C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000391")]
	public void set_animator(ValueAnimation<StyleValues> value) { }

	[Address(RVA = "0x1B4704C", Offset = "0x1B4704C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600038F")]
	protected void set_bindableElement(VisualElement value) { }

	[Address(RVA = "0x1B4707C", Offset = "0x1B4707C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000395")]
	public void set_id(int value) { }

	[Address(RVA = "0x1B4706C", Offset = "0x1B4706C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000393")]
	public void set_index(int value) { }

	[Address(RVA = "0x1B4708C", Offset = "0x1B4708C", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000397")]
	private void set_isDragGhost(bool value) { }

	[Address(RVA = "0x1B476DC", Offset = "0x1B476DC", Length = "0x1B4")]
	[Token(Token = "0x60003A2")]
	public override void SetDragGhost(bool dragGhost) { }

	[Address(RVA = "0x1B475BC", Offset = "0x1B475BC", Length = "0x120")]
	[Token(Token = "0x60003A1")]
	public override void SetSelected(bool selected) { }

}

