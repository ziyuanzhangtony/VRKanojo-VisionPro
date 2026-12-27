using System;
using System.Collections;
using System.Collections.Generic;

namespace UIWidgets
{
	public interface IObservableList<T> : IDisposable, IEnumerable, IList<T>, ICollection<T>, IEnumerable<T>, ICollectionChanged, ICollectionItemChanged, IObservable
	{
		void BeginUpdate();

		void EndUpdate();
	}
}
