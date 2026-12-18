namespace UnityEngine.Rendering;

[Token(Token = "0x20000E9")]
public interface IProbeVolumeEnabledRenderPipeline
{

	[Token(Token = "0x170000DC")]
	public ProbeVolumeSHBands maxSHBands
	{
		[Token(Token = "0x60007AD")]
		 get { } //Length: 0
	}

	[Obsolete("This field is no longer necessary")]
	[Token(Token = "0x170000DD")]
	public ProbeVolumeSceneData probeVolumeSceneData
	{
		[Token(Token = "0x60007AE")]
		 get { } //Length: 0
	}

	[Token(Token = "0x170000DB")]
	public bool supportProbeVolume
	{
		[Token(Token = "0x60007AC")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60007AD")]
	public ProbeVolumeSHBands get_maxSHBands() { }

	[Token(Token = "0x60007AE")]
	public ProbeVolumeSceneData get_probeVolumeSceneData() { }

	[Token(Token = "0x60007AC")]
	public bool get_supportProbeVolume() { }

}

