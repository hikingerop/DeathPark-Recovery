namespace UnityEngine;

[DefaultMember("Item")]
[HelpURL("AnimatorOverrideController")]
[NativeHeader("Modules/Animation/AnimatorOverrideController.h")]
[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
[Token(Token = "0x2000011")]
[UsedByNativeCode]
public class AnimatorOverrideController : RuntimeAnimatorController
{
	[Token(Token = "0x2000012")]
	public sealed class OnOverrideControllerDirtyCallback : MulticastDelegate
	{

		[Address(RVA = "0x19E582C", Offset = "0x19E582C", Length = "0x88")]
		[Token(Token = "0x600005E")]
		public OnOverrideControllerDirtyCallback(object object, IntPtr method) { }

		[Address(RVA = "0x19E58B4", Offset = "0x19E58B4", Length = "0x14")]
		[Token(Token = "0x600005F")]
		public override void Invoke() { }

	}

	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000037")]
	internal OnOverrideControllerDirtyCallback OnOverrideControllerDirty; //Field offset: 0x18

	[Address(RVA = "0x19E5804", Offset = "0x19E5804", Length = "0x28")]
	[NativeConditional("UNITY_EDITOR")]
	[RequiredByNativeCode]
	[Token(Token = "0x600005D")]
	internal static void OnInvalidateOverrideController(AnimatorOverrideController controller) { }

}

