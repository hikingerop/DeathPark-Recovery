namespace UnityEngine.Rendering;

[Token(Token = "0x20002F4")]
public interface IRenderPipelineGraphicsSettings
{

	[Token(Token = "0x17000287")]
	public bool isAvailableInPlayerBuild
	{
		[Address(RVA = "0x1A4F414", Offset = "0x1A4F414", Length = "0x8")]
		[Token(Token = "0x6000F18")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000286")]
	public int version
	{
		[Token(Token = "0x6000F17")]
		 get { } //Length: 0
	}

	[Address(RVA = "0x1A4F414", Offset = "0x1A4F414", Length = "0x8")]
	[Token(Token = "0x6000F18")]
	public bool get_isAvailableInPlayerBuild() { }

	[Token(Token = "0x6000F17")]
	public int get_version() { }

}

