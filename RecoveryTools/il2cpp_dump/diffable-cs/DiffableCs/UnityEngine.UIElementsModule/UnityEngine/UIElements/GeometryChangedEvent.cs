namespace UnityEngine.UIElements;

[EventCategory(EventCategory::Geometry (7))]
[Token(Token = "0x20001F0")]
public class GeometryChangedEvent : EventBase<GeometryChangedEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20001F1")]
	private sealed class <>c
	{
		[Token(Token = "0x400087C")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8AB2C", Offset = "0x1C8AB2C", Length = "0x5C")]
		[Token(Token = "0x6000E03")]
		private static <>c() { }

		[Address(RVA = "0x1C8AB88", Offset = "0x1C8AB88", Length = "0x8")]
		[Token(Token = "0x6000E04")]
		public <>c() { }

		[Address(RVA = "0x1C8AB90", Offset = "0x1C8AB90", Length = "0x50")]
		[Token(Token = "0x6000E05")]
		internal GeometryChangedEvent <.cctor>b__0_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x64")]
	[Token(Token = "0x4000879")]
	private Rect <oldRect>k__BackingField; //Field offset: 0x64
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x74")]
	[Token(Token = "0x400087A")]
	private Rect <newRect>k__BackingField; //Field offset: 0x74
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x84")]
	[Token(Token = "0x400087B")]
	private int <layoutPass>k__BackingField; //Field offset: 0x84

	[Token(Token = "0x1700027B")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal int layoutPass
	{
		[Address(RVA = "0x1C8AAA8", Offset = "0x1C8AAA8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E00")]
		internal get { } //Length: 8
		[Address(RVA = "0x1C8AAB0", Offset = "0x1C8AAB0", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000E01")]
		internal set { } //Length: 8
	}

	[Token(Token = "0x1700027A")]
	public private Rect newRect
	{
		[Address(RVA = "0x1C8AA90", Offset = "0x1C8AA90", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000DFE")]
		 get { } //Length: 12
		[Address(RVA = "0x1C8AA9C", Offset = "0x1C8AA9C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000DFF")]
		private set { } //Length: 12
	}

	[Token(Token = "0x17000279")]
	public private Rect oldRect
	{
		[Address(RVA = "0x1C8AA78", Offset = "0x1C8AA78", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000DFC")]
		 get { } //Length: 12
		[Address(RVA = "0x1C8AA84", Offset = "0x1C8AA84", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000DFD")]
		private set { } //Length: 12
	}

	[Address(RVA = "0x1C8A848", Offset = "0x1C8A848", Length = "0xEC")]
	[Token(Token = "0x6000DF8")]
	private static GeometryChangedEvent() { }

	[Address(RVA = "0x1C8AAB8", Offset = "0x1C8AAB8", Length = "0x74")]
	[Token(Token = "0x6000E02")]
	public GeometryChangedEvent() { }

	[Address(RVA = "0x1C8AAA8", Offset = "0x1C8AAA8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E00")]
	internal int get_layoutPass() { }

	[Address(RVA = "0x1C8AA90", Offset = "0x1C8AA90", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000DFE")]
	public Rect get_newRect() { }

	[Address(RVA = "0x1C8AA78", Offset = "0x1C8AA78", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000DFC")]
	public Rect get_oldRect() { }

	[Address(RVA = "0x1C8A934", Offset = "0x1C8A934", Length = "0xC0")]
	[Token(Token = "0x6000DF9")]
	public static GeometryChangedEvent GetPooled(Rect oldRect, Rect newRect) { }

	[Address(RVA = "0x1C8A9F4", Offset = "0x1C8A9F4", Length = "0x50")]
	[Token(Token = "0x6000DFA")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8AA44", Offset = "0x1C8AA44", Length = "0x34")]
	[Token(Token = "0x6000DFB")]
	private void LocalInit() { }

	[Address(RVA = "0x1C8AAB0", Offset = "0x1C8AAB0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000E01")]
	internal void set_layoutPass(int value) { }

	[Address(RVA = "0x1C8AA9C", Offset = "0x1C8AA9C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000DFF")]
	private void set_newRect(Rect value) { }

	[Address(RVA = "0x1C8AA84", Offset = "0x1C8AA84", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000DFD")]
	private void set_oldRect(Rect value) { }

}

