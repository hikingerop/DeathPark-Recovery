namespace UnityEngine;

[NativeHeader("Modules/Physics/SphereCollider.h")]
[RequireComponent(typeof(Transform))]
[Token(Token = "0x2000019")]
public class SphereCollider : Collider
{

	[Token(Token = "0x17000029")]
	public Vector3 center
	{
		[Address(RVA = "0x1AACA8C", Offset = "0x1AACA8C", Length = "0x98")]
		[Token(Token = "0x6000093")]
		 get { } //Length: 152
	}

	[Token(Token = "0x1700002A")]
	public float radius
	{
		[Address(RVA = "0x1AACB68", Offset = "0x1AACB68", Length = "0x78")]
		[Token(Token = "0x6000094")]
		 get { } //Length: 120
		[Address(RVA = "0x1AACC1C", Offset = "0x1AACC1C", Length = "0x88")]
		[Token(Token = "0x6000095")]
		 set { } //Length: 136
	}

	[Address(RVA = "0x1AACCF0", Offset = "0x1AACCF0", Length = "0x8")]
	[Token(Token = "0x6000096")]
	public SphereCollider() { }

	[Address(RVA = "0x1AACA8C", Offset = "0x1AACA8C", Length = "0x98")]
	[Token(Token = "0x6000093")]
	public Vector3 get_center() { }

	[Address(RVA = "0x1AACB24", Offset = "0x1AACB24", Length = "0x44")]
	[Token(Token = "0x6000097")]
	private static void get_center_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1AACB68", Offset = "0x1AACB68", Length = "0x78")]
	[Token(Token = "0x6000094")]
	public float get_radius() { }

	[Address(RVA = "0x1AACBE0", Offset = "0x1AACBE0", Length = "0x3C")]
	[Token(Token = "0x6000098")]
	private static float get_radius_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AACC1C", Offset = "0x1AACC1C", Length = "0x88")]
	[Token(Token = "0x6000095")]
	public void set_radius(float value) { }

	[Address(RVA = "0x1AACCA4", Offset = "0x1AACCA4", Length = "0x4C")]
	[Token(Token = "0x6000099")]
	private static void set_radius_Injected(IntPtr _unity_self, float value) { }

}

