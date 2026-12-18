namespace UnityEngine;

[NativeHeader("Modules/Physics/CharacterController.h")]
[Token(Token = "0x2000009")]
public class CharacterController : Collider
{

	[Token(Token = "0x17000009")]
	public Vector3 center
	{
		[Address(RVA = "0x1AA862C", Offset = "0x1AA862C", Length = "0x90")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 144
	}

	[Token(Token = "0x17000008")]
	public float height
	{
		[Address(RVA = "0x1AA8558", Offset = "0x1AA8558", Length = "0x88")]
		[Token(Token = "0x600000F")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000007")]
	public float radius
	{
		[Address(RVA = "0x1AA8484", Offset = "0x1AA8484", Length = "0x88")]
		[Token(Token = "0x600000E")]
		 set { } //Length: 136
	}

	[Token(Token = "0x17000006")]
	public Vector3 velocity
	{
		[Address(RVA = "0x1AA83A8", Offset = "0x1AA83A8", Length = "0x98")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 152
	}

	[Address(RVA = "0x1AA8700", Offset = "0x1AA8700", Length = "0x8")]
	[Token(Token = "0x6000011")]
	public CharacterController() { }

	[Address(RVA = "0x1AA83A8", Offset = "0x1AA83A8", Length = "0x98")]
	[Token(Token = "0x600000D")]
	public Vector3 get_velocity() { }

	[Address(RVA = "0x1AA8440", Offset = "0x1AA8440", Length = "0x44")]
	[Token(Token = "0x6000013")]
	private static void get_velocity_Injected(IntPtr _unity_self, out Vector3 ret) { }

	[Address(RVA = "0x1AA82D4", Offset = "0x1AA82D4", Length = "0x90")]
	[Token(Token = "0x600000C")]
	public CollisionFlags Move(Vector3 motion) { }

	[Address(RVA = "0x1AA8364", Offset = "0x1AA8364", Length = "0x44")]
	[Token(Token = "0x6000012")]
	private static CollisionFlags Move_Injected(IntPtr _unity_self, in Vector3 motion) { }

	[Address(RVA = "0x1AA862C", Offset = "0x1AA862C", Length = "0x90")]
	[Token(Token = "0x6000010")]
	public void set_center(Vector3 value) { }

	[Address(RVA = "0x1AA86BC", Offset = "0x1AA86BC", Length = "0x44")]
	[Token(Token = "0x6000016")]
	private static void set_center_Injected(IntPtr _unity_self, in Vector3 value) { }

	[Address(RVA = "0x1AA8558", Offset = "0x1AA8558", Length = "0x88")]
	[Token(Token = "0x600000F")]
	public void set_height(float value) { }

	[Address(RVA = "0x1AA85E0", Offset = "0x1AA85E0", Length = "0x4C")]
	[Token(Token = "0x6000015")]
	private static void set_height_Injected(IntPtr _unity_self, float value) { }

	[Address(RVA = "0x1AA8484", Offset = "0x1AA8484", Length = "0x88")]
	[Token(Token = "0x600000E")]
	public void set_radius(float value) { }

	[Address(RVA = "0x1AA850C", Offset = "0x1AA850C", Length = "0x4C")]
	[Token(Token = "0x6000014")]
	private static void set_radius_Injected(IntPtr _unity_self, float value) { }

}

