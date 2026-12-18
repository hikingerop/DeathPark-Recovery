namespace UnityEngine.Playables;

[HelpURL("https://docs.unity3d.com/ScriptReference/Playables.PlayableDirector.html")]
[NativeHeader("Modules/Director/PlayableDirector.h")]
[NativeHeader("Runtime/Mono/MonoBehaviour.h")]
[RequiredByNativeCode]
[Token(Token = "0x2000004")]
public class PlayableDirector : Behaviour, IExposedPropertyTable
{
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x4000002")]
	private Action<PlayableDirector> played; //Field offset: 0x18
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x4000003")]
	private Action<PlayableDirector> paused; //Field offset: 0x20
	[CompilerGenerated]
	[DebuggerBrowsable(DebuggerBrowsableState::Never (0))]
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x4000004")]
	private Action<PlayableDirector> stopped; //Field offset: 0x28

	[Token(Token = "0x14000001")]
	public event Action<PlayableDirector> stopped
	{
		[Address(RVA = "0x1A71E8C", Offset = "0x1A71E8C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000018")]
		 add { } //Length: 176
		[Address(RVA = "0x1A71F3C", Offset = "0x1A71F3C", Length = "0xB0")]
		[CompilerGenerated]
		[Token(Token = "0x6000019")]
		 remove { } //Length: 176
	}

	[Token(Token = "0x17000002")]
	public DirectorWrapMode extrapolationMode
	{
		[Address(RVA = "0x1A71430", Offset = "0x1A71430", Length = "0x4")]
		[Token(Token = "0x6000007")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000003")]
	public PlayableAsset playableAsset
	{
		[Address(RVA = "0x1A714AC", Offset = "0x1A714AC", Length = "0x80")]
		[Token(Token = "0x6000008")]
		 get { } //Length: 128
	}

	[Token(Token = "0x17000004")]
	public PlayableGraph playableGraph
	{
		[Address(RVA = "0x1A715C0", Offset = "0x1A715C0", Length = "0x4")]
		[Token(Token = "0x6000009")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000001")]
	public PlayState state
	{
		[Address(RVA = "0x1A713B4", Offset = "0x1A713B4", Length = "0x4")]
		[Token(Token = "0x6000006")]
		 get { } //Length: 4
	}

	[Token(Token = "0x17000005")]
	public double time
	{
		[Address(RVA = "0x1A717B4", Offset = "0x1A717B4", Length = "0x78")]
		[Token(Token = "0x600000C")]
		 get { } //Length: 120
		[Address(RVA = "0x1A716E0", Offset = "0x1A716E0", Length = "0x88")]
		[Token(Token = "0x600000B")]
		 set { } //Length: 136
	}

	[Address(RVA = "0x1A7204C", Offset = "0x1A7204C", Length = "0x8")]
	[Token(Token = "0x600001D")]
	public PlayableDirector() { }

	[Address(RVA = "0x1A71E8C", Offset = "0x1A71E8C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000018")]
	public void add_stopped(Action<PlayableDirector> value) { }

	[Address(RVA = "0x1A71868", Offset = "0x1A71868", Length = "0x78")]
	[NativeThrows]
	[Token(Token = "0x600000D")]
	public void Evaluate() { }

	[Address(RVA = "0x1A718E0", Offset = "0x1A718E0", Length = "0x3C")]
	[Token(Token = "0x6000020")]
	private static void Evaluate_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A71430", Offset = "0x1A71430", Length = "0x4")]
	[Token(Token = "0x6000007")]
	public DirectorWrapMode get_extrapolationMode() { }

	[Address(RVA = "0x1A714AC", Offset = "0x1A714AC", Length = "0x80")]
	[Token(Token = "0x6000008")]
	public PlayableAsset get_playableAsset() { }

	[Address(RVA = "0x1A715C0", Offset = "0x1A715C0", Length = "0x4")]
	[Token(Token = "0x6000009")]
	public PlayableGraph get_playableGraph() { }

	[Address(RVA = "0x1A713B4", Offset = "0x1A713B4", Length = "0x4")]
	[Token(Token = "0x6000006")]
	public PlayState get_state() { }

	[Address(RVA = "0x1A717B4", Offset = "0x1A717B4", Length = "0x78")]
	[Token(Token = "0x600000C")]
	public double get_time() { }

	[Address(RVA = "0x1A7182C", Offset = "0x1A7182C", Length = "0x3C")]
	[Token(Token = "0x600001F")]
	private static double get_time_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A71C80", Offset = "0x1A71C80", Length = "0xD0")]
	[NativeMethod("GetBindingFor")]
	[Token(Token = "0x6000013")]
	public object GetGenericBinding(object key) { }

	[Address(RVA = "0x1A71D50", Offset = "0x1A71D50", Length = "0x44")]
	[Token(Token = "0x6000026")]
	private static IntPtr GetGenericBinding_Injected(IntPtr _unity_self, IntPtr key) { }

	[Address(RVA = "0x1A715C4", Offset = "0x1A715C4", Length = "0x90")]
	[Token(Token = "0x6000016")]
	private PlayableGraph GetGraphHandle() { }

	[Address(RVA = "0x1A71E0C", Offset = "0x1A71E0C", Length = "0x44")]
	[Token(Token = "0x6000029")]
	private static void GetGraphHandle_Injected(IntPtr _unity_self, out PlayableGraph ret) { }

	[Address(RVA = "0x1A713B8", Offset = "0x1A713B8", Length = "0x78")]
	[Token(Token = "0x6000014")]
	private PlayState GetPlayState() { }

	[Address(RVA = "0x1A71D94", Offset = "0x1A71D94", Length = "0x3C")]
	[Token(Token = "0x6000027")]
	private static PlayState GetPlayState_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A71B7C", Offset = "0x1A71B7C", Length = "0xB0")]
	[Token(Token = "0x6000012")]
	public override object GetReferenceValue(PropertyName id, out bool idValid) { }

	[Address(RVA = "0x1A71C2C", Offset = "0x1A71C2C", Length = "0x54")]
	[Token(Token = "0x6000025")]
	private static IntPtr GetReferenceValue_Injected(IntPtr _unity_self, in PropertyName id, out bool idValid) { }

	[Address(RVA = "0x1A71434", Offset = "0x1A71434", Length = "0x78")]
	[Token(Token = "0x6000015")]
	private DirectorWrapMode GetWrapMode() { }

	[Address(RVA = "0x1A71DD0", Offset = "0x1A71DD0", Length = "0x3C")]
	[Token(Token = "0x6000028")]
	private static DirectorWrapMode GetWrapMode_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7152C", Offset = "0x1A7152C", Length = "0x94")]
	[Token(Token = "0x6000017")]
	private ScriptableObject Internal_GetPlayableAsset() { }

	[Address(RVA = "0x1A71E50", Offset = "0x1A71E50", Length = "0x3C")]
	[Token(Token = "0x600002A")]
	private static IntPtr Internal_GetPlayableAsset_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A71AC8", Offset = "0x1A71AC8", Length = "0x78")]
	[Token(Token = "0x6000011")]
	public void Pause() { }

	[Address(RVA = "0x1A71B40", Offset = "0x1A71B40", Length = "0x3C")]
	[Token(Token = "0x6000024")]
	private static void Pause_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A71960", Offset = "0x1A71960", Length = "0x78")]
	[NativeThrows]
	[Token(Token = "0x600000F")]
	public void Play() { }

	[Address(RVA = "0x1A71654", Offset = "0x1A71654", Length = "0x8")]
	[Token(Token = "0x600000A")]
	internal void Play(FrameRate frameRate) { }

	[Address(RVA = "0x1A719D8", Offset = "0x1A719D8", Length = "0x3C")]
	[Token(Token = "0x6000022")]
	private static void Play_Injected(IntPtr _unity_self) { }

	[Address(RVA = "0x1A7165C", Offset = "0x1A7165C", Length = "0x84")]
	[NativeThrows]
	[Token(Token = "0x600000E")]
	private void PlayOnFrame(FrameRate frameRate) { }

	[Address(RVA = "0x1A7191C", Offset = "0x1A7191C", Length = "0x44")]
	[Token(Token = "0x6000021")]
	private static void PlayOnFrame_Injected(IntPtr _unity_self, in FrameRate frameRate) { }

	[Address(RVA = "0x1A71F3C", Offset = "0x1A71F3C", Length = "0xB0")]
	[CompilerGenerated]
	[Token(Token = "0x6000019")]
	public void remove_stopped(Action<PlayableDirector> value) { }

	[Address(RVA = "0x1A7200C", Offset = "0x1A7200C", Length = "0x20")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001B")]
	private void SendOnPlayableDirectorPause() { }

	[Address(RVA = "0x1A71FEC", Offset = "0x1A71FEC", Length = "0x20")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001A")]
	private void SendOnPlayableDirectorPlay() { }

	[Address(RVA = "0x1A7202C", Offset = "0x1A7202C", Length = "0x20")]
	[RequiredByNativeCode]
	[Token(Token = "0x600001C")]
	private void SendOnPlayableDirectorStop() { }

	[Address(RVA = "0x1A716E0", Offset = "0x1A716E0", Length = "0x88")]
	[Token(Token = "0x600000B")]
	public void set_time(double value) { }

	[Address(RVA = "0x1A71768", Offset = "0x1A71768", Length = "0x4C")]
	[Token(Token = "0x600001E")]
	private static void set_time_Injected(IntPtr _unity_self, double value) { }

	[Address(RVA = "0x1A71A14", Offset = "0x1A71A14", Length = "0x78")]
	[Token(Token = "0x6000010")]
	public void Stop() { }

	[Address(RVA = "0x1A71A8C", Offset = "0x1A71A8C", Length = "0x3C")]
	[Token(Token = "0x6000023")]
	private static void Stop_Injected(IntPtr _unity_self) { }

}

