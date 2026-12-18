namespace UnityEngine.Rendering;

[MovedFrom("UnityEngine.Experimental.Rendering")]
[NativeHeader("Runtime/Graphics/ShaderScriptBindings.h")]
[NativeHeader("Runtime/Shaders/RayTracing/RayTracingAccelerationStructure.h")]
[NativeHeader("Runtime/Shaders/RayTracing/RayTracingShader.h")]
[Token(Token = "0x2000368")]
internal class RayTracingShaderHelpURLAttribute : HelpURLAttribute
{

	[Token(Token = "0x170002E1")]
	public virtual string URL
	{
		[Address(RVA = "0x1A6CCC0", Offset = "0x1A6CCC0", Length = "0xC4")]
		[Token(Token = "0x60012A2")]
		 get { } //Length: 196
	}

	[Address(RVA = "0x1A6CCB4", Offset = "0x1A6CCB4", Length = "0xC")]
	[Token(Token = "0x60012A1")]
	public RayTracingShaderHelpURLAttribute() { }

	[Address(RVA = "0x1A6CCC0", Offset = "0x1A6CCC0", Length = "0xC4")]
	[Token(Token = "0x60012A2")]
	public virtual string get_URL() { }

}

