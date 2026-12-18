namespace UnityEngine.Timeline;

[AssetFileNameExtension("signal", new IL2CPP_TYPE_STRING[] {})]
[Token(Token = "0x2000048")]
public class SignalAsset : ScriptableObject
{
	[CompilerGenerated]
	[Token(Token = "0x400012E")]
	private static Action<SignalAsset> OnEnableCallback; //Field offset: 0x0

	[Token(Token = "0x14000003")]
	internal static event Action<SignalAsset> OnEnableCallback
	{
		[Address(RVA = "0x19BE780", Offset = "0x19BE780", Length = "0xCC")]
		[CompilerGenerated]
		[Token(Token = "0x6000294")]
		internal add { } //Length: 204
		[Address(RVA = "0x19BE84C", Offset = "0x19BE84C", Length = "0xCC")]
		[CompilerGenerated]
		[Token(Token = "0x6000295")]
		internal remove { } //Length: 204
	}

	[Address(RVA = "0x19BE984", Offset = "0x19BE984", Length = "0x8")]
	[Token(Token = "0x6000297")]
	public SignalAsset() { }

	[Address(RVA = "0x19BE780", Offset = "0x19BE780", Length = "0xCC")]
	[CompilerGenerated]
	[Token(Token = "0x6000294")]
	internal static void add_OnEnableCallback(Action<SignalAsset> value) { }

	[Address(RVA = "0x19BE918", Offset = "0x19BE918", Length = "0x6C")]
	[Token(Token = "0x6000296")]
	private void OnEnable() { }

	[Address(RVA = "0x19BE84C", Offset = "0x19BE84C", Length = "0xCC")]
	[CompilerGenerated]
	[Token(Token = "0x6000295")]
	internal static void remove_OnEnableCallback(Action<SignalAsset> value) { }

}

