namespace UnityEngine.Rendering;

[Token(Token = "0x2000162")]
public interface IDefaultVolumeProfileSettings : IRenderPipelineGraphicsSettings
{

	[Token(Token = "0x17000145")]
	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.isAvailableInPlayerBuild
	{
		[Address(RVA = "0x192F76C", Offset = "0x192F76C", Length = "0x8")]
		[Token(Token = "0x6000AAA")]
		private get { } //Length: 8
	}

	[Token(Token = "0x17000146")]
	public VolumeProfile volumeProfile
	{
		[Token(Token = "0x6000AAB")]
		 get { } //Length: 0
		[Token(Token = "0x6000AAC")]
		 set { } //Length: 0
	}

	[Token(Token = "0x6000AAB")]
	public VolumeProfile get_volumeProfile() { }

	[Token(Token = "0x6000AAC")]
	public void set_volumeProfile(VolumeProfile value) { }

	[Address(RVA = "0x192F76C", Offset = "0x192F76C", Length = "0x8")]
	[Token(Token = "0x6000AAA")]
	private bool UnityEngine.Rendering.IRenderPipelineGraphicsSettings.get_isAvailableInPlayerBuild() { }

}

