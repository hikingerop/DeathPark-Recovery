namespace UnityEngine.Rendering;

[Token(Token = "0x2000161")]
public interface IDefaultVolumeProfileAsset : IRenderPipelineGraphicsSettings
{

	[Token(Token = "0x17000144")]
	public VolumeProfile defaultVolumeProfile
	{
		[Token(Token = "0x6000AA8")]
		 get { } //Length: 0
		[Token(Token = "0x6000AA9")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000AA8")]
	public VolumeProfile get_defaultVolumeProfile() { }

	[Token(Token = "0x6000AA9")]
	public void set_defaultVolumeProfile(VolumeProfile value) { }

}

