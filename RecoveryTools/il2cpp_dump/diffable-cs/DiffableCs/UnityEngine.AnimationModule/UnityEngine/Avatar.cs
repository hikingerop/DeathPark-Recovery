namespace UnityEngine;

[NativeHeader("Modules/Animation/Avatar.h")]
[Token(Token = "0x2000013")]
[UsedByNativeCode]
public class Avatar : object
{

	[Token(Token = "0x17000010")]
	public HumanDescription humanDescription
	{
		[Address(RVA = "0x19E58C8", Offset = "0x19E58C8", Length = "0xA8")]
		[Token(Token = "0x6000060")]
		 get { } //Length: 168
	}

	[Address(RVA = "0x19E58C8", Offset = "0x19E58C8", Length = "0xA8")]
	[Token(Token = "0x6000060")]
	public HumanDescription get_humanDescription() { }

	[Address(RVA = "0x19E5970", Offset = "0x19E5970", Length = "0x44")]
	[Token(Token = "0x6000061")]
	private static void get_humanDescription_Injected(IntPtr _unity_self, out HumanDescription ret) { }

}

