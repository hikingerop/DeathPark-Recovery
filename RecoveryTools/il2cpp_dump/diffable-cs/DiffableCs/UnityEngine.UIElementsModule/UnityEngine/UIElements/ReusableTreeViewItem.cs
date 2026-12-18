namespace UnityEngine.UIElements;

[Token(Token = "0x200006B")]
internal class ReusableTreeViewItem : ReusableCollectionItem
{
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x40001F4")]
	private Toggle m_Toggle; //Field offset: 0x48
	[FieldOffset(Offset = "0x50")]
	[Token(Token = "0x40001F5")]
	private VisualElement m_Container; //Field offset: 0x50
	[FieldOffset(Offset = "0x58")]
	[Token(Token = "0x40001F6")]
	internal VisualElement m_IndentElement; //Field offset: 0x58
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x40001F7")]
	private VisualElement m_BindableContainer; //Field offset: 0x60
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x40001F8")]
	private VisualElement m_Checkmark; //Field offset: 0x68
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x40001F9")]
	private Action<PointerUpEvent> onPointerUp; //Field offset: 0x70
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x40001FA")]
	private Action<ChangeEvent`1<Boolean>> onToggleValueChanged; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x40001FB")]
	internal int m_Depth; //Field offset: 0x80
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x40001FC")]
	private float m_IndentWidth; //Field offset: 0x84
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x40001FD")]
	internal Nullable<Single> customIndentWidth; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x40001FE")]
	private EventCallback<PointerUpEvent> m_PointerUpCallback; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x40001FF")]
	private EventCallback<ChangeEvent`1<Boolean>> m_ToggleValueChangedCallback; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x4000200")]
	private EventCallback<GeometryChangedEvent> m_ToggleGeometryChangedCallback; //Field offset: 0xA0

	[Token(Token = "0x1400000E")]
	public event Action<PointerUpEvent> onPointerUp
	{
		[Address(RVA = "0x1B4191C", Offset = "0x1B4191C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60003B8")]
		 add { } //Length: 176
		[Address(RVA = "0x1B4179C", Offset = "0x1B4179C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60003B9")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x1400000F")]
	public event Action<ChangeEvent`1<Boolean>> onToggleValueChanged
	{
		[Address(RVA = "0x1B419CC", Offset = "0x1B419CC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60003BA")]
		 add { } //Length: 176
		[Address(RVA = "0x1B4184C", Offset = "0x1B4184C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x60003BB")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000080")]
	internal float indentWidth
	{
		[Address(RVA = "0x1B483EC", Offset = "0x1B483EC", Length = "0x114")]
		[Token(Token = "0x60003BC")]
		internal get { } //Length: 276
	}

	[Token(Token = "0x1700007F")]
	public virtual VisualElement rootElement
	{
		[Address(RVA = "0x1B483D4", Offset = "0x1B483D4", Length = "0x18")]
		[Token(Token = "0x60003B7")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x1B482B0", Offset = "0x1B482B0", Length = "0x124")]
	[Token(Token = "0x60003BD")]
	public ReusableTreeViewItem() { }

	[Address(RVA = "0x1B4191C", Offset = "0x1B4191C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60003B8")]
	public void add_onPointerUp(Action<PointerUpEvent> value) { }

	[Address(RVA = "0x1B419CC", Offset = "0x1B419CC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60003BA")]
	public void add_onToggleValueChanged(Action<ChangeEvent`1<Boolean>> value) { }

	[Address(RVA = "0x1B48780", Offset = "0x1B48780", Length = "0x1B4")]
	[Token(Token = "0x60003C1")]
	public virtual void DetachElement() { }

	[Address(RVA = "0x1B483EC", Offset = "0x1B483EC", Length = "0x114")]
	[Token(Token = "0x60003BC")]
	internal float get_indentWidth() { }

	[Address(RVA = "0x1B483D4", Offset = "0x1B483D4", Length = "0x18")]
	[Token(Token = "0x60003B7")]
	public virtual VisualElement get_rootElement() { }

	[Address(RVA = "0x1B41580", Offset = "0x1B41580", Length = "0x14")]
	[Token(Token = "0x60003C2")]
	public void Indent(int depth) { }

	[Address(RVA = "0x1B48500", Offset = "0x1B48500", Length = "0xCC")]
	[Token(Token = "0x60003BE")]
	public virtual void Init(VisualElement item) { }

	[Address(RVA = "0x1B47DE8", Offset = "0x1B47DE8", Length = "0x4C4")]
	[Token(Token = "0x60003BF")]
	protected void InitExpandHierarchy(VisualElement root, VisualElement item) { }

	[Address(RVA = "0x1B48C84", Offset = "0x1B48C84", Length = "0x1C")]
	[Token(Token = "0x60003C7")]
	private void OnPointerUp(PointerUpEvent evt) { }

	[Address(RVA = "0x1B48A6C", Offset = "0x1B48A6C", Length = "0x218")]
	[Token(Token = "0x60003C5")]
	private void OnToggleGeometryChanged(GeometryChangedEvent evt) { }

	[Address(RVA = "0x1B48CA0", Offset = "0x1B48CA0", Length = "0x1C")]
	[Token(Token = "0x60003C8")]
	private void OnToggleValueChanged(ChangeEvent<Boolean> evt) { }

	[Address(RVA = "0x1B485CC", Offset = "0x1B485CC", Length = "0x1B4")]
	[Token(Token = "0x60003C0")]
	public virtual void PreAttachElement() { }

	[Address(RVA = "0x1B4179C", Offset = "0x1B4179C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60003B9")]
	public void remove_onPointerUp(Action<PointerUpEvent> value) { }

	[Address(RVA = "0x1B4184C", Offset = "0x1B4184C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x60003BB")]
	public void remove_onToggleValueChanged(Action<ChangeEvent`1<Boolean>> value) { }

	[Address(RVA = "0x1B415E4", Offset = "0x1B415E4", Length = "0x20")]
	[Token(Token = "0x60003C3")]
	public void SetExpandedWithoutNotify(bool expanded) { }

	[Address(RVA = "0x1B41658", Offset = "0x1B41658", Length = "0x18")]
	[Token(Token = "0x60003C4")]
	public void SetToggleVisibility(bool visible) { }

	[Address(RVA = "0x1B48934", Offset = "0x1B48934", Length = "0x138")]
	[Token(Token = "0x60003C6")]
	private void UpdateIndentLayout() { }

}

