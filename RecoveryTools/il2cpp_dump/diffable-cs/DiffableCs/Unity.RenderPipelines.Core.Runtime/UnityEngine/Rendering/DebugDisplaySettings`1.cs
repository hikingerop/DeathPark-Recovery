namespace UnityEngine.Rendering;

[Token(Token = "0x2000068")]
public abstract class DebugDisplaySettings : IDebugDisplaySettings
{
	[CompilerGenerated]
	[Token(Token = "0x200006A")]
	private sealed class <>c
	{
		[Token(Token = "0x4000148")]
		public static readonly <>c<T> <>9; //Field offset: 0x0

		[Address(RVA = "0xF672CC", Offset = "0xF672CC", Length = "0xD8")]
		[Token(Token = "0x60004FD")]
		private static <>c() { }

		[Address(RVA = "0xF673A4", Offset = "0xF673A4", Length = "0x8")]
		[Token(Token = "0x60004FE")]
		public <>c() { }

		[Address(RVA = "0xF673AC", Offset = "0xF673AC", Length = "0x144")]
		[Token(Token = "0x60004FF")]
		internal T <.cctor>b__17_0() { }

	}

	[Token(Token = "0x2000069")]
	private class IDebugDisplaySettingsDataComparer : IEqualityComparer<IDebugDisplaySettingsData>
	{

		[Address(RVA = "0xFFB4CC", Offset = "0xFFB4CC", Length = "0x8")]
		[Token(Token = "0x60004FC")]
		public IDebugDisplaySettingsDataComparer() { }

		[Address(RVA = "0xFFB414", Offset = "0xFFB414", Length = "0x84")]
		[Token(Token = "0x60004FA")]
		public override bool Equals(IDebugDisplaySettingsData x, IDebugDisplaySettingsData y) { }

		[Address(RVA = "0xFFB498", Offset = "0xFFB498", Length = "0x34")]
		[Token(Token = "0x60004FB")]
		public override int GetHashCode(IDebugDisplaySettingsData obj) { }

	}

	[Token(Token = "0x4000147")]
	private static readonly Lazy<T> s_Instance; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x4000146")]
	protected readonly HashSet<IDebugDisplaySettingsData> m_Settings; //Field offset: 0x0

	[Token(Token = "0x17000046")]
	public override bool AreAnySettingsActive
	{
		[Address(RVA = "0xFB8988", Offset = "0xFB8988", Length = "0x234")]
		[Token(Token = "0x60004F0")]
		 get { } //Length: 564
	}

	[Token(Token = "0x17000045")]
	public static T Instance
	{
		[Address(RVA = "0xFB882C", Offset = "0xFB882C", Length = "0x15C")]
		[Token(Token = "0x60004EF")]
		 get { } //Length: 348
	}

	[Token(Token = "0x17000048")]
	public override bool IsLightingActive
	{
		[Address(RVA = "0xFB8DF8", Offset = "0xFB8DF8", Length = "0x23C")]
		[Token(Token = "0x60004F2")]
		 get { } //Length: 572
	}

	[Token(Token = "0x17000047")]
	public override bool IsPostProcessingAllowed
	{
		[Address(RVA = "0xFB8BBC", Offset = "0xFB8BBC", Length = "0x23C")]
		[Token(Token = "0x60004F1")]
		 get { } //Length: 572
	}

	[Address(RVA = "0xFB95A0", Offset = "0xFB95A0", Length = "0x1F4")]
	[Token(Token = "0x60004F9")]
	private static DebugDisplaySettings`1() { }

	[Address(RVA = "0xFB94E8", Offset = "0xFB94E8", Length = "0xB8")]
	[Token(Token = "0x60004F8")]
	protected DebugDisplaySettings`1() { }

	[Address(RVA = "0xEEC7B0", Offset = "0xEEC7B0", Length = "0x134")]
	[Token(Token = "0x60004F3")]
	protected TData Add(TData newData) { }

	[Address(RVA = "0xFB9094", Offset = "0xFB9094", Length = "0x1BC")]
	[Token(Token = "0x60004F5")]
	public override void ForEach(Action<IDebugDisplaySettingsData> onExecute) { }

	[Address(RVA = "0xFB8988", Offset = "0xFB8988", Length = "0x234")]
	[Token(Token = "0x60004F0")]
	public override bool get_AreAnySettingsActive() { }

	[Address(RVA = "0xFB882C", Offset = "0xFB882C", Length = "0x15C")]
	[Token(Token = "0x60004EF")]
	public static T get_Instance() { }

	[Address(RVA = "0xFB8DF8", Offset = "0xFB8DF8", Length = "0x23C")]
	[Token(Token = "0x60004F2")]
	public override bool get_IsLightingActive() { }

	[Address(RVA = "0xFB8BBC", Offset = "0xFB8BBC", Length = "0x23C")]
	[Token(Token = "0x60004F1")]
	public override bool get_IsPostProcessingAllowed() { }

	[Address(RVA = "0xFB9250", Offset = "0xFB9250", Length = "0x50")]
	[Token(Token = "0x60004F6")]
	public override void Reset() { }

	[Address(RVA = "0xFB92A0", Offset = "0xFB92A0", Length = "0x248")]
	[Token(Token = "0x60004F7")]
	public override bool TryGetScreenClearColor(ref Color color) { }

	[Address(RVA = "0xFB9034", Offset = "0xFB9034", Length = "0x60")]
	[Token(Token = "0x60004F4")]
	private override IDebugDisplaySettingsData UnityEngine.Rendering.IDebugDisplaySettings.Add(IDebugDisplaySettingsData newData) { }

}

