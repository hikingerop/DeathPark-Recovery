namespace UnityEngine.UIElements;

[Token(Token = "0x200025F")]
internal class RuntimePanel : BaseRuntimePanel, IRuntimePanel, IPanel, IDisposable
{
	[CompilerGenerated]
	[Token(Token = "0x2000260")]
	private sealed class <>c
	{
		[Token(Token = "0x400095E")]
		public static readonly <>c <>9; //Field offset: 0x0
		[Token(Token = "0x400095F")]
		public static EventCallback<FocusEvent, RuntimePanel> <>9__5_0; //Field offset: 0x8

		[Address(RVA = "0x1C9AA98", Offset = "0x1C9AA98", Length = "0x5C")]
		[Token(Token = "0x60010AC")]
		private static <>c() { }

		[Address(RVA = "0x1C9AAF4", Offset = "0x1C9AAF4", Length = "0x8")]
		[Token(Token = "0x60010AD")]
		public <>c() { }

		[Address(RVA = "0x1C9AAFC", Offset = "0x1C9AAFC", Length = "0x14")]
		[Token(Token = "0x60010AE")]
		internal void <.ctor>b__5_0(FocusEvent e, RuntimePanel p) { }

	}

	[Token(Token = "0x400095C")]
	internal static readonly EventDispatcher s_EventDispatcher; //Field offset: 0x0
	[FieldOffset(Offset = "0x200")]
	[Token(Token = "0x400095D")]
	private readonly PanelSettings m_PanelSettings; //Field offset: 0x200

	[Token(Token = "0x1700031C")]
	public override PanelSettings panelSettings
	{
		[Address(RVA = "0x1C9A428", Offset = "0x1C9A428", Length = "0x8")]
		[Token(Token = "0x60010A6")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1C9AA4C", Offset = "0x1C9AA4C", Length = "0x4C")]
	[Token(Token = "0x60010AB")]
	private static RuntimePanel() { }

	[Address(RVA = "0x1C9A488", Offset = "0x1C9A488", Length = "0x2E8")]
	[Token(Token = "0x60010A8")]
	private RuntimePanel(ScriptableObject ownerObject) { }

	[Address(RVA = "0x1C9A430", Offset = "0x1C9A430", Length = "0x58")]
	[Token(Token = "0x60010A7")]
	public static RuntimePanel Create(ScriptableObject ownerObject) { }

	[Address(RVA = "0x1C9A428", Offset = "0x1C9A428", Length = "0x8")]
	[Token(Token = "0x60010A6")]
	public override PanelSettings get_panelSettings() { }

	[Address(RVA = "0x1C9A9D4", Offset = "0x1C9A9D4", Length = "0x78")]
	[Token(Token = "0x60010AA")]
	private void OnElementFocus(FocusEvent evt) { }

	[Address(RVA = "0x1C9A850", Offset = "0x1C9A850", Length = "0x7C")]
	[Token(Token = "0x60010A9")]
	internal virtual void Update() { }

}

