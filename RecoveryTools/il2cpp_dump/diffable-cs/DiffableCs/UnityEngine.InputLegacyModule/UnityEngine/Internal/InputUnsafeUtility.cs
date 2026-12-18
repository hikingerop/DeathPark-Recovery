namespace UnityEngine.Internal;

[NativeHeader("Runtime/Input/InputBindings.h")]
[Token(Token = "0x200000D")]
internal static class InputUnsafeUtility
{

	[Address(RVA = "0x1AA1E44", Offset = "0x1AA1E44", Length = "0x16C")]
	[NativeThrows]
	[Token(Token = "0x6000049")]
	internal static float GetAxis(string axisName) { }

	[Address(RVA = "0x1AA43FC", Offset = "0x1AA43FC", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x600004A")]
	internal static float GetAxis__Unmanaged(Byte* axisName, int axisNameLen) { }

	[Address(RVA = "0x1AA43C0", Offset = "0x1AA43C0", Length = "0x3C")]
	[Token(Token = "0x6000053")]
	private static float GetAxis_Injected(ref ManagedSpanWrapper axisName) { }

	[Address(RVA = "0x1AA1FB4", Offset = "0x1AA1FB4", Length = "0x16C")]
	[NativeThrows]
	[Token(Token = "0x600004B")]
	internal static float GetAxisRaw(string axisName) { }

	[Address(RVA = "0x1AA447C", Offset = "0x1AA447C", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x600004C")]
	internal static float GetAxisRaw__Unmanaged(Byte* axisName, int axisNameLen) { }

	[Address(RVA = "0x1AA4440", Offset = "0x1AA4440", Length = "0x3C")]
	[Token(Token = "0x6000054")]
	private static float GetAxisRaw_Injected(ref ManagedSpanWrapper axisName) { }

	[Address(RVA = "0x1AA2124", Offset = "0x1AA2124", Length = "0x174")]
	[NativeThrows]
	[Token(Token = "0x600004D")]
	internal static bool GetButton(string buttonName) { }

	[Address(RVA = "0x1AA44FC", Offset = "0x1AA44FC", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x600004E")]
	internal static bool GetButton__Unmanaged(Byte* buttonName, int buttonNameLen) { }

	[Address(RVA = "0x1AA44C0", Offset = "0x1AA44C0", Length = "0x3C")]
	[Token(Token = "0x6000055")]
	private static bool GetButton_Injected(ref ManagedSpanWrapper buttonName) { }

	[Address(RVA = "0x1AA229C", Offset = "0x1AA229C", Length = "0x174")]
	[NativeThrows]
	[Token(Token = "0x600004F")]
	internal static bool GetButtonDown(string buttonName) { }

	[Address(RVA = "0x1AA457C", Offset = "0x1AA457C", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000050")]
	internal static byte GetButtonDown__Unmanaged(Byte* buttonName, int buttonNameLen) { }

	[Address(RVA = "0x1AA4540", Offset = "0x1AA4540", Length = "0x3C")]
	[Token(Token = "0x6000056")]
	private static bool GetButtonDown_Injected(ref ManagedSpanWrapper buttonName) { }

	[Address(RVA = "0x1AA2414", Offset = "0x1AA2414", Length = "0x174")]
	[NativeThrows]
	[Token(Token = "0x6000051")]
	internal static bool GetButtonUp(string buttonName) { }

	[Address(RVA = "0x1AA45FC", Offset = "0x1AA45FC", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000052")]
	internal static bool GetButtonUp__Unmanaged(Byte* buttonName, int buttonNameLen) { }

	[Address(RVA = "0x1AA45C0", Offset = "0x1AA45C0", Length = "0x3C")]
	[Token(Token = "0x6000057")]
	private static bool GetButtonUp_Injected(ref ManagedSpanWrapper buttonName) { }

	[Address(RVA = "0x1AA437C", Offset = "0x1AA437C", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000048")]
	internal static bool GetKeyDownString__Unmanaged(Byte* name, int nameLen) { }

	[Address(RVA = "0x1AA42F4", Offset = "0x1AA42F4", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000046")]
	internal static bool GetKeyString__Unmanaged(Byte* name, int nameLen) { }

	[Address(RVA = "0x1AA4338", Offset = "0x1AA4338", Length = "0x44")]
	[NativeThrows]
	[Token(Token = "0x6000047")]
	internal static bool GetKeyUpString__Unmanaged(Byte* name, int nameLen) { }

}

