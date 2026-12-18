namespace UnityEngine.Rendering;

[Token(Token = "0x200015F")]
public class RenderPipelineGraphicsSettingsContainer : ISerializationCallbackReceiver
{
	[FieldOffset(Offset = "0x10")]
	[HideInInspector]
	[SerializeField]
	[Token(Token = "0x40006C5")]
	private RenderPipelineGraphicsSettingsCollection m_RuntimeSettings; //Field offset: 0x10

	[Token(Token = "0x17000141")]
	public List<IRenderPipelineGraphicsSettings> settingsList
	{
		[Address(RVA = "0x192F6D0", Offset = "0x192F6D0", Length = "0x18")]
		[Token(Token = "0x6000AA1")]
		 get { } //Length: 24
	}

	[Address(RVA = "0x192F6F0", Offset = "0x192F6F0", Length = "0x60")]
	[Token(Token = "0x6000AA4")]
	public RenderPipelineGraphicsSettingsContainer() { }

	[Address(RVA = "0x192F6D0", Offset = "0x192F6D0", Length = "0x18")]
	[Token(Token = "0x6000AA1")]
	public List<IRenderPipelineGraphicsSettings> get_settingsList() { }

	[Address(RVA = "0x192F6EC", Offset = "0x192F6EC", Length = "0x4")]
	[Token(Token = "0x6000AA3")]
	public override void OnAfterDeserialize() { }

	[Address(RVA = "0x192F6E8", Offset = "0x192F6E8", Length = "0x4")]
	[Token(Token = "0x6000AA2")]
	public override void OnBeforeSerialize() { }

}

