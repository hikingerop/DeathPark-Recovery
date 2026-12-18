namespace UnityEngine.Playables;

[AssetFileNameExtension("playable", new IL2CPP_TYPE_STRING[] {})]
[RequiredByNativeCode]
[Token(Token = "0x20002AD")]
public abstract class PlayableAsset : ScriptableObject, IPlayableAsset
{

	[Token(Token = "0x1700025D")]
	public override double duration
	{
		[Address(RVA = "0x1A498E8", Offset = "0x1A498E8", Length = "0x58")]
		[Token(Token = "0x6000DF3")]
		 get { } //Length: 88
	}

	[Token(Token = "0x1700025E")]
	public override IEnumerable<PlayableBinding> outputs
	{
		[Address(RVA = "0x1A49940", Offset = "0x1A49940", Length = "0x58")]
		[Token(Token = "0x6000DF4")]
		 get { } //Length: 88
	}

	[Address(RVA = "0x1A49A98", Offset = "0x1A49A98", Length = "0x8")]
	[Token(Token = "0x6000DF7")]
	protected PlayableAsset() { }

	[Token(Token = "0x6000DF2")]
	public abstract Playable CreatePlayable(PlayableGraph graph, GameObject owner) { }

	[Address(RVA = "0x1A498E8", Offset = "0x1A498E8", Length = "0x58")]
	[Token(Token = "0x6000DF3")]
	public override double get_duration() { }

	[Address(RVA = "0x1A49940", Offset = "0x1A49940", Length = "0x58")]
	[Token(Token = "0x6000DF4")]
	public override IEnumerable<PlayableBinding> get_outputs() { }

	[Address(RVA = "0x1A49998", Offset = "0x1A49998", Length = "0xD8")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000DF5")]
	internal static void Internal_CreatePlayable(PlayableAsset asset, PlayableGraph graph, GameObject go, IntPtr ptr) { }

	[Address(RVA = "0x1A49A70", Offset = "0x1A49A70", Length = "0x28")]
	[RequiredByNativeCode]
	[Token(Token = "0x6000DF6")]
	internal static void Internal_GetPlayableAssetDuration(PlayableAsset asset, IntPtr ptrToDouble) { }

}

