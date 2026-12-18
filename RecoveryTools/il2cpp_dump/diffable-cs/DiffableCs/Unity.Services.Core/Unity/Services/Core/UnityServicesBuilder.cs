namespace Unity.Services.Core;

[Token(Token = "0x2000009")]
internal static class UnityServicesBuilder
{
	[Token(Token = "0x200000A")]
	public sealed class CreationDelegate : MulticastDelegate
	{

		[Address(RVA = "0x1999FEC", Offset = "0x1999FEC", Length = "0x9C")]
		[Token(Token = "0x6000014")]
		public CreationDelegate(object object, IntPtr method) { }

		[Address(RVA = "0x199A088", Offset = "0x199A088", Length = "0x14")]
		[Token(Token = "0x6000015")]
		public override IUnityServices Invoke(string servicesId) { }

	}

	[CompilerGenerated]
	[Token(Token = "0x400000C")]
	private static CreationDelegate <InstanceCreationDelegate>k__BackingField; //Field offset: 0x0

	[Token(Token = "0x17000007")]
	internal static CreationDelegate InstanceCreationDelegate
	{
		[Address(RVA = "0x1999FA0", Offset = "0x1999FA0", Length = "0x4C")]
		[CompilerGenerated]
		[Token(Token = "0x6000013")]
		internal set { } //Length: 76
	}

	[Address(RVA = "0x1999FA0", Offset = "0x1999FA0", Length = "0x4C")]
	[CompilerGenerated]
	[Token(Token = "0x6000013")]
	internal static void set_InstanceCreationDelegate(CreationDelegate value) { }

}

