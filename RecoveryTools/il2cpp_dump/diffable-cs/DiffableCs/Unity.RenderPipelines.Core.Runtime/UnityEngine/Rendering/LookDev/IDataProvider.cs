namespace UnityEngine.Rendering.LookDev;

[Token(Token = "0x200029B")]
public interface IDataProvider
{

	[Token(Token = "0x17000230")]
	public IEnumerable<String> supportedDebugModes
	{
		[Token(Token = "0x6001205")]
		 get { } //Length: 0
	}

	[Token(Token = "0x600120A")]
	public void Cleanup(StageRuntimeInterface SRI) { }

	[Token(Token = "0x6001203")]
	public void FirstInitScene(StageRuntimeInterface stage) { }

	[Token(Token = "0x6001205")]
	public IEnumerable<String> get_supportedDebugModes() { }

	[Token(Token = "0x6001207")]
	public void GetShadowMask(ref RenderTexture output, StageRuntimeInterface stage) { }

	[Token(Token = "0x6001208")]
	public void OnBeginRendering(StageRuntimeInterface stage) { }

	[Token(Token = "0x6001209")]
	public void OnEndRendering(StageRuntimeInterface stage) { }

	[Token(Token = "0x6001206")]
	public void UpdateDebugMode(int debugIndex) { }

	[Token(Token = "0x6001204")]
	public void UpdateSky(Camera camera, Sky sky, StageRuntimeInterface stage) { }

}

