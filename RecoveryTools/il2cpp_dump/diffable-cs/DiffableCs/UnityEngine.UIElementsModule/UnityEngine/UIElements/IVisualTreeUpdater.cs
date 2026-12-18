namespace UnityEngine.UIElements;

[Token(Token = "0x2000507")]
[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
internal interface IVisualTreeUpdater : IDisposable
{

	[Token(Token = "0x1700096F")]
	public long FrameCount
	{
		[Token(Token = "0x6002426")]
		 get { } //Length: 0
		[Token(Token = "0x6002427")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000970")]
	public BaseVisualElementPanel panel
	{
		[Token(Token = "0x6002428")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000971")]
	public ProfilerMarker profilerMarker
	{
		[Token(Token = "0x6002429")]
		 get { } //Length: 0
	}

	[Token(Token = "0x6002426")]
	public long get_FrameCount() { }

	[Token(Token = "0x6002429")]
	public ProfilerMarker get_profilerMarker() { }

	[Token(Token = "0x600242B")]
	public void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType) { }

	[Token(Token = "0x6002427")]
	public void set_FrameCount(long value) { }

	[Token(Token = "0x6002428")]
	public void set_panel(BaseVisualElementPanel value) { }

	[Token(Token = "0x600242A")]
	public void Update() { }

}

