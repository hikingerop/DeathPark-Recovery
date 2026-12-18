namespace UnityEngine;

[MovedFrom(True, "UnityEditor.Animations", "UnityEditor", null)]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[NativeHeader("Modules/Animation/AvatarMask.h")]
[Token(Token = "0x2000019")]
[UsedByNativeCode]
public sealed class AvatarMask : object
{

	[Token(Token = "0x17000011")]
	public int transformCount
	{
		[Address(RVA = "0x19E5B34", Offset = "0x19E5B34", Length = "0x78")]
		[Token(Token = "0x6000065")]
		 get { } //Length: 120
	}

	[Address(RVA = "0x19E59B4", Offset = "0x19E59B4", Length = "0x80")]
	[Token(Token = "0x6000062")]
	public AvatarMask() { }

	[Address(RVA = "0x19E5B34", Offset = "0x19E5B34", Length = "0x78")]
	[Token(Token = "0x6000065")]
	public int get_transformCount() { }

	[Address(RVA = "0x19E5BAC", Offset = "0x19E5BAC", Length = "0x3C")]
	[Token(Token = "0x600006A")]
	private static int get_transformCount_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x19E5A70", Offset = "0x19E5A70", Length = "0x80")]
	[NativeMethod("GetBodyPart")]
	[Token(Token = "0x6000064")]
	public bool GetHumanoidBodyPartActive(AvatarMaskBodyPart index) { }

	[Address(RVA = "0x19E5AF0", Offset = "0x19E5AF0", Length = "0x44")]
	[Token(Token = "0x6000069")]
	private static bool GetHumanoidBodyPartActive_Injected(IntPtr _unity_self, AvatarMaskBodyPart index) { }

	[Address(RVA = "0x19E5E38", Offset = "0x19E5E38", Length = "0x1C")]
	[Token(Token = "0x6000068")]
	public bool GetTransformActive(int index) { }

	[Address(RVA = "0x19E5BE8", Offset = "0x19E5BE8", Length = "0x138")]
	[Token(Token = "0x6000066")]
	public string GetTransformPath(int index) { }

	[Address(RVA = "0x19E5D20", Offset = "0x19E5D20", Length = "0x54")]
	[Token(Token = "0x600006B")]
	private static void GetTransformPath_Injected(IntPtr _unity_self, int index, out ManagedSpanWrapper ret) { }

	[Address(RVA = "0x19E5D74", Offset = "0x19E5D74", Length = "0x80")]
	[Token(Token = "0x6000067")]
	private float GetTransformWeight(int index) { }

	[Address(RVA = "0x19E5DF4", Offset = "0x19E5DF4", Length = "0x44")]
	[Token(Token = "0x600006C")]
	private static float GetTransformWeight_Injected(IntPtr _unity_self, int index) { }

	[Address(RVA = "0x19E5A34", Offset = "0x19E5A34", Length = "0x3C")]
	[FreeFunction("AnimationBindings::CreateAvatarMask")]
	[Token(Token = "0x6000063")]
	private static void Internal_Create(AvatarMask self) { }

}

