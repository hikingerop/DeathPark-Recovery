namespace UnityEngine.UIElements;

[Token(Token = "0x2000464")]
public interface ITextEdition
{

	[Token(Token = "0x170008EB")]
	internal Func<Char, Boolean> AcceptCharacter
	{
		[Token(Token = "0x6002134")]
		internal get { } //Length: 0
		[Token(Token = "0x6002135")]
		internal set { } //Length: 0
	}

	[Token(Token = "0x170008F4")]
	public bool autoCorrection
	{
		[Address(RVA = "0x1BA25A8", Offset = "0x1BA25A8", Length = "0xC8")]
		[Token(Token = "0x6002148")]
		 get { } //Length: 200
		[Address(RVA = "0x1BA2670", Offset = "0x1BA2670", Length = "0xC0")]
		[Token(Token = "0x6002149")]
		 set { } //Length: 192
	}

	[Token(Token = "0x170008F0")]
	internal Func<String> GetDefaultValueType
	{
		[Token(Token = "0x600213E")]
		internal get { } //Length: 0
		[Token(Token = "0x600213F")]
		internal set { } //Length: 0
	}

	[Token(Token = "0x170008F5")]
	public bool hideMobileInput
	{
		[Address(RVA = "0x1BA2730", Offset = "0x1BA2730", Length = "0xC8")]
		[Token(Token = "0x600214A")]
		 get { } //Length: 200
		[Address(RVA = "0x1BA27F8", Offset = "0x1BA27F8", Length = "0xC0")]
		[Token(Token = "0x600214B")]
		 set { } //Length: 192
	}

	[Token(Token = "0x170008F3")]
	public bool hidePlaceholderOnFocus
	{
		[Token(Token = "0x6002146")]
		 get { } //Length: 0
		[Token(Token = "0x6002147")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008EA")]
	public bool isDelayed
	{
		[Token(Token = "0x6002130")]
		 get { } //Length: 0
		[Token(Token = "0x6002131")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008F2")]
	public bool isPassword
	{
		[Token(Token = "0x6002144")]
		 get { } //Length: 0
		[Token(Token = "0x6002145")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008E7")]
	public bool isReadOnly
	{
		[Token(Token = "0x600212A")]
		 get { } //Length: 0
		[Token(Token = "0x600212B")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008F7")]
	public TouchScreenKeyboardType keyboardType
	{
		[Address(RVA = "0x1BA2980", Offset = "0x1BA2980", Length = "0xC8")]
		[Token(Token = "0x600214D")]
		 get { } //Length: 200
		[Address(RVA = "0x1BA2A48", Offset = "0x1BA2A48", Length = "0xC0")]
		[Token(Token = "0x600214E")]
		 set { } //Length: 192
	}

	[Token(Token = "0x170008F1")]
	public char maskChar
	{
		[Token(Token = "0x6002142")]
		 get { } //Length: 0
		[Token(Token = "0x6002143")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008E8")]
	public int maxLength
	{
		[Token(Token = "0x600212C")]
		 get { } //Length: 0
		[Token(Token = "0x600212D")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008EF")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal Action MoveFocusToCompositeRoot
	{
		[Token(Token = "0x600213C")]
		internal get { } //Length: 0
		[Token(Token = "0x600213D")]
		internal set { } //Length: 0
	}

	[Token(Token = "0x170008E6")]
	internal bool multiline
	{
		[Token(Token = "0x6002128")]
		internal get { } //Length: 0
		[Token(Token = "0x6002129")]
		internal set { } //Length: 0
	}

	[Token(Token = "0x170008E9")]
	public string placeholder
	{
		[Token(Token = "0x600212E")]
		 get { } //Length: 0
		[Token(Token = "0x600212F")]
		 set { } //Length: 0
	}

	[Token(Token = "0x170008F6")]
	public TouchScreenKeyboard touchScreenKeyboard
	{
		[Address(RVA = "0x1BA28B8", Offset = "0x1BA28B8", Length = "0xC8")]
		[Token(Token = "0x600214C")]
		 get { } //Length: 200
	}

	[Token(Token = "0x170008EC")]
	internal Action<Boolean> UpdateScrollOffset
	{
		[Token(Token = "0x6002136")]
		internal get { } //Length: 0
		[Token(Token = "0x6002137")]
		internal set { } //Length: 0
	}

	[Token(Token = "0x170008EE")]
	internal Action UpdateTextFromValue
	{
		[Token(Token = "0x600213A")]
		internal get { } //Length: 0
		[Token(Token = "0x600213B")]
		internal set { } //Length: 0
	}

	[Token(Token = "0x170008ED")]
	internal Action UpdateValueFromText
	{
		[Token(Token = "0x6002138")]
		internal get { } //Length: 0
		[Token(Token = "0x6002139")]
		internal set { } //Length: 0
	}

	[Token(Token = "0x6002141")]
	internal string CullString(string s) { }

	[Token(Token = "0x6002134")]
	internal Func<Char, Boolean> get_AcceptCharacter() { }

	[Address(RVA = "0x1BA25A8", Offset = "0x1BA25A8", Length = "0xC8")]
	[Token(Token = "0x6002148")]
	public bool get_autoCorrection() { }

	[Token(Token = "0x600213E")]
	internal Func<String> get_GetDefaultValueType() { }

	[Address(RVA = "0x1BA2730", Offset = "0x1BA2730", Length = "0xC8")]
	[Token(Token = "0x600214A")]
	public bool get_hideMobileInput() { }

	[Token(Token = "0x6002146")]
	public bool get_hidePlaceholderOnFocus() { }

	[Token(Token = "0x6002130")]
	public bool get_isDelayed() { }

	[Token(Token = "0x6002144")]
	public bool get_isPassword() { }

	[Token(Token = "0x600212A")]
	public bool get_isReadOnly() { }

	[Address(RVA = "0x1BA2980", Offset = "0x1BA2980", Length = "0xC8")]
	[Token(Token = "0x600214D")]
	public TouchScreenKeyboardType get_keyboardType() { }

	[Token(Token = "0x6002142")]
	public char get_maskChar() { }

	[Token(Token = "0x600212C")]
	public int get_maxLength() { }

	[Token(Token = "0x600213C")]
	internal Action get_MoveFocusToCompositeRoot() { }

	[Token(Token = "0x6002128")]
	internal bool get_multiline() { }

	[Token(Token = "0x600212E")]
	public string get_placeholder() { }

	[Address(RVA = "0x1BA28B8", Offset = "0x1BA28B8", Length = "0xC8")]
	[Token(Token = "0x600214C")]
	public TouchScreenKeyboard get_touchScreenKeyboard() { }

	[Token(Token = "0x6002136")]
	internal Action<Boolean> get_UpdateScrollOffset() { }

	[Token(Token = "0x600213A")]
	internal Action get_UpdateTextFromValue() { }

	[Token(Token = "0x6002138")]
	internal Action get_UpdateValueFromText() { }

	[Token(Token = "0x6002133")]
	internal void RestoreValueAndText() { }

	[Token(Token = "0x6002132")]
	[VisibleToOtherModules(new IL2CPP_TYPE_STRING[] {"UnityEditor.UIBuilderModule"})]
	internal void SaveValueAndText() { }

	[Token(Token = "0x6002135")]
	internal void set_AcceptCharacter(Func<Char, Boolean> value) { }

	[Address(RVA = "0x1BA2670", Offset = "0x1BA2670", Length = "0xC0")]
	[Token(Token = "0x6002149")]
	public void set_autoCorrection(bool value) { }

	[Token(Token = "0x600213F")]
	internal void set_GetDefaultValueType(Func<String> value) { }

	[Address(RVA = "0x1BA27F8", Offset = "0x1BA27F8", Length = "0xC0")]
	[Token(Token = "0x600214B")]
	public void set_hideMobileInput(bool value) { }

	[Token(Token = "0x6002147")]
	public void set_hidePlaceholderOnFocus(bool value) { }

	[Token(Token = "0x6002131")]
	public void set_isDelayed(bool value) { }

	[Token(Token = "0x6002145")]
	public void set_isPassword(bool value) { }

	[Token(Token = "0x600212B")]
	public void set_isReadOnly(bool value) { }

	[Address(RVA = "0x1BA2A48", Offset = "0x1BA2A48", Length = "0xC0")]
	[Token(Token = "0x600214E")]
	public void set_keyboardType(TouchScreenKeyboardType value) { }

	[Token(Token = "0x6002143")]
	public void set_maskChar(char value) { }

	[Token(Token = "0x600212D")]
	public void set_maxLength(int value) { }

	[Token(Token = "0x600213D")]
	internal void set_MoveFocusToCompositeRoot(Action value) { }

	[Token(Token = "0x6002129")]
	internal void set_multiline(bool value) { }

	[Token(Token = "0x600212F")]
	public void set_placeholder(string value) { }

	[Token(Token = "0x6002137")]
	internal void set_UpdateScrollOffset(Action<Boolean> value) { }

	[Token(Token = "0x600213B")]
	internal void set_UpdateTextFromValue(Action value) { }

	[Token(Token = "0x6002139")]
	internal void set_UpdateValueFromText(Action value) { }

	[Token(Token = "0x6002140")]
	internal void UpdateText(string value) { }

}

