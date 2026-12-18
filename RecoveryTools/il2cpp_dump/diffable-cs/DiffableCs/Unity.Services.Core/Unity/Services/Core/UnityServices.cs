namespace Unity.Services.Core;

[Token(Token = "0x2000008")]
public static class UnityServices
{
	[CompilerGenerated]
	[Token(Token = "0x4000008")]
	private static IUnityServices <Instance>k__BackingField; //Field offset: 0x0
	[CompilerGenerated]
	[Token(Token = "0x4000009")]
	private static TaskCompletionSource<Object> <InstantiationCompletion>k__BackingField; //Field offset: 0x8
	[Token(Token = "0x400000A")]
	internal static ExternalUserIdProperty ExternalUserIdProperty; //Field offset: 0x10
	[CompilerGenerated]
	[Token(Token = "0x400000B")]
	private static readonly Dictionary<String, IUnityServices> <s_Services>k__BackingField; //Field offset: 0x18

	[Token(Token = "0x17000006")]
	public static string ExternalUserId
	{
		[Address(RVA = "0x1999D48", Offset = "0x1999D48", Length = "0x64")]
		[Token(Token = "0x600000F")]
		 get { } //Length: 100
		[Address(RVA = "0x1999DAC", Offset = "0x1999DAC", Length = "0x8C")]
		[Token(Token = "0x6000010")]
		 set { } //Length: 140
	}

	[Token(Token = "0x17000003")]
	public static IUnityServices Instance
	{
		[Address(RVA = "0x1999BE4", Offset = "0x1999BE4", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600000B")]
		 get { } //Length: 88
		[Address(RVA = "0x1999C3C", Offset = "0x1999C3C", Length = "0x5C")]
		[CompilerGenerated]
		[Token(Token = "0x600000C")]
		 set { } //Length: 92
	}

	[Token(Token = "0x17000004")]
	internal static TaskCompletionSource<Object> InstantiationCompletion
	{
		[Address(RVA = "0x1999C98", Offset = "0x1999C98", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600000D")]
		internal get { } //Length: 88
	}

	[Token(Token = "0x17000005")]
	private static Dictionary<String, IUnityServices> s_Services
	{
		[Address(RVA = "0x1999CF0", Offset = "0x1999CF0", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x600000E")]
		private get { } //Length: 88
	}

	[Address(RVA = "0x1999EE0", Offset = "0x1999EE0", Length = "0xC0")]
	[Token(Token = "0x6000012")]
	private static UnityServices() { }

	[Address(RVA = "0x1999E38", Offset = "0x1999E38", Length = "0xA8")]
	[Token(Token = "0x6000011")]
	internal static void ClearServices() { }

	[Address(RVA = "0x1999D48", Offset = "0x1999D48", Length = "0x64")]
	[Token(Token = "0x600000F")]
	public static string get_ExternalUserId() { }

	[Address(RVA = "0x1999BE4", Offset = "0x1999BE4", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600000B")]
	public static IUnityServices get_Instance() { }

	[Address(RVA = "0x1999C98", Offset = "0x1999C98", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600000D")]
	internal static TaskCompletionSource<Object> get_InstantiationCompletion() { }

	[Address(RVA = "0x1999CF0", Offset = "0x1999CF0", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x600000E")]
	private static Dictionary<String, IUnityServices> get_s_Services() { }

	[Address(RVA = "0x1999DAC", Offset = "0x1999DAC", Length = "0x8C")]
	[Token(Token = "0x6000010")]
	public static void set_ExternalUserId(string value) { }

	[Address(RVA = "0x1999C3C", Offset = "0x1999C3C", Length = "0x5C")]
	[CompilerGenerated]
	[Token(Token = "0x600000C")]
	public static void set_Instance(IUnityServices value) { }

}

