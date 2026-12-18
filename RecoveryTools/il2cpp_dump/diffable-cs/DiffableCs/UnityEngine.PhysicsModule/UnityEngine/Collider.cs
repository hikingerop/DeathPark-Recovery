namespace UnityEngine;

[NativeHeader("Modules/Physics/Collider.h")]
[Token(Token = "0x200000A")]
public class Collider : Component
{

	[Token(Token = "0x1700000B")]
	public Rigidbody attachedRigidbody
	{
		[Address(RVA = "0x1AA8880", Offset = "0x1AA8880", Length = "0x94")]
		[NativeMethod("GetRigidbody")]
		[Token(Token = "0x6000019")]
		 get { } //Length: 148
	}

	[Token(Token = "0x1700000D")]
	public Bounds bounds
	{
		[Address(RVA = "0x1AA8B0C", Offset = "0x1AA8B0C", Length = "0xA4")]
		[Token(Token = "0x600001C")]
		 get { } //Length: 164
	}

	[Token(Token = "0x1700000A")]
	public bool enabled
	{
		[Address(RVA = "0x1AA8708", Offset = "0x1AA8708", Length = "0x78")]
		[Token(Token = "0x6000017")]
		 get { } //Length: 120
		[Address(RVA = "0x1AA87BC", Offset = "0x1AA87BC", Length = "0x80")]
		[Token(Token = "0x6000018")]
		 set { } //Length: 128
	}

	[Token(Token = "0x1700000C")]
	public bool isTrigger
	{
		[Address(RVA = "0x1AA8950", Offset = "0x1AA8950", Length = "0x80")]
		[Token(Token = "0x600001A")]
		 set { } //Length: 128
	}

	[Address(RVA = "0x1AA82B8", Offset = "0x1AA82B8", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public Collider() { }

	[Address(RVA = "0x1AA8A14", Offset = "0x1AA8A14", Length = "0xA4")]
	[Token(Token = "0x600001B")]
	public Vector3 ClosestPoint(Vector3 position) { }

	[Address(RVA = "0x1AA8AB8", Offset = "0x1AA8AB8", Length = "0x54")]
	[Token(Token = "0x6000022")]
	private static void ClosestPoint_Injected(IntPtr _unity_self, in Vector3 position, out Vector3 ret) { }

	[Address(RVA = "0x1AA8880", Offset = "0x1AA8880", Length = "0x94")]
	[NativeMethod("GetRigidbody")]
	[Token(Token = "0x6000019")]
	public Rigidbody get_attachedRigidbody() { }

	[Address(RVA = "0x1AA8914", Offset = "0x1AA8914", Length = "0x3C")]
	[Token(Token = "0x6000020")]
	private static IntPtr get_attachedRigidbody_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AA8B0C", Offset = "0x1AA8B0C", Length = "0xA4")]
	[Token(Token = "0x600001C")]
	public Bounds get_bounds() { }

	[Address(RVA = "0x1AA8BB0", Offset = "0x1AA8BB0", Length = "0x44")]
	[Token(Token = "0x6000023")]
	private static void get_bounds_Injected(IntPtr _unity_self, out Bounds ret) { }

	[Address(RVA = "0x1AA8708", Offset = "0x1AA8708", Length = "0x78")]
	[Token(Token = "0x6000017")]
	public bool get_enabled() { }

	[Address(RVA = "0x1AA8780", Offset = "0x1AA8780", Length = "0x3C")]
	[Token(Token = "0x600001E")]
	private static bool get_enabled_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1AA87BC", Offset = "0x1AA87BC", Length = "0x80")]
	[Token(Token = "0x6000018")]
	public void set_enabled(bool value) { }

	[Address(RVA = "0x1AA883C", Offset = "0x1AA883C", Length = "0x44")]
	[Token(Token = "0x600001F")]
	private static void set_enabled_Injected(IntPtr _unity_self, bool value) { }

	[Address(RVA = "0x1AA8950", Offset = "0x1AA8950", Length = "0x80")]
	[Token(Token = "0x600001A")]
	public void set_isTrigger(bool value) { }

	[Address(RVA = "0x1AA89D0", Offset = "0x1AA89D0", Length = "0x44")]
	[Token(Token = "0x6000021")]
	private static void set_isTrigger_Injected(IntPtr _unity_self, bool value) { }

}

