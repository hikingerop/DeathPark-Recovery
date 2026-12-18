namespace UnityEngine.UIElements;

[Token(Token = "0x200021E")]
internal static class PointerDeviceState
{
	[Flags]
	[Token(Token = "0x200021F")]
	public enum LocationFlag
	{
		None = 0,
		OutsidePanel = 1,
	}

	[Token(Token = "0x2000220")]
	private struct PointerLocation
	{
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40008B3")]
		private Vector2 <Position>k__BackingField; //Field offset: 0x0
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40008B4")]
		private IPanel <Panel>k__BackingField; //Field offset: 0x8
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40008B5")]
		private LocationFlag <Flags>k__BackingField; //Field offset: 0x10

		[Token(Token = "0x170002A2")]
		internal LocationFlag Flags
		{
			[Address(RVA = "0x1C8F2A0", Offset = "0x1C8F2A0", Length = "0x8")]
			[CompilerGenerated]
			[IsReadOnly]
			[Token(Token = "0x6000EF0")]
			internal get { } //Length: 8
			[Address(RVA = "0x1C8F2A8", Offset = "0x1C8F2A8", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000EF1")]
			private set { } //Length: 8
		}

		[Token(Token = "0x170002A1")]
		internal IPanel Panel
		{
			[Address(RVA = "0x1C8F290", Offset = "0x1C8F290", Length = "0x8")]
			[CompilerGenerated]
			[IsReadOnly]
			[Token(Token = "0x6000EEE")]
			internal get { } //Length: 8
			[Address(RVA = "0x1C8F298", Offset = "0x1C8F298", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000EEF")]
			private set { } //Length: 8
		}

		[Token(Token = "0x170002A0")]
		internal Vector2 Position
		{
			[Address(RVA = "0x1C8F280", Offset = "0x1C8F280", Length = "0x8")]
			[CompilerGenerated]
			[IsReadOnly]
			[Token(Token = "0x6000EEC")]
			internal get { } //Length: 8
			[Address(RVA = "0x1C8F288", Offset = "0x1C8F288", Length = "0x8")]
			[CompilerGenerated]
			[Token(Token = "0x6000EED")]
			private set { } //Length: 8
		}

		[Address(RVA = "0x1C8F2A0", Offset = "0x1C8F2A0", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000EF0")]
		internal LocationFlag get_Flags() { }

		[Address(RVA = "0x1C8F290", Offset = "0x1C8F290", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000EEE")]
		internal IPanel get_Panel() { }

		[Address(RVA = "0x1C8F280", Offset = "0x1C8F280", Length = "0x8")]
		[CompilerGenerated]
		[IsReadOnly]
		[Token(Token = "0x6000EEC")]
		internal Vector2 get_Position() { }

		[Address(RVA = "0x1C8F2A8", Offset = "0x1C8F2A8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EF1")]
		private void set_Flags(LocationFlag value) { }

		[Address(RVA = "0x1C8F298", Offset = "0x1C8F298", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EEF")]
		private void set_Panel(IPanel value) { }

		[Address(RVA = "0x1C8F288", Offset = "0x1C8F288", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000EED")]
		private void set_Position(Vector2 value) { }

		[Address(RVA = "0x1C8EA60", Offset = "0x1C8EA60", Length = "0xF4")]
		[Token(Token = "0x6000EF2")]
		internal void SetLocation(Vector2 position, IPanel panel) { }

	}

	[Token(Token = "0x40008AD")]
	private static PointerLocation[] s_PlayerPointerLocations; //Field offset: 0x0
	[Token(Token = "0x40008AE")]
	private static Int32[] s_PressedButtons; //Field offset: 0x8
	[Token(Token = "0x40008AF")]
	private static readonly IPanel[] s_PlayerPanelWithSoftPointerCapture; //Field offset: 0x10

	[Address(RVA = "0x1C8F178", Offset = "0x1C8F178", Length = "0x108")]
	[Token(Token = "0x6000EEB")]
	private static PointerDeviceState() { }

	[Address(RVA = "0x1C8EE18", Offset = "0x1C8EE18", Length = "0x80")]
	[Token(Token = "0x6000EE4")]
	public static IPanel GetPanel(int pointerId, ContextType contextType) { }

	[Address(RVA = "0x1C8F0FC", Offset = "0x1C8F0FC", Length = "0x7C")]
	[Token(Token = "0x6000EEA")]
	internal static IPanel GetPlayerPanelWithSoftPointerCapture(int pointerId) { }

	[Address(RVA = "0x1C841D0", Offset = "0x1C841D0", Length = "0x80")]
	[Token(Token = "0x6000EE3")]
	public static Vector2 GetPointerPosition(int pointerId, ContextType contextType) { }

	[Address(RVA = "0x1C8EF3C", Offset = "0x1C8EF3C", Length = "0x7C")]
	[Token(Token = "0x6000EE7")]
	public static int GetPressedButtons(int pointerId) { }

	[Address(RVA = "0x1C8EFB8", Offset = "0x1C8EFB8", Length = "0x98")]
	[Token(Token = "0x6000EE8")]
	internal static bool HasAdditionalPressedButtons(int pointerId, int exceptButtonId) { }

	[Address(RVA = "0x1C8EE98", Offset = "0x1C8EE98", Length = "0xC")]
	[Token(Token = "0x6000EE5")]
	private static bool HasFlagFast(LocationFlag flagSet, LocationFlag flag) { }

	[Address(RVA = "0x1C8EEA4", Offset = "0x1C8EEA4", Length = "0x98")]
	[Token(Token = "0x6000EE6")]
	public static bool HasLocationFlag(int pointerId, ContextType contextType, LocationFlag flag) { }

	[Address(RVA = "0x1C8EC00", Offset = "0x1C8EC00", Length = "0x10C")]
	[Token(Token = "0x6000EE0")]
	public static void PressButton(int pointerId, int buttonId) { }

	[Address(RVA = "0x1C8CC40", Offset = "0x1C8CC40", Length = "0x7C")]
	[Token(Token = "0x6000EE2")]
	public static void ReleaseAllButtons(int pointerId) { }

	[Address(RVA = "0x1C8ED0C", Offset = "0x1C8ED0C", Length = "0x10C")]
	[Token(Token = "0x6000EE1")]
	public static void ReleaseButton(int pointerId, int buttonId) { }

	[Address(RVA = "0x1C8E87C", Offset = "0x1C8E87C", Length = "0x1E4")]
	[Token(Token = "0x6000EDE")]
	internal static void RemovePanelData(IPanel panel) { }

	[Address(RVA = "0x1C8EB54", Offset = "0x1C8EB54", Length = "0xAC")]
	[Token(Token = "0x6000EDF")]
	public static void SavePointerPosition(int pointerId, Vector2 position, IPanel panel, ContextType contextType) { }

	[Address(RVA = "0x1C8F050", Offset = "0x1C8F050", Length = "0xAC")]
	[Token(Token = "0x6000EE9")]
	internal static void SetPlayerPanelWithSoftPointerCapture(int pointerId, IPanel panel) { }

}

