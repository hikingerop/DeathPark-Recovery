//Type is in global namespace

[Token(Token = "0x20001D6")]
public class MessageManager
{
	[CompilerGenerated]
	[Token(Token = "0x400076B")]
	private static readonly MessageManager <Instance>k__BackingField; //Field offset: 0x0
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x400076C")]
	private float _defaultDuration; //Field offset: 0x10

	[Token(Token = "0x1700017A")]
	public static MessageManager Instance
	{
		[Address(RVA = "0xE68D30", Offset = "0xE68D30", Length = "0x58")]
		[CompilerGenerated]
		[Token(Token = "0x6000936")]
		 get { } //Length: 88
	}

	[Address(RVA = "0xE69010", Offset = "0xE69010", Length = "0x64")]
	[Token(Token = "0x600093E")]
	private static MessageManager() { }

	[Address(RVA = "0xE69000", Offset = "0xE69000", Length = "0x10")]
	[Token(Token = "0x600093D")]
	public MessageManager() { }

	[Address(RVA = "0xE68D30", Offset = "0xE68D30", Length = "0x58")]
	[CompilerGenerated]
	[Token(Token = "0x6000936")]
	public static MessageManager get_Instance() { }

	[Address(RVA = "0xE4F4A0", Offset = "0xE4F4A0", Length = "0x5C")]
	[Token(Token = "0x600093C")]
	public string GetMessageByPhraseName(string phraseName) { }

	[Address(RVA = "0xE51C34", Offset = "0xE51C34", Length = "0xD0")]
	[Token(Token = "0x600093B")]
	public void HideMessage() { }

	[Address(RVA = "0xE68EC4", Offset = "0xE68EC4", Length = "0x13C")]
	[Token(Token = "0x6000939")]
	public void ShowBigMessageWithDuration(string phraseName, float duration) { }

	[Address(RVA = "0xE51D04", Offset = "0xE51D04", Length = "0xFC")]
	[Token(Token = "0x600093A")]
	public void ShowMessage(string phraseName) { }

	[Address(RVA = "0xE503A4", Offset = "0xE503A4", Length = "0x8")]
	[Token(Token = "0x6000937")]
	public void ShowMessageWithDuration(string phraseName) { }

	[Address(RVA = "0xE68D88", Offset = "0xE68D88", Length = "0x13C")]
	[Token(Token = "0x6000938")]
	public void ShowMessageWithDuration(string phraseName, float duration) { }

}

