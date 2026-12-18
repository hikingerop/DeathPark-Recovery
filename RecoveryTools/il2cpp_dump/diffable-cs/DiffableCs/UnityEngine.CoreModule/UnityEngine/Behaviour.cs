namespace UnityEngine;

[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[Token(Token = "0x2000166")]
[UsedByNativeCode]
public class Behaviour : Component
{

	[NativeProperty]
	[RequiredByNativeCode]
	[Token(Token = "0x170001AC")]
	public bool enabled
	{
		[Address(RVA = "0x1A2E548", Offset = "0x1A2E548", Length = "0x78")]
		[Token(Token = "0x60009E6")]
		 get { } //Length: 120
		[Address(RVA = "0x1A2E5FC", Offset = "0x1A2E5FC", Length = "0x80")]
		[Token(Token = "0x60009E7")]
		 set { } //Length: 128
	}

	[NativeProperty]
	[Token(Token = "0x170001AD")]
	public bool isActiveAndEnabled
	{
		[Address(RVA = "0x1A2E6C0", Offset = "0x1A2E6C0", Length = "0x78")]
		[NativeMethod("IsAddedToManager")]
		[Token(Token = "0x60009E8")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x1A2E774", Offset = "0x1A2E774", Length = "0x4")]
	[Token(Token = "0x60009E9")]
	public Behaviour() { }

	[Address(RVA = "0x1A2E548", Offset = "0x1A2E548", Length = "0x78")]
	[Token(Token = "0x60009E6")]
	public bool get_enabled() { }

	[Address(RVA = "0x1A2E5C0", Offset = "0x1A2E5C0", Length = "0x3C")]
	[Token(Token = "0x60009EA")]
	private static bool get_enabled_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A2E6C0", Offset = "0x1A2E6C0", Length = "0x78")]
	[NativeMethod("IsAddedToManager")]
	[Token(Token = "0x60009E8")]
	public bool get_isActiveAndEnabled() { }

	[Address(RVA = "0x1A2E738", Offset = "0x1A2E738", Length = "0x3C")]
	[Token(Token = "0x60009EC")]
	private static bool get_isActiveAndEnabled_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A2E5FC", Offset = "0x1A2E5FC", Length = "0x80")]
	[Token(Token = "0x60009E7")]
	public void set_enabled(bool value) { }

	[Address(RVA = "0x1A2E67C", Offset = "0x1A2E67C", Length = "0x44")]
	[Token(Token = "0x60009EB")]
	private static void set_enabled_Injected(IntPtr _unity_self, bool value) { }

}

