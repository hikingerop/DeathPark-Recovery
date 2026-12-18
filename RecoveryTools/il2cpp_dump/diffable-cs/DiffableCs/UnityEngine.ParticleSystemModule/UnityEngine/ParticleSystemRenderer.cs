namespace UnityEngine;

[NativeHeader("Modules/ParticleSystem/ScriptBindings/ParticleSystemRendererScriptBindings.h")]
[NativeHeader("ParticleSystemScriptingClasses.h")]
[NativeHeader("Modules/ParticleSystem/ParticleSystemRenderer.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x200000E")]
public sealed class ParticleSystemRenderer : Renderer
{

	[Address(RVA = "0x1AA5BB4", Offset = "0x1AA5BB4", Length = "0xB0")]
	[FreeFunction(Name = "ParticleSystemRendererScriptBindings::GetMeshes", HasExplicitThis = True)]
	[RequiredByNativeCode]
	[Token(Token = "0x600003A")]
	public int GetMeshes(out Mesh[] meshes) { }

	[Address(RVA = "0x1AA5C64", Offset = "0x1AA5C64", Length = "0x44")]
	[Token(Token = "0x600003B")]
	private static int GetMeshes_Injected(IntPtr _unity_self, out Mesh[] meshes) { }

}

