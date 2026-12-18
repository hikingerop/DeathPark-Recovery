namespace UnityEngine.Rendering;

[AddComponentMenu("Miscellaneous/Volume")]
[ExecuteAlways]
[Token(Token = "0x20001E3")]
public class Volume : MonoBehaviour, IVolume
{
	[FieldOffset(Offset = "0x20")]
	[FormerlySerializedAs("isGlobal")]
	[SerializeField]
	[Token(Token = "0x4000933")]
	private bool m_IsGlobal; //Field offset: 0x20
	[Delayed]
	[FieldOffset(Offset = "0x24")]
	[Token(Token = "0x4000934")]
	public float priority; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000935")]
	public float blendDistance; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Range(0, 1)]
	[Token(Token = "0x4000936")]
	public float weight; //Field offset: 0x2C
	[FieldOffset(Offset = "0x30")]
	[Token(Token = "0x4000937")]
	public VolumeProfile sharedProfile; //Field offset: 0x30
	[FieldOffset(Offset = "0x38")]
	[Token(Token = "0x4000938")]
	internal List<Collider> m_Colliders; //Field offset: 0x38
	[FieldOffset(Offset = "0x40")]
	[Token(Token = "0x4000939")]
	private int m_PreviousLayer; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[Token(Token = "0x400093A")]
	private float m_PreviousPriority; //Field offset: 0x44
	[FieldOffset(Offset = "0x48")]
	[Token(Token = "0x400093B")]
	private VolumeProfile m_InternalProfile; //Field offset: 0x48

	[Token(Token = "0x170001C9")]
	public override List<Collider> colliders
	{
		[Address(RVA = "0x1956C28", Offset = "0x1956C28", Length = "0x8")]
		[Token(Token = "0x6000DE0")]
		 get { } //Length: 8
	}

	[Token(Token = "0x170001C7")]
	public override bool isGlobal
	{
		[Address(RVA = "0x1956924", Offset = "0x1956924", Length = "0x8")]
		[Token(Token = "0x6000DDC")]
		 get { } //Length: 8
		[Address(RVA = "0x195692C", Offset = "0x195692C", Length = "0x8")]
		[Token(Token = "0x6000DDD")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001C8")]
	public VolumeProfile profile
	{
		[Address(RVA = "0x1956934", Offset = "0x1956934", Length = "0x2EC")]
		[Token(Token = "0x6000DDE")]
		 get { } //Length: 748
		[Address(RVA = "0x1956C20", Offset = "0x1956C20", Length = "0x8")]
		[Token(Token = "0x6000DDF")]
		 set { } //Length: 8
	}

	[Token(Token = "0x170001CA")]
	internal VolumeProfile profileRef
	{
		[Address(RVA = "0x1956C30", Offset = "0x1956C30", Length = "0x78")]
		[Token(Token = "0x6000DE1")]
		internal get { } //Length: 120
	}

	[Address(RVA = "0x1956FDC", Offset = "0x1956FDC", Length = "0x8C")]
	[Token(Token = "0x6000DE9")]
	public Volume() { }

	[Address(RVA = "0x1956C28", Offset = "0x1956C28", Length = "0x8")]
	[Token(Token = "0x6000DE0")]
	public override List<Collider> get_colliders() { }

	[Address(RVA = "0x1956924", Offset = "0x1956924", Length = "0x8")]
	[Token(Token = "0x6000DDC")]
	public override bool get_isGlobal() { }

	[Address(RVA = "0x1956934", Offset = "0x1956934", Length = "0x2EC")]
	[Token(Token = "0x6000DDE")]
	public VolumeProfile get_profile() { }

	[Address(RVA = "0x1956C30", Offset = "0x1956C30", Length = "0x78")]
	[Token(Token = "0x6000DE1")]
	internal VolumeProfile get_profileRef() { }

	[Address(RVA = "0x1956CA8", Offset = "0x1956CA8", Length = "0x60")]
	[Token(Token = "0x6000DE2")]
	public bool HasInstantiatedProfile() { }

	[Address(RVA = "0x1956DB4", Offset = "0x1956DB4", Length = "0x68")]
	[Token(Token = "0x6000DE4")]
	private void OnDisable() { }

	[Address(RVA = "0x1956D08", Offset = "0x1956D08", Length = "0xAC")]
	[Token(Token = "0x6000DE3")]
	private void OnEnable() { }

	[Address(RVA = "0x1956FC8", Offset = "0x1956FC8", Length = "0x14")]
	[Token(Token = "0x6000DE8")]
	private void OnValidate() { }

	[Address(RVA = "0x195692C", Offset = "0x195692C", Length = "0x8")]
	[Token(Token = "0x6000DDD")]
	public override void set_isGlobal(bool value) { }

	[Address(RVA = "0x1956C20", Offset = "0x1956C20", Length = "0x8")]
	[Token(Token = "0x6000DDF")]
	public void set_profile(VolumeProfile value) { }

	[Address(RVA = "0x1956E1C", Offset = "0x1956E1C", Length = "0x18")]
	[Token(Token = "0x6000DE5")]
	private void Update() { }

	[Address(RVA = "0x1956E34", Offset = "0x1956E34", Length = "0xA0")]
	[Token(Token = "0x6000DE6")]
	internal void UpdateLayer() { }

	[Address(RVA = "0x1956ED4", Offset = "0x1956ED4", Length = "0xF4")]
	[Token(Token = "0x6000DE7")]
	internal void UpdatePriority() { }

}

