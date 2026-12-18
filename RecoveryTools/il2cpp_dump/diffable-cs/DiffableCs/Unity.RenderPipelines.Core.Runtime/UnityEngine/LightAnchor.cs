namespace UnityEngine;

[AddComponentMenu("Rendering/Light Anchor")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
[Token(Token = "0x2000009")]
public class LightAnchor : MonoBehaviour
{
	[Token(Token = "0x200000B")]
	private struct Axes
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x4000020")]
		public Vector3 up; //Field offset: 0x0
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4000021")]
		public Vector3 right; //Field offset: 0xC
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000022")]
		public Vector3 forward; //Field offset: 0x18

	}

	[Token(Token = "0x200000A")]
	internal enum UpDirection
	{
		World = 0,
		Local = 1,
	}

	[Token(Token = "0x4000013")]
	private const float k_ArcRadius = 5; //Field offset: 0x0
	[Token(Token = "0x4000014")]
	private const float k_AxisLength = 10; //Field offset: 0x0
	[Token(Token = "0x4000015")]
	internal const float k_MaxDistance = 10000; //Field offset: 0x0
	[FieldOffset(Offset = "0x20")]
	[Min(0)]
	[SerializeField]
	[Token(Token = "0x4000016")]
	private float m_Distance; //Field offset: 0x20
	[FieldOffset(Offset = "0x24")]
	[SerializeField]
	[Token(Token = "0x4000017")]
	private UpDirection m_FrameSpace; //Field offset: 0x24
	[FieldOffset(Offset = "0x28")]
	[SerializeField]
	[Token(Token = "0x4000018")]
	private Transform m_AnchorPositionOverride; //Field offset: 0x28
	[FieldOffset(Offset = "0x30")]
	[SerializeField]
	[Token(Token = "0x4000019")]
	private Vector3 m_AnchorPositionOffset; //Field offset: 0x30
	[FieldOffset(Offset = "0x3C")]
	[SerializeField]
	[Token(Token = "0x400001A")]
	private float m_Yaw; //Field offset: 0x3C
	[FieldOffset(Offset = "0x40")]
	[SerializeField]
	[Token(Token = "0x400001B")]
	private float m_Pitch; //Field offset: 0x40
	[FieldOffset(Offset = "0x44")]
	[SerializeField]
	[Token(Token = "0x400001C")]
	private float m_Roll; //Field offset: 0x44

	[Token(Token = "0x17000006")]
	public Vector3 anchorPosition
	{
		[Address(RVA = "0x18D6EA8", Offset = "0x18D6EA8", Length = "0x10C")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 268
	}

	[Token(Token = "0x17000008")]
	public Vector3 anchorPositionOffset
	{
		[Address(RVA = "0x18D6FC4", Offset = "0x18D6FC4", Length = "0xC")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 12
		[Address(RVA = "0x18D6FD0", Offset = "0x18D6FD0", Length = "0xC")]
		[Token(Token = "0x600001D")]
		 set { } //Length: 12
	}

	[Token(Token = "0x17000007")]
	public Transform anchorPositionOverride
	{
		[Address(RVA = "0x18D6FB4", Offset = "0x18D6FB4", Length = "0x8")]
		[Token(Token = "0x600001A")]
		 get { } //Length: 8
		[Address(RVA = "0x18D6FBC", Offset = "0x18D6FBC", Length = "0x8")]
		[Token(Token = "0x600001B")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000004")]
	public float distance
	{
		[Address(RVA = "0x18D6E6C", Offset = "0x18D6E6C", Length = "0x8")]
		[Token(Token = "0x6000015")]
		 get { } //Length: 8
		[Address(RVA = "0x18D6E74", Offset = "0x18D6E74", Length = "0x24")]
		[Token(Token = "0x6000016")]
		 set { } //Length: 36
	}

	[Token(Token = "0x17000005")]
	public UpDirection frameSpace
	{
		[Address(RVA = "0x18D6E98", Offset = "0x18D6E98", Length = "0x8")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 8
		[Address(RVA = "0x18D6EA0", Offset = "0x18D6EA0", Length = "0x8")]
		[Token(Token = "0x6000018")]
		 set { } //Length: 8
	}

	[Token(Token = "0x17000002")]
	public float pitch
	{
		[Address(RVA = "0x18D6DEC", Offset = "0x18D6DEC", Length = "0x8")]
		[Token(Token = "0x6000011")]
		 get { } //Length: 8
		[Address(RVA = "0x18D6DF4", Offset = "0x18D6DF4", Length = "0x38")]
		[Token(Token = "0x6000012")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000003")]
	public float roll
	{
		[Address(RVA = "0x18D6E2C", Offset = "0x18D6E2C", Length = "0x8")]
		[Token(Token = "0x6000013")]
		 get { } //Length: 8
		[Address(RVA = "0x18D6E34", Offset = "0x18D6E34", Length = "0x38")]
		[Token(Token = "0x6000014")]
		 set { } //Length: 56
	}

	[Token(Token = "0x17000001")]
	public float yaw
	{
		[Address(RVA = "0x18D6D78", Offset = "0x18D6D78", Length = "0x8")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 8
		[Address(RVA = "0x18D6D80", Offset = "0x18D6D80", Length = "0x38")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 56
	}

	[Address(RVA = "0x18D81D8", Offset = "0x18D81D8", Length = "0x8")]
	[Token(Token = "0x6000025")]
	public LightAnchor() { }

	[Address(RVA = "0x18D6EA8", Offset = "0x18D6EA8", Length = "0x10C")]
	[Token(Token = "0x6000019")]
	public Vector3 get_anchorPosition() { }

	[Address(RVA = "0x18D6FC4", Offset = "0x18D6FC4", Length = "0xC")]
	[Token(Token = "0x600001C")]
	public Vector3 get_anchorPositionOffset() { }

	[Address(RVA = "0x18D6FB4", Offset = "0x18D6FB4", Length = "0x8")]
	[Token(Token = "0x600001A")]
	public Transform get_anchorPositionOverride() { }

	[Address(RVA = "0x18D6E6C", Offset = "0x18D6E6C", Length = "0x8")]
	[Token(Token = "0x6000015")]
	public float get_distance() { }

	[Address(RVA = "0x18D6E98", Offset = "0x18D6E98", Length = "0x8")]
	[Token(Token = "0x6000017")]
	public UpDirection get_frameSpace() { }

	[Address(RVA = "0x18D6DEC", Offset = "0x18D6DEC", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public float get_pitch() { }

	[Address(RVA = "0x18D6E2C", Offset = "0x18D6E2C", Length = "0x8")]
	[Token(Token = "0x6000013")]
	public float get_roll() { }

	[Address(RVA = "0x18D6D78", Offset = "0x18D6D78", Length = "0x8")]
	[Token(Token = "0x600000F")]
	public float get_yaw() { }

	[Address(RVA = "0x18D74A8", Offset = "0x18D74A8", Length = "0x820")]
	[Token(Token = "0x6000021")]
	private Axes GetWorldSpaceAxes(Camera camera, Vector3 anchor) { }

	[Address(RVA = "0x18D6DB8", Offset = "0x18D6DB8", Length = "0x34")]
	[Token(Token = "0x600001E")]
	public static float NormalizeAngleDegree(float angle) { }

	[Address(RVA = "0x18D8108", Offset = "0x18D8108", Length = "0xD0")]
	[Token(Token = "0x6000023")]
	private void OnDrawGizmosSelected() { }

	[Address(RVA = "0x18D6FD0", Offset = "0x18D6FD0", Length = "0xC")]
	[Token(Token = "0x600001D")]
	public void set_anchorPositionOffset(Vector3 value) { }

	[Address(RVA = "0x18D6FBC", Offset = "0x18D6FBC", Length = "0x8")]
	[Token(Token = "0x600001B")]
	public void set_anchorPositionOverride(Transform value) { }

	[Address(RVA = "0x18D6E74", Offset = "0x18D6E74", Length = "0x24")]
	[Token(Token = "0x6000016")]
	public void set_distance(float value) { }

	[Address(RVA = "0x18D6EA0", Offset = "0x18D6EA0", Length = "0x8")]
	[Token(Token = "0x6000018")]
	public void set_frameSpace(UpDirection value) { }

	[Address(RVA = "0x18D6DF4", Offset = "0x18D6DF4", Length = "0x38")]
	[Token(Token = "0x6000012")]
	public void set_pitch(float value) { }

	[Address(RVA = "0x18D6E34", Offset = "0x18D6E34", Length = "0x38")]
	[Token(Token = "0x6000014")]
	public void set_roll(float value) { }

	[Address(RVA = "0x18D6D80", Offset = "0x18D6D80", Length = "0x38")]
	[Token(Token = "0x6000010")]
	public void set_yaw(float value) { }

	[Address(RVA = "0x18D6FDC", Offset = "0x18D6FDC", Length = "0x4CC")]
	[Token(Token = "0x600001F")]
	public void SynchronizeOnTransform(Camera camera) { }

	[Address(RVA = "0x18D8008", Offset = "0x18D8008", Length = "0x100")]
	[Token(Token = "0x6000022")]
	private void Update() { }

	[Address(RVA = "0x18D7D30", Offset = "0x18D7D30", Length = "0x2D8")]
	[Token(Token = "0x6000024")]
	private void UpdateTransform(Vector3 up, Vector3 right, Vector3 forward, Vector3 anchor) { }

	[Address(RVA = "0x18D7CC8", Offset = "0x18D7CC8", Length = "0x68")]
	[Token(Token = "0x6000020")]
	public void UpdateTransform(Camera camera, Vector3 anchor) { }

}

