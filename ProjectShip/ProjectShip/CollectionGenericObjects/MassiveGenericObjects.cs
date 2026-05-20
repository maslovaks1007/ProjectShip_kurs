namespace ProjectShip.CollectionGenericObjects;

public class MassiveGenericObjects<T> : ICollectionGenericObjects<T> where T : class
{
	private T?[] _collection = [];

	public int CountObjects => _collection.Count(x => x is not null);

	public int MaxCount
	{
		get => _collection.Length;
		set { if (value > 0) Array.Resize(ref _collection, value); }
	}

	public MassiveGenericObjects() => _collection = [];

	public T? GetObject(int position) => (position >= 0 && position < _collection.Length) ? _collection[position] : null;

	public bool InsertObject(T obj) => InsertObject(obj, 0);

	public bool InsertObject(T obj, int position)
	{
		if (obj is null || position < 0 || position >= _collection.Length) return false;

		if (_collection[position] is null)
		{
			_collection[position] = obj;
			return true;
		}

		for (int i = position + 1; i < _collection.Length; i++)
			if (_collection[i] is null) { _collection[i] = obj; return true; }

		for (int i = position - 1; i >= 0; i--)
			if (_collection[i] is null) { _collection[i] = obj; return true; }

		return false;
	}

	public bool RemoveObject(int position)
	{
		if (position < 0 || position >= _collection.Length) return false;
		if (_collection[position] is not null)
		{
			_collection[position] = null;
			return true;
		}
		return false;
	}
}