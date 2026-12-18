namespace System.Collections.ObjectModel;

[DebuggerDisplay("Count = {Count}")]
[DebuggerTypeProxy(typeof(CollectionDebugView`1))]
[Token(Token = "0x2000182")]
public class ReadOnlyObservableCollection : ReadOnlyCollection<T>, INotifyCollectionChanged, INotifyPropertyChanged
{
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005AD")]
	private NotifyCollectionChangedEventHandler CollectionChanged; //Field offset: 0x0
	[CompilerGenerated]
	[FieldOffset(Offset = "0x0")]
	[Token(Token = "0x40005AE")]
	private PropertyChangedEventHandler PropertyChanged; //Field offset: 0x0

	[Token(Token = "0x14000006")]
	protected override event NotifyCollectionChangedEventHandler CollectionChanged
	{
		[Address(RVA = "0x1043A40", Offset = "0x1043A40", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600094D")]
		 add { } //Length: 156
		[Address(RVA = "0x1043ADC", Offset = "0x1043ADC", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x600094E")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000008")]
	protected override event PropertyChangedEventHandler PropertyChanged
	{
		[Address(RVA = "0x1043BC0", Offset = "0x1043BC0", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000952")]
		 add { } //Length: 156
		[Address(RVA = "0x1043C5C", Offset = "0x1043C5C", Length = "0x9C")]
		[CompilerGenerated]
		[Token(Token = "0x6000953")]
		 remove { } //Length: 156
	}

	[Token(Token = "0x14000005")]
	private override event NotifyCollectionChangedEventHandler System.Collections.Specialized.INotifyCollectionChanged.CollectionChanged
	{
		[Address(RVA = "0x1043A20", Offset = "0x1043A20", Length = "0x10")]
		[Token(Token = "0x600094B")]
		private add { } //Length: 16
		[Address(RVA = "0x1043A30", Offset = "0x1043A30", Length = "0x10")]
		[Token(Token = "0x600094C")]
		private remove { } //Length: 16
	}

	[Token(Token = "0x14000007")]
	private override event PropertyChangedEventHandler System.ComponentModel.INotifyPropertyChanged.PropertyChanged
	{
		[Address(RVA = "0x1043BA0", Offset = "0x1043BA0", Length = "0x10")]
		[Token(Token = "0x6000950")]
		private add { } //Length: 16
		[Address(RVA = "0x1043BB0", Offset = "0x1043BB0", Length = "0x10")]
		[Token(Token = "0x6000951")]
		private remove { } //Length: 16
	}

	[Address(RVA = "0x10437E4", Offset = "0x10437E4", Length = "0x23C")]
	[Token(Token = "0x600094A")]
	public ReadOnlyObservableCollection`1(ObservableCollection<T> list) { }

	[Address(RVA = "0x1043A40", Offset = "0x1043A40", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600094D")]
	protected override void add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x1043BC0", Offset = "0x1043BC0", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000952")]
	protected override void add_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1043D20", Offset = "0x1043D20", Length = "0x14")]
	[Token(Token = "0x6000955")]
	private void HandleCollectionChanged(object sender, NotifyCollectionChangedEventArgs e) { }

	[Address(RVA = "0x1043D34", Offset = "0x1043D34", Length = "0x14")]
	[Token(Token = "0x6000956")]
	private void HandlePropertyChanged(object sender, PropertyChangedEventArgs e) { }

	[Address(RVA = "0x1043B78", Offset = "0x1043B78", Length = "0x28")]
	[Token(Token = "0x600094F")]
	protected override void OnCollectionChanged(NotifyCollectionChangedEventArgs args) { }

	[Address(RVA = "0x1043CF8", Offset = "0x1043CF8", Length = "0x28")]
	[Token(Token = "0x6000954")]
	protected override void OnPropertyChanged(PropertyChangedEventArgs args) { }

	[Address(RVA = "0x1043ADC", Offset = "0x1043ADC", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x600094E")]
	protected override void remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x1043C5C", Offset = "0x1043C5C", Length = "0x9C")]
	[CompilerGenerated]
	[Token(Token = "0x6000953")]
	protected override void remove_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1043A20", Offset = "0x1043A20", Length = "0x10")]
	[Token(Token = "0x600094B")]
	private override void System.Collections.Specialized.INotifyCollectionChanged.add_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x1043A30", Offset = "0x1043A30", Length = "0x10")]
	[Token(Token = "0x600094C")]
	private override void System.Collections.Specialized.INotifyCollectionChanged.remove_CollectionChanged(NotifyCollectionChangedEventHandler value) { }

	[Address(RVA = "0x1043BA0", Offset = "0x1043BA0", Length = "0x10")]
	[Token(Token = "0x6000950")]
	private override void System.ComponentModel.INotifyPropertyChanged.add_PropertyChanged(PropertyChangedEventHandler value) { }

	[Address(RVA = "0x1043BB0", Offset = "0x1043BB0", Length = "0x10")]
	[Token(Token = "0x6000951")]
	private override void System.ComponentModel.INotifyPropertyChanged.remove_PropertyChanged(PropertyChangedEventHandler value) { }

}

