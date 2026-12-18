namespace UnityEngine.UIElements;

[Token(Token = "0x2000212")]
public class NavigationMoveEvent : NavigationEventBase<NavigationMoveEvent>
{
	[CompilerGenerated]
	[Token(Token = "0x2000214")]
	private sealed class <>c
	{
		[Token(Token = "0x40008A6")]
		public static readonly <>c <>9; //Field offset: 0x0

		[Address(RVA = "0x1C8E028", Offset = "0x1C8E028", Length = "0x5C")]
		[Token(Token = "0x6000EBF")]
		private static <>c() { }

		[Address(RVA = "0x1C8E084", Offset = "0x1C8E084", Length = "0x8")]
		[Token(Token = "0x6000EC0")]
		public <>c() { }

		[Address(RVA = "0x1C8E08C", Offset = "0x1C8E08C", Length = "0x50")]
		[Token(Token = "0x6000EC1")]
		internal NavigationMoveEvent <.cctor>b__0_0() { }

	}

	[Token(Token = "0x2000213")]
	internal enum Direction
	{
		None = 0,
		Left = 1,
		Up = 2,
		Right = 3,
		Down = 4,
		Next = 5,
		Previous = 6,
	}

	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x6C")]
	[Token(Token = "0x400089C")]
	private Direction <direction>k__BackingField; //Field offset: 0x6C
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x70")]
	[Token(Token = "0x400089D")]
	private Vector2 <move>k__BackingField; //Field offset: 0x70

	[Token(Token = "0x1700029C")]
	public private Direction direction
	{
		[Address(RVA = "0x1C8DC30", Offset = "0x1C8DC30", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EB4")]
		 get { } //Length: 8
		[Address(RVA = "0x1C8DC38", Offset = "0x1C8DC38", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EB5")]
		private set { } //Length: 8
	}

	[Token(Token = "0x1700029D")]
	private Vector2 move
	{
		[Address(RVA = "0x1C8DC40", Offset = "0x1C8DC40", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EB6")]
		private set { } //Length: 8
	}

	[Address(RVA = "0x1C8DAF0", Offset = "0x1C8DAF0", Length = "0xEC")]
	[Token(Token = "0x6000EB2")]
	private static NavigationMoveEvent() { }

	[Address(RVA = "0x1C8DE90", Offset = "0x1C8DE90", Length = "0x50")]
	[Token(Token = "0x6000EBC")]
	public NavigationMoveEvent() { }

	[Address(RVA = "0x1C8DBDC", Offset = "0x1C8DBDC", Length = "0x54")]
	[Token(Token = "0x6000EB3")]
	internal static Direction DetermineMoveDirection(float x, float y, float deadZone = 0.6) { }

	[Address(RVA = "0x1C8DC30", Offset = "0x1C8DC30", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EB4")]
	public Direction get_direction() { }

	[Address(RVA = "0x1C8DC48", Offset = "0x1C8DC48", Length = "0xFC")]
	[Token(Token = "0x6000EB7")]
	public static NavigationMoveEvent GetPooled(Vector2 moveVector, EventModifiers modifiers = 0) { }

	[Address(RVA = "0x1C8A420", Offset = "0x1C8A420", Length = "0x100")]
	[Token(Token = "0x6000EB8")]
	internal static NavigationMoveEvent GetPooled(Vector2 moveVector, NavigationDeviceType deviceType, EventModifiers modifiers = 0) { }

	[Address(RVA = "0x1C8DD44", Offset = "0x1C8DD44", Length = "0xA8")]
	[Token(Token = "0x6000EB9")]
	public static NavigationMoveEvent GetPooled(Direction direction, EventModifiers modifiers = 0) { }

	[Address(RVA = "0x1C8A374", Offset = "0x1C8A374", Length = "0xAC")]
	[Token(Token = "0x6000EBA")]
	internal static NavigationMoveEvent GetPooled(Direction direction, NavigationDeviceType deviceType, EventModifiers modifiers = 0) { }

	[Address(RVA = "0x1C8DDEC", Offset = "0x1C8DDEC", Length = "0x50")]
	[Token(Token = "0x6000EBB")]
	protected virtual void Init() { }

	[Address(RVA = "0x1C8DE3C", Offset = "0x1C8DE3C", Length = "0x54")]
	[Token(Token = "0x6000EBD")]
	private void LocalInit() { }

	[Address(RVA = "0x1C8DEE0", Offset = "0x1C8DEE0", Length = "0x148")]
	[Token(Token = "0x6000EBE")]
	protected private virtual void PostDispatch(IPanel panel) { }

	[Address(RVA = "0x1C8DC38", Offset = "0x1C8DC38", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EB5")]
	private void set_direction(Direction value) { }

	[Address(RVA = "0x1C8DC40", Offset = "0x1C8DC40", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EB6")]
	private void set_move(Vector2 value) { }

}

