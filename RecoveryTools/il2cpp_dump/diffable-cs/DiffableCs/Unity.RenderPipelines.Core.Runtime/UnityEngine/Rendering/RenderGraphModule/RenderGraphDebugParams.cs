namespace UnityEngine.Rendering.RenderGraphModule;

[Token(Token = "0x200021F")]
internal class RenderGraphDebugParams : IDebugDisplaySettingsQuery
{
	[Token(Token = "0x2000220")]
	private static class Strings
	{
		[Token(Token = "0x4000988")]
		public static readonly NameAndTooltip ClearRenderTargetsAtCreation; //Field offset: 0x0
		[Token(Token = "0x4000989")]
		public static readonly NameAndTooltip ClearRenderTargetsAtFree; //Field offset: 0x10
		[Token(Token = "0x400098A")]
		public static readonly NameAndTooltip DisablePassCulling; //Field offset: 0x20
		[Token(Token = "0x400098B")]
		public static readonly NameAndTooltip ImmediateMode; //Field offset: 0x30
		[Token(Token = "0x400098C")]
		public static readonly NameAndTooltip EnableLogging; //Field offset: 0x40
		[Token(Token = "0x400098D")]
		public static readonly NameAndTooltip LogFrameInformation; //Field offset: 0x50
		[Token(Token = "0x400098E")]
		public static readonly NameAndTooltip LogResources; //Field offset: 0x60
		[Token(Token = "0x400098F")]
		public static readonly NameAndTooltip EnableNativeCompiler; //Field offset: 0x70

		[Address(RVA = "0x195D630", Offset = "0x195D630", Length = "0x25C")]
		[Token(Token = "0x6000ED2")]
		private static Strings() { }

	}

	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400097F")]
	private Widget[] m_DebugItems; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000980")]
	private Panel m_DebugPanel; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000981")]
	public bool clearRenderTargetsAtCreation; //Field offset: 0x20
	[FieldOffset(Offset = "0x21")]
	[Token(Token = "0x4000982")]
	public bool clearRenderTargetsAtRelease; //Field offset: 0x21
	[FieldOffset(Offset = "0x22")]
	[Token(Token = "0x4000983")]
	public bool disablePassCulling; //Field offset: 0x22
	[FieldOffset(Offset = "0x23")]
	[Token(Token = "0x4000984")]
	public bool immediateMode; //Field offset: 0x23
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000985")]
	public bool enableLogging; //Field offset: 0x24
	[FieldOffset(Offset = "0x25")]
	[Token(Token = "0x4000986")]
	public bool logFrameInformation; //Field offset: 0x25
	[FieldOffset(Offset = "0x26")]
	[Token(Token = "0x4000987")]
	public bool logResources; //Field offset: 0x26

	[Token(Token = "0x170001EF")]
	public override bool AreAnySettingsActive
	{
		[Address(RVA = "0x195D488", Offset = "0x195D488", Length = "0x38")]
		[Token(Token = "0x6000EC3")]
		 get { } //Length: 56
	}

	[Address(RVA = "0x195D4C0", Offset = "0x195D4C0", Length = "0x8")]
	[Token(Token = "0x6000EC4")]
	public RenderGraphDebugParams() { }

	[Address(RVA = "0x195D4C8", Offset = "0x195D4C8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EC5")]
	private bool <GetWidgetList>b__11_0() { }

	[Address(RVA = "0x195D4D0", Offset = "0x195D4D0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EC6")]
	private void <GetWidgetList>b__11_1(bool value) { }

	[Address(RVA = "0x195D528", Offset = "0x195D528", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECF")]
	private void <GetWidgetList>b__11_10(bool value) { }

	[Address(RVA = "0x195D530", Offset = "0x195D530", Length = "0x80")]
	[CompilerGenerated]
	[Token(Token = "0x6000ED0")]
	private void <GetWidgetList>b__11_11() { }

	[Address(RVA = "0x195D5B0", Offset = "0x195D5B0", Length = "0x80")]
	[CompilerGenerated]
	[Token(Token = "0x6000ED1")]
	private void <GetWidgetList>b__11_12() { }

	[Address(RVA = "0x195D4D8", Offset = "0x195D4D8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EC7")]
	private bool <GetWidgetList>b__11_2() { }

	[Address(RVA = "0x195D4E0", Offset = "0x195D4E0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EC8")]
	private void <GetWidgetList>b__11_3(bool value) { }

	[Address(RVA = "0x195D4E8", Offset = "0x195D4E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000EC9")]
	private bool <GetWidgetList>b__11_4() { }

	[Address(RVA = "0x195D4F0", Offset = "0x195D4F0", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECA")]
	private void <GetWidgetList>b__11_5(bool value) { }

	[Address(RVA = "0x195D4F8", Offset = "0x195D4F8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECB")]
	private bool <GetWidgetList>b__11_6() { }

	[Address(RVA = "0x195D500", Offset = "0x195D500", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECC")]
	private void <GetWidgetList>b__11_7(bool value) { }

	[Address(RVA = "0x195D508", Offset = "0x195D508", Length = "0x18")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECD")]
	private bool <GetWidgetList>b__11_8() { }

	[Address(RVA = "0x195D520", Offset = "0x195D520", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000ECE")]
	private bool <GetWidgetList>b__11_9() { }

	[Address(RVA = "0x195D488", Offset = "0x195D488", Length = "0x38")]
	[Token(Token = "0x6000EC3")]
	public override bool get_AreAnySettingsActive() { }

	[Address(RVA = "0x195CB9C", Offset = "0x195CB9C", Length = "0x698")]
	[Token(Token = "0x6000EBF")]
	internal List<Widget> GetWidgetList(string name) { }

	[Address(RVA = "0x195D234", Offset = "0x195D234", Length = "0xD8")]
	[Token(Token = "0x6000EC0")]
	private bool IsImmediateModeSupported() { }

	[Address(RVA = "0x195D30C", Offset = "0x195D30C", Length = "0x118")]
	[Token(Token = "0x6000EC1")]
	public void RegisterDebug(string name, Panel debugPanel = null) { }

	[Address(RVA = "0x195CB90", Offset = "0x195CB90", Length = "0xC")]
	[Token(Token = "0x6000EBE")]
	internal void Reset() { }

	[Address(RVA = "0x195D424", Offset = "0x195D424", Length = "0x64")]
	[Token(Token = "0x6000EC2")]
	public void UnRegisterDebug(string name) { }

}

