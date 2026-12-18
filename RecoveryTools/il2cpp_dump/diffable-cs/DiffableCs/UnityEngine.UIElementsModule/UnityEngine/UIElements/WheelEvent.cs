namespace UnityEngine.UIElements;

[Token(Token = "0x20001FD")]
public class WheelEvent : MouseEventBase<WheelEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x20001FE")]
	private sealed class <>c
	{
		[Token(Token = "0x400088B")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8BB78", Offset = "0x1C8BB78", Length = "0x5C")]
		[Token(Token = "0x6000E5F")]
		private static <>c() { }

		[Address(RVA = "0x1C8BBD4", Offset = "0x1C8BBD4", Length = "0x8")]
		[Token(Token = "0x6000E60")]
		public <>c() { }

		[Address(RVA = "0x1C8BBDC", Offset = "0x1C8BBDC", Length = "0x50")]
		[Token(Token = "0x6000E61")]
		internal WheelEvent <.cctor>b__1_0() { }

	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x98")]
	[Token(Token = "0x400088A")]
	private Vector3 <delta>k__BackingField; //Field offset: 0x98

	[Token(Token = "0x17000293")]
	public private Vector3 delta
	{
		[Address(RVA = "0x1C8B82C", Offset = "0x1C8B82C", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000E56")]
		 get { } //Length: 12
		[Address(RVA = "0x1C8B838", Offset = "0x1C8B838", Length = "0xC")]
		[CompilerGenerated]
		[Token(Token = "0x6000E57")]
		private set { } //Length: 12
	}

	[Address(RVA = "0x1C8B740", Offset = "0x1C8B740", Length = "0xEC")]
	[Token(Token = "0x6000E55")]
	private static WheelEvent() { }

	[Address(RVA = "0x1C8BAA8", Offset = "0x1C8BAA8", Length = "0x50")]
	[Token(Token = "0x6000E5D")]
	public WheelEvent() { }

	[Address(RVA = "0x1C8BAF8", Offset = "0x1C8BAF8", Length = "0x80")]
	[Token(Token = "0x6000E5E")]
	internal virtual void Dispatch(BaseVisualElementPanel panel) { }

	[Address(RVA = "0x1C8B82C", Offset = "0x1C8B82C", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000E56")]
	public Vector3 get_delta() { }

	[Address(RVA = "0x1C8B844", Offset = "0x1C8B844", Length = "0x74")]
	[Token(Token = "0x6000E58")]
	public static WheelEvent GetPooled(Event systemEvent) { }

	[Address(RVA = "0x1C8B8B8", Offset = "0x1C8B8B8", Length = "0xC8")]
	[Token(Token = "0x6000E59")]
	internal static WheelEvent GetPooled(Vector3 delta, Vector3 mousePosition, EventModifiers modifiers = 0) { }

	[Address(RVA = "0x1C8B980", Offset = "0x1C8B980", Length = "0x78")]
	[Token(Token = "0x6000E5A")]
	internal static WheelEvent GetPooled(Vector3 delta, IPointerEvent pointerEvent) { }

	[Address(RVA = "0x1C8B9F8", Offset = "0x1C8B9F8", Length = "0x50")]
	[Token(Token = "0x6000E5B")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8BA48", Offset = "0x1C8BA48", Length = "0x60")]
	[Token(Token = "0x6000E5C")]
	private void LocalInit() { }

	[Address(RVA = "0x1C8B838", Offset = "0x1C8B838", Length = "0xC")]
	[CompilerGenerated]
	[Token(Token = "0x6000E57")]
	private void set_delta(Vector3 value) { }

}

