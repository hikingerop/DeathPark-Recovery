namespace UnityEngine.Rendering.PostProcessing;

[AddComponentMenu("Rendering/Post-process Volume", 1001)]
[ExecuteAlways]
[Token(Token = "0x2000079")]
public sealed class PostProcessVolume : MonoBehaviour
{
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000227")]
	public PostProcessProfile sharedProfile; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000228")]
	[Tooltip("Check this box to mark this volume as global. This volume's Profile will be applied to the whole Scene.")]
	public bool isGlobal; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Min(0)]
	[Token(Token = "0x4000229")]
	[Tooltip("The distance (from the attached Collider) to start blending from. A value of 0 means there will be no blending and the Volume overrides will be applied immediatly upon entry to the attached Collider.")]
	public float blendDistance; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Range(0, 1)]
	[Token(Token = "0x400022A")]
	[Tooltip("The total weight of this Volume in the Scene. A value of 0 signifies that it will have no effect, 1 signifies full effect.")]
	public float weight; //Field offset: 0x30
	[FieldOffset(Offset = "0x34")]
	[Token(Token = "0x400022B")]
	[Tooltip("The volume priority in the stack. A higher value means higher priority. Negative values are supported.")]
	public float priority; //Field offset: 0x34
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x400022C")]
	private int m_PreviousLayer; //Field offset: 0x38
	[FieldOffset(Offset = "0x3C")]
	[Token(Token = "0x400022D")]
	private float m_PreviousPriority; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x400022E")]
	private List<Collider> m_TempColliders; //Field offset: 0x40
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400022F")]
	private PostProcessProfile m_InternalProfile; //Field offset: 0x48

	[Token(Token = "0x17000026")]
	internal int previousLayer
	{
		[Address(RVA = "0x17CE5EC", Offset = "0x17CE5EC", Length = "0x8")]
		[Token(Token = "0x60001BD")]
		internal get { } //Length: 8
	}

	[Token(Token = "0x17000024")]
	public PostProcessProfile profile
	{
		[Address(RVA = "0x17CC6BC", Offset = "0x17CC6BC", Length = "0x2C4")]
		[Token(Token = "0x60001B9")]
		 get { } //Length: 708
		[Address(RVA = "0x17CE584", Offset = "0x17CE584", Length = "0x8")]
		[Token(Token = "0x60001BA")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000025")]
	internal PostProcessProfile profileRef
	{
		[Address(RVA = "0x17CC214", Offset = "0x17CC214", Length = "0x78")]
		[Token(Token = "0x60001BB")]
		internal get { } //Length: 120
	}

	[Address(RVA = "0x17CEF68", Offset = "0x17CEF68", Length = "0x10")]
	[Token(Token = "0x60001C2")]
	public PostProcessVolume() { }

	[Address(RVA = "0x17CE5EC", Offset = "0x17CE5EC", Length = "0x8")]
	[Token(Token = "0x60001BD")]
	internal int get_previousLayer() { }

	[Address(RVA = "0x17CC6BC", Offset = "0x17CC6BC", Length = "0x2C4")]
	[Token(Token = "0x60001B9")]
	public PostProcessProfile get_profile() { }

	[Address(RVA = "0x17CC214", Offset = "0x17CC214", Length = "0x78")]
	[Token(Token = "0x60001BB")]
	internal PostProcessProfile get_profileRef() { }

	[Address(RVA = "0x17CE58C", Offset = "0x17CE58C", Length = "0x60")]
	[Token(Token = "0x60001BC")]
	public bool HasInstantiatedProfile() { }

	[Address(RVA = "0x17CE694", Offset = "0x17CE694", Length = "0x20")]
	[Token(Token = "0x60001BF")]
	private void OnDisable() { }

	[Address(RVA = "0x17CE738", Offset = "0x17CE738", Length = "0x830")]
	[Token(Token = "0x60001C1")]
	private void OnDrawGizmos() { }

	[Address(RVA = "0x17CE5F4", Offset = "0x17CE5F4", Length = "0xA0")]
	[Token(Token = "0x60001BE")]
	private void OnEnable() { }

	[Address(RVA = "0x17CE584", Offset = "0x17CE584", Length = "0x8")]
	[Token(Token = "0x60001BA")]
	public void set_profile(PostProcessProfile value) { }

	[Address(RVA = "0x17CE6B4", Offset = "0x17CE6B4", Length = "0x84")]
	[Token(Token = "0x60001C0")]
	private void Update() { }

}

