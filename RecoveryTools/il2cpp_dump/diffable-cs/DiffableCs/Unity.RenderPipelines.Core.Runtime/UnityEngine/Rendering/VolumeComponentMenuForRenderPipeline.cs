namespace UnityEngine.Rendering;

[Obsolete("VolumeComponentMenuForRenderPipelineAttribute is deprecated. Use VolumeComponentMenu with SupportedOnCurrentPipeline instead. #from(2023.1)", False)]
[Token(Token = "0x20001E6")]
public class VolumeComponentMenuForRenderPipeline : VolumeComponentMenu
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000941")]
	private readonly Type[] <pipelineTypes>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x170001CC")]
	public Type[] pipelineTypes
	{
		[Address(RVA = "0x1958208", Offset = "0x1958208", Length = "0x8")]
		[CompilerGenerated]
		[Token(Token = "0x6000DF4")]
		 get { } //Length: 8
	}

	[Address(RVA = "0x1958210", Offset = "0x1958210", Length = "0x1C4")]
	[Token(Token = "0x6000DF5")]
	public VolumeComponentMenuForRenderPipeline(string menu, Type[] pipelineTypes) { }

	[Address(RVA = "0x1958208", Offset = "0x1958208", Length = "0x8")]
	[CompilerGenerated]
	[Token(Token = "0x6000DF4")]
	public Type[] get_pipelineTypes() { }

}

