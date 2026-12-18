namespace UnityEngine.Rendering;

[Extension]
[Token(Token = "0x20002FE")]
public static class RenderPipelineGraphicsSettingsExtensions
{

	[Address(RVA = "0xF4F068", Offset = "0xF4F068", Length = "0x48")]
	[Extension]
	[Token(Token = "0x6000F28")]
	public static void SetValueAndNotify(IRenderPipelineGraphicsSettings settings, ref T currentPropertyValue, T newValue, string propertyName = null) { }

}

