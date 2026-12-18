namespace UnityEngine.UIElements;

[MovedFrom(True, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
[Token(Token = "0x2000125")]
public class PopupField : BasePopupField<T, T>
{
	[CompilerGenerated]
	[Token(Token = "0x2000126")]
	private sealed class <>c__DisplayClass27_0
	{
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B8")]
		public T item; //Field offset: 0x0
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x40005B9")]
		public PopupField<T> <>4__this; //Field offset: 0x0

		[Address(RVA = "0xF6DB50", Offset = "0xF6DB50", Length = "0x8")]
		[Token(Token = "0x600092D")]
		public <>c__DisplayClass27_0() { }

		[Address(RVA = "0xF6DB58", Offset = "0xF6DB58", Length = "0x124")]
		[Token(Token = "0x600092E")]
		internal void <AddMenuItems>b__0() { }

	}

	[Token(Token = "0x40005B3")]
	internal static readonly BindingId indexProperty; //Field offset: 0x0
	[Token(Token = "0x40005B5")]
	public static readonly string ussClassName; //Field offset: 0x0
	[Token(Token = "0x40005B6")]
	public static readonly string labelUssClassName; //Field offset: 0x0
	[Token(Token = "0x40005B7")]
	public static readonly string inputUssClassName; //Field offset: 0x0
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005B4")]
	private int m_Index; //Field offset: 0x0

	[CreateProperty]
	[Token(Token = "0x1700018A")]
	public int index
	{
		[Address(RVA = "0x1032208", Offset = "0x1032208", Length = "0x28")]
		[Token(Token = "0x6000927")]
		 get { } //Length: 40
		[Address(RVA = "0x1032230", Offset = "0x1032230", Length = "0x258")]
		[Token(Token = "0x6000928")]
		 set { } //Length: 600
	}

	[Token(Token = "0x17000189")]
	public virtual T value
	{
		[Address(RVA = "0x1031D20", Offset = "0x1031D20", Length = "0xA4")]
		[Token(Token = "0x6000924")]
		 get { } //Length: 164
		[Address(RVA = "0x1031DC4", Offset = "0x1031DC4", Length = "0x274")]
		[Token(Token = "0x6000925")]
		 set { } //Length: 628
	}

	[Address(RVA = "0x1032DA4", Offset = "0x1032DA4", Length = "0x2DC")]
	[Token(Token = "0x600092C")]
	private static PopupField`1() { }

	[Address(RVA = "0x1032488", Offset = "0x1032488", Length = "0x1AC")]
	[Token(Token = "0x6000929")]
	public PopupField`1(string label = null) { }

	[Address(RVA = "0x1032634", Offset = "0x1032634", Length = "0x6A4")]
	[Token(Token = "0x600092A")]
	internal virtual void AddMenuItems(IGenericMenu menu) { }

	[Address(RVA = "0x1032CD8", Offset = "0x1032CD8", Length = "0xCC")]
	[Token(Token = "0x600092B")]
	private void ChangeValueFromMenu(T menuItem) { }

	[Address(RVA = "0x1032208", Offset = "0x1032208", Length = "0x28")]
	[Token(Token = "0x6000927")]
	public int get_index() { }

	[Address(RVA = "0x1031D20", Offset = "0x1031D20", Length = "0xA4")]
	[Token(Token = "0x6000924")]
	public virtual T get_value() { }

	[Address(RVA = "0x1031A88", Offset = "0x1031A88", Length = "0x298")]
	[Token(Token = "0x6000923")]
	internal virtual string GetListItemToDisplay(T value) { }

	[Address(RVA = "0x10317F4", Offset = "0x10317F4", Length = "0x294")]
	[Token(Token = "0x6000922")]
	internal virtual string GetValueToDisplay() { }

	[Address(RVA = "0x1032230", Offset = "0x1032230", Length = "0x258")]
	[Token(Token = "0x6000928")]
	public void set_index(int value) { }

	[Address(RVA = "0x1031DC4", Offset = "0x1031DC4", Length = "0x274")]
	[Token(Token = "0x6000925")]
	public virtual void set_value(T value) { }

	[Address(RVA = "0x1032038", Offset = "0x1032038", Length = "0x1D0")]
	[Token(Token = "0x6000926")]
	public virtual void SetValueWithoutNotify(T newValue) { }

}

