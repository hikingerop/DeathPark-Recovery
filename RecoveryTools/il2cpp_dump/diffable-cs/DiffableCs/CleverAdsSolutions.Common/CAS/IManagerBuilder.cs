namespace CAS;

[Token(Token = "0x2000015")]
[WikiPage("https://docs.page/cleveradssolutions/docs/Unity/Initialize-SDK")]
public interface IManagerBuilder : IAdsPreset
{

	[Token(Token = "0x6000030")]
	public IMediationManager Build() { }

	[Token(Token = "0x6000031")]
	public IManagerBuilder WithConsentFlow(ConsentFlow flow) { }

	[Token(Token = "0x6000033")]
	public IManagerBuilder WithManagerIdAtIndex(int index) { }

	[Token(Token = "0x6000032")]
	public IManagerBuilder WithMediationExtras(string key, string value) { }

}

