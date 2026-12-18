namespace UnityEngine.Rendering.LookDev;

[Token(Token = "0x200029D")]
public class StageRuntimeInterface
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x4000C0A")]
	private Func<Boolean, GameObject> m_AddGameObject; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000C0B")]
	private Func<Camera> m_GetCamera; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000C0C")]
	private Func<Light> m_GetSunLight; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000C0D")]
	public object SRPData; //Field offset: 0x28

	[Token(Token = "0x17000231")]
	public Camera camera
	{
		[Address(RVA = "0x198CCCC", Offset = "0x198CCCC", Length = "0x34")]
		[Token(Token = "0x600120D")]
		 get { } //Length: 52
	}

	[Token(Token = "0x17000232")]
	public Light sunLight
	{
		[Address(RVA = "0x198CD00", Offset = "0x198CD00", Length = "0x34")]
		[Token(Token = "0x600120E")]
		 get { } //Length: 52
	}

	[Address(RVA = "0x198CC4C", Offset = "0x198CC4C", Length = "0x3C")]
	[Token(Token = "0x600120B")]
	public StageRuntimeInterface(Func<Boolean, GameObject> AddGameObject, Func<Camera> GetCamera, Func<Light> GetSunLight) { }

	[Address(RVA = "0x198CC88", Offset = "0x198CC88", Length = "0x44")]
	[Token(Token = "0x600120C")]
	public GameObject AddGameObject(bool persistent = false) { }

	[Address(RVA = "0x198CCCC", Offset = "0x198CCCC", Length = "0x34")]
	[Token(Token = "0x600120D")]
	public Camera get_camera() { }

	[Address(RVA = "0x198CD00", Offset = "0x198CD00", Length = "0x34")]
	[Token(Token = "0x600120E")]
	public Light get_sunLight() { }

}

