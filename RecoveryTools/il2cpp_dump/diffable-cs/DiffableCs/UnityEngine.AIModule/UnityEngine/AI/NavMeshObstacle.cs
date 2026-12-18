namespace UnityEngine.AI;

[HelpURL("https://docs.unity3d.com/Packages/com.unity.ai.navigation@2.0/manual/NavMeshObstacle.html")]
[MovedFrom("UnityEngine")]
[NativeHeader("Modules/AI/Components/NavMeshObstacle.bindings.h")]
[Token(Token = "0x2000004")]
public sealed class NavMeshObstacle : Behaviour
{

	[Token(Token = "0x17000005")]
	public bool carving
	{
		[Address(RVA = "0x19CC3D0", Offset = "0x19CC3D0", Length = "0x80")]
		[Token(Token = "0x600001C")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x19CC494", Offset = "0x19CC494", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public NavMeshObstacle() { }

	[Address(RVA = "0x19CC3D0", Offset = "0x19CC3D0", Length = "0x80")]
	[Token(Token = "0x600001C")]
	public void set_carving(bool value) { }

	[Address(RVA = "0x19CC450", Offset = "0x19CC450", Length = "0x44")]
	[Token(Token = "0x600001E")]
	private static void set_carving_Injected(IntPtr _unity_self, bool value) { }

}

