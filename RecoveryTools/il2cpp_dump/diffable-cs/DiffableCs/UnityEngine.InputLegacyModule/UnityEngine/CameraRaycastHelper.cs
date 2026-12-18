namespace UnityEngine;

[NativeHeader("Runtime/Camera/Camera.h")]
[Token(Token = "0x2000009")]
internal class CameraRaycastHelper
{

	[Address(RVA = "0x1AA1BF8", Offset = "0x1AA1BF8", Length = "0xC0")]
	[FreeFunction("CameraScripting::RaycastTry")]
	[Token(Token = "0x6000012")]
	internal static GameObject RaycastTry(Camera cam, Ray ray, float distance, int layerMask) { }

	[Address(RVA = "0x1AA1CB8", Offset = "0x1AA1CB8", Length = "0x64")]
	[Token(Token = "0x6000014")]
	private static IntPtr RaycastTry_Injected(IntPtr cam, in Ray ray, float distance, int layerMask) { }

	[Address(RVA = "0x1AA1D1C", Offset = "0x1AA1D1C", Length = "0xC0")]
	[FreeFunction("CameraScripting::RaycastTry2D")]
	[Token(Token = "0x6000013")]
	internal static GameObject RaycastTry2D(Camera cam, Ray ray, float distance, int layerMask) { }

	[Address(RVA = "0x1AA1DDC", Offset = "0x1AA1DDC", Length = "0x64")]
	[Token(Token = "0x6000015")]
	private static IntPtr RaycastTry2D_Injected(IntPtr cam, in Ray ray, float distance, int layerMask) { }

}

