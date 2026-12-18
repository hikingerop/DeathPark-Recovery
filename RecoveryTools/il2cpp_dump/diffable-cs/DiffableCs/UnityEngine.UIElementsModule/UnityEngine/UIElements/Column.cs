namespace UnityEngine.UIElements;

[Token(Token = "0x2000104")]
[UxmlObject]
public class Column : INotifyBindablePropertyChanged
{
	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000106")]
	public class UxmlObjectFactory : UxmlObjectFactory<Column>
	{

		[Address(RVA = "0x1C41A18", Offset = "0x1C41A18", Length = "0x48")]
		[Token(Token = "0x600083D")]
		public UxmlObjectFactory() { }

	}

	[Obsolete("UxmlObjectFactory<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000105")]
	public class UxmlObjectFactory : UxmlObjectFactory<T, UxmlObjectTraits`1<T>>
	{

		[Address(RVA = "0x1082680", Offset = "0x1082680", Length = "0x1C")]
		[Token(Token = "0x600083C")]
		public UxmlObjectFactory`1() { }

	}

	[Obsolete("UxmlObjectTraits<T> is deprecated and will be removed. Use UxmlElementAttribute instead.", False)]
	[Token(Token = "0x2000107")]
	public class UxmlObjectTraits : UxmlObjectTraits<T>
	{
		[CompilerGenerated]
		[Token(Token = "0x2000108")]
		private sealed class <>c__DisplayClass14_0
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000532")]
			public VisualTreeAsset asset; //Field offset: 0x0

			[Address(RVA = "0xF6BF8C", Offset = "0xF6BF8C", Length = "0x8")]
			[Token(Token = "0x6000841")]
			public <>c__DisplayClass14_0() { }

			[Address(RVA = "0xF6BF94", Offset = "0xF6BF94", Length = "0xE4")]
			[Token(Token = "0x6000842")]
			internal VisualElement <Init>b__0() { }

		}

		[CompilerGenerated]
		[Token(Token = "0x2000109")]
		private sealed class <>c__DisplayClass14_1
		{
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x4000533")]
			public VisualTreeAsset asset; //Field offset: 0x0

			[Address(RVA = "0xF6C280", Offset = "0xF6C280", Length = "0x8")]
			[Token(Token = "0x6000843")]
			public <>c__DisplayClass14_1() { }

			[Address(RVA = "0xF6C288", Offset = "0xF6C288", Length = "0xE4")]
			[Token(Token = "0x6000844")]
			internal VisualElement <Init>b__1() { }

		}

		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000525")]
		private UxmlStringAttributeDescription m_Name; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000526")]
		private UxmlStringAttributeDescription m_Text; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000527")]
		private UxmlBoolAttributeDescription m_Visible; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000528")]
		private UxmlStringAttributeDescription m_Width; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000529")]
		private UxmlStringAttributeDescription m_MinWidth; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400052A")]
		private UxmlStringAttributeDescription m_MaxWidth; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400052B")]
		private UxmlBoolAttributeDescription m_Stretch; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400052C")]
		private UxmlBoolAttributeDescription m_Sortable; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400052D")]
		private UxmlBoolAttributeDescription m_Optional; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400052E")]
		private UxmlBoolAttributeDescription m_Resizable; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400052F")]
		private UxmlStringAttributeDescription m_HeaderTemplateId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000530")]
		private UxmlStringAttributeDescription m_CellTemplateId; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000531")]
		private UxmlStringAttributeDescription m_BindingPath; //Field offset: 0x0

		[Address(RVA = "0x10834B4", Offset = "0x10834B4", Length = "0x3C4")]
		[Token(Token = "0x6000840")]
		public UxmlObjectTraits`1() { }

		[Address(RVA = "0x1082E40", Offset = "0x1082E40", Length = "0x674")]
		[Token(Token = "0x600083F")]
		public virtual void Init(ref T obj, IUxmlAttributes bag, CreationContext cc) { }

		[Address(RVA = "0x1082C84", Offset = "0x1082C84", Length = "0x1BC")]
		[Token(Token = "0x600083E")]
		private static Length ParseLength(string str, Length defaultValue) { }

	}

	[Token(Token = "0x40004FC")]
	private static readonly BindingId nameProperty; //Field offset: 0x0
	[Token(Token = "0x40004FD")]
	private static readonly BindingId titleProperty; //Field offset: 0x98
	[Token(Token = "0x40004FE")]
	private static readonly BindingId iconProperty; //Field offset: 0x130
	[Token(Token = "0x40004FF")]
	private static readonly BindingId visibleProperty; //Field offset: 0x1C8
	[Token(Token = "0x4000500")]
	private static readonly BindingId widthProperty; //Field offset: 0x260
	[Token(Token = "0x4000501")]
	private static readonly BindingId minWidthProperty; //Field offset: 0x2F8
	[Token(Token = "0x4000502")]
	private static readonly BindingId maxWidthProperty; //Field offset: 0x390
	[Token(Token = "0x4000503")]
	private static readonly BindingId sortableProperty; //Field offset: 0x428
	[Token(Token = "0x4000504")]
	private static readonly BindingId stretchableProperty; //Field offset: 0x4C0
	[Token(Token = "0x4000505")]
	private static readonly BindingId optionalProperty; //Field offset: 0x558
	[Token(Token = "0x4000506")]
	private static readonly BindingId resizableProperty; //Field offset: 0x5F0
	[Token(Token = "0x4000507")]
	private static readonly BindingId headerTemplateProperty; //Field offset: 0x688
	[Token(Token = "0x4000508")]
	private static readonly BindingId cellTemplateProperty; //Field offset: 0x720
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000509")]
	private string m_Name; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x400050A")]
	private string m_Title; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x400050B")]
	private Background m_Icon; //Field offset: 0x20
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400050C")]
	private bool m_Visible; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400050D")]
	private Length m_Width; //Field offset: 0x44
	[FieldOffset(Offset = "0x4C")]
	[Token(Token = "0x400050E")]
	private Length m_MinWidth; //Field offset: 0x4C
	[FieldOffset(Offset = "0x54")]
	[Token(Token = "0x400050F")]
	private Length m_MaxWidth; //Field offset: 0x54
	[FieldOffset(Offset = "0x5C")]
	[Token(Token = "0x4000510")]
	private float m_DesiredWidth; //Field offset: 0x5C
	[FieldOffset(Offset = "0x60")]
	[Token(Token = "0x4000511")]
	private bool m_Stretchable; //Field offset: 0x60
	[FieldOffset(Offset = "0x61")]
	[Token(Token = "0x4000512")]
	private bool m_Sortable; //Field offset: 0x61
	[FieldOffset(Offset = "0x62")]
	[Token(Token = "0x4000513")]
	private bool m_Optional; //Field offset: 0x62
	[FieldOffset(Offset = "0x63")]
	[Token(Token = "0x4000514")]
	private bool m_Resizable; //Field offset: 0x63
	[FieldOffset(Offset = "0x68")]
	[Token(Token = "0x4000515")]
	private VisualTreeAsset m_HeaderTemplate; //Field offset: 0x68
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x4000516")]
	private VisualTreeAsset m_CellTemplate; //Field offset: 0x70
	[FieldOffset(Offset = "0x78")]
	[Token(Token = "0x4000517")]
	private Func<VisualElement> m_MakeHeader; //Field offset: 0x78
	[FieldOffset(Offset = "0x80")]
	[Token(Token = "0x4000518")]
	private Action<VisualElement> m_BindHeader; //Field offset: 0x80
	[FieldOffset(Offset = "0x88")]
	[Token(Token = "0x4000519")]
	private Action<VisualElement> m_UnbindHeader; //Field offset: 0x88
	[FieldOffset(Offset = "0x90")]
	[Token(Token = "0x400051A")]
	private Action<VisualElement> m_DestroyHeader; //Field offset: 0x90
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400051B")]
	private Func<VisualElement> m_MakeCell; //Field offset: 0x98
	[FieldOffset(Offset = "0xA0")]
	[Token(Token = "0x400051C")]
	private Action<VisualElement, Int32> m_BindCell; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400051D")]
	private Action<VisualElement, Int32> m_UnbindCellItem; //Field offset: 0xA8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB0")]
	[Token(Token = "0x400051E")]
	private EventHandler<BindablePropertyChangedEventArgs> propertyChanged; //Field offset: 0xB0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xB8")]
	[Token(Token = "0x400051F")]
	private Comparison<Int32> <comparison>k__BackingField; //Field offset: 0xB8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC0")]
	[Token(Token = "0x4000520")]
	private string <bindingPath>k__BackingField; //Field offset: 0xC0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xC8")]
	[Token(Token = "0x4000521")]
	private Action<VisualElement> <destroyCell>k__BackingField; //Field offset: 0xC8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xD0")]
	[Token(Token = "0x4000522")]
	private Columns <collection>k__BackingField; //Field offset: 0xD0
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xD8")]
	[Token(Token = "0x4000523")]
	private Action<Column, ColumnDataType> changed; //Field offset: 0xD8
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0xE0")]
	[Token(Token = "0x4000524")]
	private Action<Column> resized; //Field offset: 0xE0

	[Token(Token = "0x14000015")]
	internal event Action<Column, ColumnDataType> changed
	{
		[Address(RVA = "0x1C412EC", Offset = "0x1C412EC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000831")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C4139C", Offset = "0x1C4139C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000832")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x14000014")]
	public override event EventHandler<BindablePropertyChangedEventArgs> propertyChanged
	{
		[Address(RVA = "0x1C4038C", Offset = "0x1C4038C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000802")]
		 add { } //Length: 176
		[Address(RVA = "0x1C4043C", Offset = "0x1C4043C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000803")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x14000016")]
	internal event Action<Column> resized
	{
		[Address(RVA = "0x1C4144C", Offset = "0x1C4144C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000833")]
		internal add { } //Length: 176
		[Address(RVA = "0x1C414FC", Offset = "0x1C414FC", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000834")]
		internal remove { } //Length: 176
	}

	[Token(Token = "0x17000163")]
	public Action<VisualElement, Int32> bindCell
	{
		[Address(RVA = "0x1C412C4", Offset = "0x1C412C4", Length = "0x8")]
		[Token(Token = "0x600082C")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015F")]
	public Action<VisualElement> bindHeader
	{
		[Address(RVA = "0x1C4124C", Offset = "0x1C4124C", Length = "0x8")]
		[Token(Token = "0x6000827")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700015B")]
	public string bindingPath
	{
		[Address(RVA = "0x1C41024", Offset = "0x1C41024", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000820")]
		 set { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x1700015D")]
	public VisualTreeAsset cellTemplate
	{
		[Address(RVA = "0x1C4110C", Offset = "0x1C4110C", Length = "0x8")]
		[Token(Token = "0x6000823")]
		 get { } //Length: 8
		[Address(RVA = "0x1C41114", Offset = "0x1C41114", Length = "0xD8")]
		[Token(Token = "0x6000824")]
		 set { } //Length: 216
	}

	[Token(Token = "0x17000166")]
	public internal Columns collection
	{
		[Address(RVA = "0x1C412DC", Offset = "0x1C412DC", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600082F")]
		 get { } //Length: 8
		[Address(RVA = "0x1C412E4", Offset = "0x1C412E4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000830")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700014E")]
	public Comparison<Int32> comparison
	{
		[Address(RVA = "0x1C407D4", Offset = "0x1C407D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600080A")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000156")]
	internal float desiredWidth
	{
		[Address(RVA = "0x1C40D5C", Offset = "0x1C40D5C", Length = "0x8")]
		[Token(Token = "0x6000816")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C40BBC", Offset = "0x1C40BBC", Length = "0x30")]
		[Token(Token = "0x6000817")]
		internal set { } //Length: 48
	}

	[Token(Token = "0x17000165")]
	public Action<VisualElement> destroyCell
	{
		[Address(RVA = "0x1C412D4", Offset = "0x1C412D4", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x600082E")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000161")]
	public Action<VisualElement> destroyHeader
	{
		[Address(RVA = "0x1C4125C", Offset = "0x1C4125C", Length = "0x8")]
		[Token(Token = "0x6000829")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000150")]
	internal int displayIndex
	{
		[Address(RVA = "0x1C408A0", Offset = "0x1C408A0", Length = "0xB0")]
		[Token(Token = "0x600080C")]
		internal get { } //Length: 176
	}

	[CreateProperty]
	[Token(Token = "0x1700015C")]
	public VisualTreeAsset headerTemplate
	{
		[Address(RVA = "0x1C4102C", Offset = "0x1C4102C", Length = "0x8")]
		[Token(Token = "0x6000821")]
		 get { } //Length: 8
		[Address(RVA = "0x1C41034", Offset = "0x1C41034", Length = "0xD8")]
		[Token(Token = "0x6000822")]
		 set { } //Length: 216
	}

	[CreateProperty]
	[Token(Token = "0x1700014D")]
	public Background icon
	{
		[Address(RVA = "0x1C40704", Offset = "0x1C40704", Length = "0xC")]
		[Token(Token = "0x6000808")]
		 get { } //Length: 12
		[Address(RVA = "0x1C40710", Offset = "0x1C40710", Length = "0xC4")]
		[Token(Token = "0x6000809")]
		 set { } //Length: 196
	}

	[Token(Token = "0x1700014F")]
	internal int index
	{
		[Address(RVA = "0x1C407DC", Offset = "0x1C407DC", Length = "0x18")]
		[Token(Token = "0x600080B")]
		internal get { } //Length: 24
	}

	[Token(Token = "0x17000162")]
	public Func<VisualElement> makeCell
	{
		[Address(RVA = "0x1C41264", Offset = "0x1C41264", Length = "0x8")]
		[Token(Token = "0x600082A")]
		 get { } //Length: 8
		[Address(RVA = "0x1C4126C", Offset = "0x1C4126C", Length = "0x58")]
		[Token(Token = "0x600082B")]
		 set { } //Length: 88
	}

	[Token(Token = "0x1700015E")]
	public Func<VisualElement> makeHeader
	{
		[Address(RVA = "0x1C411EC", Offset = "0x1C411EC", Length = "0x8")]
		[Token(Token = "0x6000825")]
		 get { } //Length: 8
		[Address(RVA = "0x1C411F4", Offset = "0x1C411F4", Length = "0x58")]
		[Token(Token = "0x6000826")]
		 set { } //Length: 88
	}

	[CreateProperty]
	[Token(Token = "0x17000155")]
	public Length maxWidth
	{
		[Address(RVA = "0x1C40CA4", Offset = "0x1C40CA4", Length = "0x8")]
		[Token(Token = "0x6000814")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40CAC", Offset = "0x1C40CAC", Length = "0xB0")]
		[Token(Token = "0x6000815")]
		 set { } //Length: 176
	}

	[CreateProperty]
	[Token(Token = "0x17000154")]
	public Length minWidth
	{
		[Address(RVA = "0x1C40BEC", Offset = "0x1C40BEC", Length = "0x8")]
		[Token(Token = "0x6000812")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40BF4", Offset = "0x1C40BF4", Length = "0xB0")]
		[Token(Token = "0x6000813")]
		 set { } //Length: 176
	}

	[CreateProperty]
	[Token(Token = "0x1700014B")]
	public string name
	{
		[Address(RVA = "0x1C404EC", Offset = "0x1C404EC", Length = "0x8")]
		[Token(Token = "0x6000804")]
		 get { } //Length: 8
		[Address(RVA = "0x1C404F4", Offset = "0x1C404F4", Length = "0xA8")]
		[Token(Token = "0x6000805")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x17000159")]
	public bool optional
	{
		[Address(RVA = "0x1C40EC4", Offset = "0x1C40EC4", Length = "0x8")]
		[Token(Token = "0x600081C")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40ECC", Offset = "0x1C40ECC", Length = "0xA8")]
		[Token(Token = "0x600081D")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x1700015A")]
	public bool resizable
	{
		[Address(RVA = "0x1C40F74", Offset = "0x1C40F74", Length = "0x8")]
		[Token(Token = "0x600081E")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40F7C", Offset = "0x1C40F7C", Length = "0xA8")]
		[Token(Token = "0x600081F")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x17000157")]
	public bool sortable
	{
		[Address(RVA = "0x1C40D64", Offset = "0x1C40D64", Length = "0x8")]
		[Token(Token = "0x6000818")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40D6C", Offset = "0x1C40D6C", Length = "0xA8")]
		[Token(Token = "0x6000819")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x17000158")]
	public bool stretchable
	{
		[Address(RVA = "0x1C40E14", Offset = "0x1C40E14", Length = "0x8")]
		[Token(Token = "0x600081A")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40E1C", Offset = "0x1C40E1C", Length = "0xA8")]
		[Token(Token = "0x600081B")]
		 set { } //Length: 168
	}

	[CreateProperty]
	[Token(Token = "0x1700014C")]
	public string title
	{
		[Address(RVA = "0x1C4064C", Offset = "0x1C4064C", Length = "0x8")]
		[Token(Token = "0x6000806")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40654", Offset = "0x1C40654", Length = "0xB0")]
		[Token(Token = "0x6000807")]
		 set { } //Length: 176
	}

	[Token(Token = "0x17000164")]
	public Action<VisualElement, Int32> unbindCell
	{
		[Address(RVA = "0x1C412CC", Offset = "0x1C412CC", Length = "0x8")]
		[Token(Token = "0x600082D")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000160")]
	public Action<VisualElement> unbindHeader
	{
		[Address(RVA = "0x1C41254", Offset = "0x1C41254", Length = "0x8")]
		[Token(Token = "0x6000828")]
		 get { } //Length: 8
	}

	[CreateProperty]
	[Token(Token = "0x17000152")]
	public bool visible
	{
		[Address(RVA = "0x1C40A30", Offset = "0x1C40A30", Length = "0x8")]
		[Token(Token = "0x600080E")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40A38", Offset = "0x1C40A38", Length = "0xA8")]
		[Token(Token = "0x600080F")]
		 set { } //Length: 168
	}

	[Token(Token = "0x17000151")]
	internal int visibleIndex
	{
		[Address(RVA = "0x1C40968", Offset = "0x1C40968", Length = "0xB0")]
		[Token(Token = "0x600080D")]
		internal get { } //Length: 176
	}

	[CreateProperty]
	[Token(Token = "0x17000153")]
	public Length width
	{
		[Address(RVA = "0x1C40AE0", Offset = "0x1C40AE0", Length = "0x8")]
		[Token(Token = "0x6000810")]
		 get { } //Length: 8
		[Address(RVA = "0x1C40AE8", Offset = "0x1C40AE8", Length = "0xD4")]
		[Token(Token = "0x6000811")]
		 set { } //Length: 212
	}

	[Address(RVA = "0x1C41688", Offset = "0x1C41688", Length = "0x390")]
	[Token(Token = "0x600083B")]
	private static Column() { }

	[Address(RVA = "0x1C41618", Offset = "0x1C41618", Length = "0x70")]
	[Token(Token = "0x600083A")]
	public Column() { }

	[Address(RVA = "0x1C412EC", Offset = "0x1C412EC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000831")]
	internal void add_changed(Action<Column, ColumnDataType> value) { }

	[Address(RVA = "0x1C4038C", Offset = "0x1C4038C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000802")]
	public override void add_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	[Address(RVA = "0x1C4144C", Offset = "0x1C4144C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000833")]
	internal void add_resized(Action<Column> value) { }

	[Address(RVA = "0x1C412C4", Offset = "0x1C412C4", Length = "0x8")]
	[Token(Token = "0x600082C")]
	public Action<VisualElement, Int32> get_bindCell() { }

	[Address(RVA = "0x1C4124C", Offset = "0x1C4124C", Length = "0x8")]
	[Token(Token = "0x6000827")]
	public Action<VisualElement> get_bindHeader() { }

	[Address(RVA = "0x1C4110C", Offset = "0x1C4110C", Length = "0x8")]
	[Token(Token = "0x6000823")]
	public VisualTreeAsset get_cellTemplate() { }

	[Address(RVA = "0x1C412DC", Offset = "0x1C412DC", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600082F")]
	public Columns get_collection() { }

	[Address(RVA = "0x1C407D4", Offset = "0x1C407D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600080A")]
	public Comparison<Int32> get_comparison() { }

	[Address(RVA = "0x1C40D5C", Offset = "0x1C40D5C", Length = "0x8")]
	[Token(Token = "0x6000816")]
	internal float get_desiredWidth() { }

	[Address(RVA = "0x1C412D4", Offset = "0x1C412D4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x600082E")]
	public Action<VisualElement> get_destroyCell() { }

	[Address(RVA = "0x1C4125C", Offset = "0x1C4125C", Length = "0x8")]
	[Token(Token = "0x6000829")]
	public Action<VisualElement> get_destroyHeader() { }

	[Address(RVA = "0x1C408A0", Offset = "0x1C408A0", Length = "0xB0")]
	[Token(Token = "0x600080C")]
	internal int get_displayIndex() { }

	[Address(RVA = "0x1C4102C", Offset = "0x1C4102C", Length = "0x8")]
	[Token(Token = "0x6000821")]
	public VisualTreeAsset get_headerTemplate() { }

	[Address(RVA = "0x1C40704", Offset = "0x1C40704", Length = "0xC")]
	[Token(Token = "0x6000808")]
	public Background get_icon() { }

	[Address(RVA = "0x1C407DC", Offset = "0x1C407DC", Length = "0x18")]
	[Token(Token = "0x600080B")]
	internal int get_index() { }

	[Address(RVA = "0x1C41264", Offset = "0x1C41264", Length = "0x8")]
	[Token(Token = "0x600082A")]
	public Func<VisualElement> get_makeCell() { }

	[Address(RVA = "0x1C411EC", Offset = "0x1C411EC", Length = "0x8")]
	[Token(Token = "0x6000825")]
	public Func<VisualElement> get_makeHeader() { }

	[Address(RVA = "0x1C40CA4", Offset = "0x1C40CA4", Length = "0x8")]
	[Token(Token = "0x6000814")]
	public Length get_maxWidth() { }

	[Address(RVA = "0x1C40BEC", Offset = "0x1C40BEC", Length = "0x8")]
	[Token(Token = "0x6000812")]
	public Length get_minWidth() { }

	[Address(RVA = "0x1C404EC", Offset = "0x1C404EC", Length = "0x8")]
	[Token(Token = "0x6000804")]
	public string get_name() { }

	[Address(RVA = "0x1C40EC4", Offset = "0x1C40EC4", Length = "0x8")]
	[Token(Token = "0x600081C")]
	public bool get_optional() { }

	[Address(RVA = "0x1C40F74", Offset = "0x1C40F74", Length = "0x8")]
	[Token(Token = "0x600081E")]
	public bool get_resizable() { }

	[Address(RVA = "0x1C40D64", Offset = "0x1C40D64", Length = "0x8")]
	[Token(Token = "0x6000818")]
	public bool get_sortable() { }

	[Address(RVA = "0x1C40E14", Offset = "0x1C40E14", Length = "0x8")]
	[Token(Token = "0x600081A")]
	public bool get_stretchable() { }

	[Address(RVA = "0x1C4064C", Offset = "0x1C4064C", Length = "0x8")]
	[Token(Token = "0x6000806")]
	public string get_title() { }

	[Address(RVA = "0x1C412CC", Offset = "0x1C412CC", Length = "0x8")]
	[Token(Token = "0x600082D")]
	public Action<VisualElement, Int32> get_unbindCell() { }

	[Address(RVA = "0x1C41254", Offset = "0x1C41254", Length = "0x8")]
	[Token(Token = "0x6000828")]
	public Action<VisualElement> get_unbindHeader() { }

	[Address(RVA = "0x1C40A30", Offset = "0x1C40A30", Length = "0x8")]
	[Token(Token = "0x600080E")]
	public bool get_visible() { }

	[Address(RVA = "0x1C40968", Offset = "0x1C40968", Length = "0xB0")]
	[Token(Token = "0x600080D")]
	internal int get_visibleIndex() { }

	[Address(RVA = "0x1C40AE0", Offset = "0x1C40AE0", Length = "0x8")]
	[Token(Token = "0x6000810")]
	public Length get_width() { }

	[Address(RVA = "0x1C415D0", Offset = "0x1C415D0", Length = "0x24")]
	[Token(Token = "0x6000838")]
	internal float GetMaxWidth(float layoutWidth) { }

	[Address(RVA = "0x1C415F4", Offset = "0x1C415F4", Length = "0x24")]
	[Token(Token = "0x6000839")]
	internal float GetMinWidth(float layoutWidth) { }

	[Address(RVA = "0x1C415AC", Offset = "0x1C415AC", Length = "0x24")]
	[Token(Token = "0x6000837")]
	internal float GetWidth(float layoutWidth) { }

	[Address(RVA = "0x1C4059C", Offset = "0x1C4059C", Length = "0x34")]
	[Token(Token = "0x6000835")]
	private void NotifyChange(ColumnDataType type) { }

	[Address(RVA = "0x1C405D0", Offset = "0x1C405D0", Length = "0x7C")]
	[Token(Token = "0x6000836")]
	private void NotifyPropertyChanged(in BindingId property) { }

	[Address(RVA = "0x1C4139C", Offset = "0x1C4139C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000832")]
	internal void remove_changed(Action<Column, ColumnDataType> value) { }

	[Address(RVA = "0x1C4043C", Offset = "0x1C4043C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000803")]
	public override void remove_propertyChanged(EventHandler<BindablePropertyChangedEventArgs> value) { }

	[Address(RVA = "0x1C414FC", Offset = "0x1C414FC", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000834")]
	internal void remove_resized(Action<Column> value) { }

	[Address(RVA = "0x1C41024", Offset = "0x1C41024", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000820")]
	public void set_bindingPath(string value) { }

	[Address(RVA = "0x1C41114", Offset = "0x1C41114", Length = "0xD8")]
	[Token(Token = "0x6000824")]
	public void set_cellTemplate(VisualTreeAsset value) { }

	[Address(RVA = "0x1C412E4", Offset = "0x1C412E4", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000830")]
	internal void set_collection(Columns value) { }

	[Address(RVA = "0x1C40BBC", Offset = "0x1C40BBC", Length = "0x30")]
	[Token(Token = "0x6000817")]
	internal void set_desiredWidth(float value) { }

	[Address(RVA = "0x1C41034", Offset = "0x1C41034", Length = "0xD8")]
	[Token(Token = "0x6000822")]
	public void set_headerTemplate(VisualTreeAsset value) { }

	[Address(RVA = "0x1C40710", Offset = "0x1C40710", Length = "0xC4")]
	[Token(Token = "0x6000809")]
	public void set_icon(Background value) { }

	[Address(RVA = "0x1C4126C", Offset = "0x1C4126C", Length = "0x58")]
	[Token(Token = "0x600082B")]
	public void set_makeCell(Func<VisualElement> value) { }

	[Address(RVA = "0x1C411F4", Offset = "0x1C411F4", Length = "0x58")]
	[Token(Token = "0x6000826")]
	public void set_makeHeader(Func<VisualElement> value) { }

	[Address(RVA = "0x1C40CAC", Offset = "0x1C40CAC", Length = "0xB0")]
	[Token(Token = "0x6000815")]
	public void set_maxWidth(Length value) { }

	[Address(RVA = "0x1C40BF4", Offset = "0x1C40BF4", Length = "0xB0")]
	[Token(Token = "0x6000813")]
	public void set_minWidth(Length value) { }

	[Address(RVA = "0x1C404F4", Offset = "0x1C404F4", Length = "0xA8")]
	[Token(Token = "0x6000805")]
	public void set_name(string value) { }

	[Address(RVA = "0x1C40ECC", Offset = "0x1C40ECC", Length = "0xA8")]
	[Token(Token = "0x600081D")]
	public void set_optional(bool value) { }

	[Address(RVA = "0x1C40F7C", Offset = "0x1C40F7C", Length = "0xA8")]
	[Token(Token = "0x600081F")]
	public void set_resizable(bool value) { }

	[Address(RVA = "0x1C40D6C", Offset = "0x1C40D6C", Length = "0xA8")]
	[Token(Token = "0x6000819")]
	public void set_sortable(bool value) { }

	[Address(RVA = "0x1C40E1C", Offset = "0x1C40E1C", Length = "0xA8")]
	[Token(Token = "0x600081B")]
	public void set_stretchable(bool value) { }

	[Address(RVA = "0x1C40654", Offset = "0x1C40654", Length = "0xB0")]
	[Token(Token = "0x6000807")]
	public void set_title(string value) { }

	[Address(RVA = "0x1C40A38", Offset = "0x1C40A38", Length = "0xA8")]
	[Token(Token = "0x600080F")]
	public void set_visible(bool value) { }

	[Address(RVA = "0x1C40AE8", Offset = "0x1C40AE8", Length = "0xD4")]
	[Token(Token = "0x6000811")]
	public void set_width(Length value) { }

}

