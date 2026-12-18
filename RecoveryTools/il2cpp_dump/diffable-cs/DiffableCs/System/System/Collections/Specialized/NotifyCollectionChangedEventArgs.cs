namespace System.Collections.Specialized;

[Token(Token = "0x200018C")]
public class NotifyCollectionChangedEventArgs : EventArgs
{
	[FieldOffset(Offset = "0x10")]
	[Token(Token = "0x40005C5")]
	private NotifyCollectionChangedAction _action; //Field offset: 0x10
	[FieldOffset(Offset = "0x18")]
	[Token(Token = "0x40005C6")]
	private IList _newItems; //Field offset: 0x18
	[FieldOffset(Offset = "0x20")]
	[Token(Token = "0x40005C7")]
	private IList _oldItems; //Field offset: 0x20
	[FieldOffset(Offset = "0x28")]
	[Token(Token = "0x40005C8")]
	private int _newStartingIndex; //Field offset: 0x28
	[FieldOffset(Offset = "0x2C")]
	[Token(Token = "0x40005C9")]
	private int _oldStartingIndex; //Field offset: 0x2C

	[Address(RVA = "0x1742F84", Offset = "0x1742F84", Length = "0x134")]
	[Token(Token = "0x60009B4")]
	public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action) { }

	[Address(RVA = "0x1745F7C", Offset = "0x1745F7C", Length = "0x1F0")]
	[Token(Token = "0x60009B5")]
	public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object changedItem, int index) { }

	[Address(RVA = "0x1746184", Offset = "0x1746184", Length = "0x1D8")]
	[Token(Token = "0x60009B6")]
	public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, object newItem, object oldItem, int index) { }

	[Address(RVA = "0x17463A0", Offset = "0x17463A0", Length = "0x1B0")]
	[Token(Token = "0x60009B7")]
	public NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex) { }

	[Address(RVA = "0x1745EF8", Offset = "0x1745EF8", Length = "0x84")]
	[Token(Token = "0x60009B9")]
	private void InitializeAdd(NotifyCollectionChangedAction action, IList newItems, int newStartingIndex) { }

	[Address(RVA = "0x174616C", Offset = "0x174616C", Length = "0x18")]
	[Token(Token = "0x60009B8")]
	private void InitializeAddOrRemove(NotifyCollectionChangedAction action, IList changedItems, int startingIndex) { }

	[Address(RVA = "0x174635C", Offset = "0x174635C", Length = "0x44")]
	[Token(Token = "0x60009BB")]
	private void InitializeMoveOrReplace(NotifyCollectionChangedAction action, IList newItems, IList oldItems, int startingIndex, int oldStartingIndex) { }

	[Address(RVA = "0x1746550", Offset = "0x1746550", Length = "0x84")]
	[Token(Token = "0x60009BA")]
	private void InitializeRemove(NotifyCollectionChangedAction action, IList oldItems, int oldStartingIndex) { }

}

