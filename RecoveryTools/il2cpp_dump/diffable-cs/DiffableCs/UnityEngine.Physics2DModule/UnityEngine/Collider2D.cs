namespace UnityEngine;

[NativeHeader("Modules/Physics2D/Public/Collider2D.h")]
[RequireComponent(typeof(Transform))]
[RequiredByNativeCode(Optional = True)]
[Token(Token = "0x200000A")]
public class Collider2D : Behaviour
{

	[Token(Token = "0x1700000C")]
	public Rigidbody2D attachedRigidbody
	{
		[Address(RVA = "0x1AA7A48", Offset = "0x1AA7A48", Length = "0x94")]
		[NativeMethod("GetAttachedRigidbody_Binding")]
		[Token(Token = "0x600003A")]
		 get { } //Length: 148
	}

	[Address(RVA = "0x1AA7B18", Offset = "0x1AA7B18", Length = "0x8")]
	[Token(Token = "0x600003B")]
	public Collider2D() { }

	[Address(RVA = "0x1AA7A48", Offset = "0x1AA7A48", Length = "0x94")]
	[NativeMethod("GetAttachedRigidbody_Binding")]
	[Token(Token = "0x600003A")]
	public Rigidbody2D get_attachedRigidbody() { }

	[Address(RVA = "0x1AA7ADC", Offset = "0x1AA7ADC", Length = "0x3C")]
	[Token(Token = "0x600003C")]
	private static IntPtr get_attachedRigidbody_Injected(IntPtr _unity_self) { }

}

