namespace UnityEngine.Rendering;

[Token(Token = "0x200006E")]
public abstract class DebugDisplaySettingsPanel : IDebugDisplaySettingsPanelDisposable, IDebugDisplaySettingsPanel, IDisposable
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000158")]
	private readonly List<Widget> m_Widgets; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000159")]
	private readonly DisplayInfoAttribute m_DisplayInfo; //Field offset: 0x18

	[Token(Token = "0x1700004C")]
	public override Flags Flags
	{
		[Address(RVA = "0x18E7164", Offset = "0x18E7164", Length = "0x8")]
		[Token(Token = "0x6000511")]
		 get { } //Length: 8
	}

	[Token(Token = "0x1700004A")]
	public override int Order
	{
		[Address(RVA = "0x18E70FC", Offset = "0x18E70FC", Length = "0x18")]
		[Token(Token = "0x600050F")]
		 get { } //Length: 24
	}

	[Token(Token = "0x17000049")]
	public override string PanelName
	{
		[Address(RVA = "0x18E70D0", Offset = "0x18E70D0", Length = "0x2C")]
		[Token(Token = "0x600050E")]
		 get { } //Length: 44
	}

	[Token(Token = "0x1700004B")]
	public override Widget[] Widgets
	{
		[Address(RVA = "0x18E7114", Offset = "0x18E7114", Length = "0x50")]
		[Token(Token = "0x6000510")]
		 get { } //Length: 80
	}

	[Address(RVA = "0x18E72B0", Offset = "0x18E72B0", Length = "0x140")]
	[Token(Token = "0x6000515")]
	protected DebugDisplaySettingsPanel() { }

	[Address(RVA = "0x18E716C", Offset = "0x18E716C", Length = "0xA4")]
	[Token(Token = "0x6000512")]
	protected void AddWidget(Widget widget) { }

	[Address(RVA = "0x18E7210", Offset = "0x18E7210", Length = "0x9C")]
	[Token(Token = "0x6000513")]
	protected void Clear() { }

	[Address(RVA = "0x18E72AC", Offset = "0x18E72AC", Length = "0x4")]
	[Token(Token = "0x6000514")]
	public override void Dispose() { }

	[Address(RVA = "0x18E7164", Offset = "0x18E7164", Length = "0x8")]
	[Token(Token = "0x6000511")]
	public override Flags get_Flags() { }

	[Address(RVA = "0x18E70FC", Offset = "0x18E70FC", Length = "0x18")]
	[Token(Token = "0x600050F")]
	public override int get_Order() { }

	[Address(RVA = "0x18E70D0", Offset = "0x18E70D0", Length = "0x2C")]
	[Token(Token = "0x600050E")]
	public override string get_PanelName() { }

	[Address(RVA = "0x18E7114", Offset = "0x18E7114", Length = "0x50")]
	[Token(Token = "0x6000510")]
	public override Widget[] get_Widgets() { }

}

