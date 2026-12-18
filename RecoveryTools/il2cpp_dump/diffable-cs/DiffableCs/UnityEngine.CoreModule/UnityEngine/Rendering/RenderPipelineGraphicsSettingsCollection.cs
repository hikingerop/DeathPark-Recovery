namespace UnityEngine.Rendering;

[Token(Token = "0x20002FD")]
public class RenderPipelineGraphicsSettingsCollection
{
	[FieldOffset(Offset = "0x10")]
	[SerializeReference]
	[Token(Token = "0x40008AA")]
	private List<IRenderPipelineGraphicsSettings> m_List; //Field offset: 0x10

	[Token(Token = "0x1700028B")]
	public List<IRenderPipelineGraphicsSettings> settingsList
	{
		[Address(RVA = "0x1A4F724", Offset = "0x1A4F724", Length = "0x8")]
		[Token(Token = "0x6000F26")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1A4F72C", Offset = "0x1A4F72C", Length = "0x7C")]
	[Token(Token = "0x6000F27")]
	public RenderPipelineGraphicsSettingsCollection() { }

	[Address(RVA = "0x1A4F724", Offset = "0x1A4F724", Length = "0x8")]
	[Token(Token = "0x6000F26")]
	public List<IRenderPipelineGraphicsSettings> get_settingsList() { }

}

