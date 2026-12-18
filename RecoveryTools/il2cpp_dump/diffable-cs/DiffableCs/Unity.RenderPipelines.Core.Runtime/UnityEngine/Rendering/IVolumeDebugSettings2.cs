namespace UnityEngine.Rendering;

[Obsolete("This variant is obsolete and kept only for not breaking user code. Use IVolumeDebugSettings instead. #from(23.2) (UnityUpgradable) -> IVolumeDebugSettings", False)]
[Token(Token = "0x20000D1")]
public interface IVolumeDebugSettings2 : IVolumeDebugSettings
{

	[Obsolete("This property is obsolete and kept only for not breaking user code. VolumeDebugSettings will use current pipeline when it needs to gather volume component types and paths. #from(23.2)", False)]
	[Token(Token = "0x170000AC")]
	public Type targetRenderPipeline
	{
		[Token(Token = "0x60006F1")]
		 get { } //Length: 0
	}

	[Obsolete("This property is obsolete and kept only for not breaking user code. VolumeDebugSettings will use current pipeline when it needs to gather volume component types and paths. #from(23.2)", False)]
	[Token(Token = "0x170000AD")]
	public List<ValueTuple`2<String, Type>> volumeComponentsPathAndType
	{
		[Token(Token = "0x60006F2")]
		 get { } //Length: 0
	}

	[Token(Token = "0x60006F1")]
	public Type get_targetRenderPipeline() { }

	[Token(Token = "0x60006F2")]
	public List<ValueTuple`2<String, Type>> get_volumeComponentsPathAndType() { }

}

