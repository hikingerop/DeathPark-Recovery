namespace UnityEngine.Rendering;

[Token(Token = "0x2000325")]
public abstract class RenderPipelineGlobalSettings : ScriptableObject, ISerializationCallbackReceiver
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000989")]
	private readonly Dictionary<Type, Int32> <settingsMap>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170002BD")]
	protected override List<IRenderPipelineGraphicsSettings> settingsList
	{
		[Address(RVA = "0x1A64FD8", Offset = "0x1A64FD8", Length = "0x210")]
		[Token(Token = "0x60011C1")]
		 get { } //Length: 528
	}

	[Token(Token = "0x170002BE")]
	private Dictionary<Type, Int32> settingsMap
	{
		[Address(RVA = "0x1A651E8", Offset = "0x1A651E8", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x60011C2")]
		private get { } //Length: 8
	}

	[Address(RVA = "0x1A65490", Offset = "0x1A65490", Length = "0x7C")]
	[Token(Token = "0x60011CA")]
	protected RenderPipelineGlobalSettings() { }

	[Address(RVA = "0x1A65410", Offset = "0x1A65410", Length = "0x78")]
	[Token(Token = "0x60011C7")]
	protected private bool Contains(Type type) { }

	[Address(RVA = "0x1A64FD8", Offset = "0x1A64FD8", Length = "0x210")]
	[Token(Token = "0x60011C1")]
	protected override List<IRenderPipelineGraphicsSettings> get_settingsList() { }

	[Address(RVA = "0x1A651E8", Offset = "0x1A651E8", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x60011C2")]
	private Dictionary<Type, Int32> get_settingsMap() { }

	[Address(RVA = "0xF4EDD8", Offset = "0xF4EDD8", Length = "0x16C")]
	[Token(Token = "0x60011C6")]
	protected private bool GetSettingsImplementingInterface(out List<TSettingsInterfaceType>& settings) { }

	[Address(RVA = "0x1A6548C", Offset = "0x1A6548C", Length = "0x4")]
	[Token(Token = "0x60011C9")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x1A65488", Offset = "0x1A65488", Length = "0x4")]
	[Token(Token = "0x60011C8")]
	public override void OnBeforeSerialize() { }

	[Address(RVA = "0x1A651F0", Offset = "0x1A651F0", Length = "0x13C")]
	[Token(Token = "0x60011C3")]
	private void RecreateSettingsMap() { }

	[Address(RVA = "0x1A6532C", Offset = "0x1A6532C", Length = "0xE4")]
	[Token(Token = "0x60011C4")]
	protected private bool TryGet(Type type, out IRenderPipelineGraphicsSettings settings) { }

	[Address(RVA = "0xF4EF44", Offset = "0xF4EF44", Length = "0x124")]
	[Token(Token = "0x60011C5")]
	protected private bool TryGetFirstSettingsImplementingInterface(out TSettingsInterfaceType settings) { }

}

