namespace UnityEngine.Rendering;

[Token(Token = "0x2000160")]
public abstract class RenderPipelineResources : ScriptableObject
{

	[Token(Token = "0x17000142")]
	protected override string packagePath
	{
		[Address(RVA = "0x192F750", Offset = "0x192F750", Length = "0x8")]
		[Token(Token = "0x6000AA5")]
		 get { } //Length: 8
	}

	[Token(Token = "0x17000143")]
	internal string packagePath_Internal
	{
		[Address(RVA = "0x192F758", Offset = "0x192F758", Length = "0xC")]
		[Token(Token = "0x6000AA6")]
		internal get { } //Length: 12
	}

	[Address(RVA = "0x192F764", Offset = "0x192F764", Length = "0x8")]
	[Token(Token = "0x6000AA7")]
	protected RenderPipelineResources() { }

	[Address(RVA = "0x192F750", Offset = "0x192F750", Length = "0x8")]
	[Token(Token = "0x6000AA5")]
	protected override string get_packagePath() { }

	[Address(RVA = "0x192F758", Offset = "0x192F758", Length = "0xC")]
	[Token(Token = "0x6000AA6")]
	internal string get_packagePath_Internal() { }

}

