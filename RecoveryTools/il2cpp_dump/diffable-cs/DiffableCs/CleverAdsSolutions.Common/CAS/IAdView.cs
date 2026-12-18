namespace CAS;

[Token(Token = "0x2000014")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Banner-Ads")]
public interface IAdView : IDisposable
{

	[Token(Token = "0x14000004")]
	public event CASViewEvent OnClicked
	{
		[CompilerGenerated]
		[Token(Token = "0x6000027")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000028")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000002")]
	public event CASViewEventWithError OnFailed
	{
		[CompilerGenerated]
		[Token(Token = "0x6000023")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000024")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000003")]
	public event CASViewEventWithMeta OnImpression
	{
		[CompilerGenerated]
		[Token(Token = "0x6000025")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000026")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x14000001")]
	public event CASViewEvent OnLoaded
	{
		[CompilerGenerated]
		[Token(Token = "0x6000021")]
		 add { } //Length: 0
		[CompilerGenerated]
		[Token(Token = "0x6000022")]
		 remove { } //Length: 0
	}

	[Token(Token = "0x17000010")]
	public bool isReady
	{
		[Token(Token = "0x600002A")]
		 get { } //Length: 0
	}

	[Token(Token = "0x17000012")]
	public string placement
	{
		[Token(Token = "0x600002D")]
		 set { } //Length: 0
	}

	[Token(Token = "0x17000011")]
	public AdPosition position
	{
		[Token(Token = "0x600002B")]
		 set { } //Length: 0
	}

	[Token(Token = "0x1700000F")]
	public Rect rectInPixels
	{
		[Token(Token = "0x6000029")]
		 get { } //Length: 0
	}

	[CompilerGenerated]
	[Token(Token = "0x6000027")]
	public void add_OnClicked(CASViewEvent value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000023")]
	public void add_OnFailed(CASViewEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000025")]
	public void add_OnImpression(CASViewEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000021")]
	public void add_OnLoaded(CASViewEvent value) { }

	[Token(Token = "0x600002A")]
	public bool get_isReady() { }

	[Token(Token = "0x6000029")]
	public Rect get_rectInPixels() { }

	[Token(Token = "0x600002E")]
	public void Load() { }

	[CompilerGenerated]
	[Token(Token = "0x6000028")]
	public void remove_OnClicked(CASViewEvent value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000024")]
	public void remove_OnFailed(CASViewEventWithError value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000026")]
	public void remove_OnImpression(CASViewEventWithMeta value) { }

	[CompilerGenerated]
	[Token(Token = "0x6000022")]
	public void remove_OnLoaded(CASViewEvent value) { }

	[Token(Token = "0x600002D")]
	public void set_placement(string value) { }

	[Token(Token = "0x600002B")]
	public void set_position(AdPosition value) { }

	[Token(Token = "0x600002F")]
	public void SetActive(bool active) { }

	[Token(Token = "0x600002C")]
	public void SetPosition(int x, int y, AdPosition position = 1) { }

}

