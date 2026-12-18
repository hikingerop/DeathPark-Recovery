namespace UnityEngine.Timeline;

[ExcludeFromPreset]
[Token(Token = "0x2000006")]
[TrackBindingType(typeof(GameObject))]
[TrackClipType(typeof(ActivationPlayableAsset))]
public class ActivationTrack : TrackAsset
{
	[Token(Token = "0x2000007")]
	internal enum PostPlaybackState
	{
		Active = 0,
		Inactive = 1,
		Revert = 2,
		LeaveAsIs = 3,
	}

	[FieldOffset(Offset = "0xA0")]
	[SerializeField]
	[Token(Token = "0x4000009")]
	private PostPlaybackState m_PostPlaybackState; //Field offset: 0xA0
	[FieldOffset(Offset = "0xA8")]
	[Token(Token = "0x400000A")]
	private ActivationMixerPlayable m_ActivationMixer; //Field offset: 0xA8

	[Token(Token = "0x17000003")]
	public PostPlaybackState postPlaybackState
	{
		[Address(RVA = "0x19A4D64", Offset = "0x19A4D64", Length = "0x8")]
		[Token(Token = "0x600000D")]
		 get { } //Length: 8
		[Address(RVA = "0x19A4D6C", Offset = "0x19A4D6C", Length = "0x14")]
		[Token(Token = "0x600000E")]
		 set { } //Length: 20
	}

	[Address(RVA = "0x19A516C", Offset = "0x19A516C", Length = "0x5C")]
	[Token(Token = "0x6000013")]
	public ActivationTrack() { }

	[Address(RVA = "0x19A4C58", Offset = "0x19A4C58", Length = "0x5C")]
	[Token(Token = "0x600000C")]
	internal virtual bool CanCompileClips() { }

	[Address(RVA = "0x19A4D94", Offset = "0x19A4D94", Length = "0xE0")]
	[Token(Token = "0x600000F")]
	public virtual Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount) { }

	[Address(RVA = "0x19A4E74", Offset = "0x19A4E74", Length = "0x12C")]
	[Token(Token = "0x6000011")]
	public virtual void GatherProperties(PlayableDirector director, IPropertyCollector driver) { }

	[Address(RVA = "0x19A4D64", Offset = "0x19A4D64", Length = "0x8")]
	[Token(Token = "0x600000D")]
	public PostPlaybackState get_postPlaybackState() { }

	[Address(RVA = "0x19A5118", Offset = "0x19A5118", Length = "0x50")]
	[Token(Token = "0x6000012")]
	protected virtual void OnCreateClip(TimelineClip clip) { }

	[Address(RVA = "0x19A4D6C", Offset = "0x19A4D6C", Length = "0x14")]
	[Token(Token = "0x600000E")]
	public void set_postPlaybackState(PostPlaybackState value) { }

	[Address(RVA = "0x19A4D80", Offset = "0x19A4D80", Length = "0x14")]
	[Token(Token = "0x6000010")]
	internal void UpdateTrackMode() { }

}

