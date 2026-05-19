namespace ProjectShip.CollectionGenericObjects;

/// <summary>
/// Параметризованный набор объектов на основе массива
/// </summary>
/// <typeparam name="T">Параметр: ограничение - ссылочный тип</typeparam>
public class MassiveGenericObjects<T> : ICollectionGenericObjects<T> where T : class
{
	private T?[] _collection = [];

	public int CountObjects
	{
		get
		{
			int count = 0;
			for (int i = 0; i < _collection.Length; i++)
				if (_collection[i] is not null) count++;
			return count;
		}
	}

	public int MaxCount
	{
		get => _collection.Length;
		set { if (value > 0) Array.Resize(ref _collection, value); }
	}

	public MassiveGenericObjects() => _collection = [];

	public T? GetObject(int position)
	{
		if (position < 0 || position >= _collection.Length) return null;
		return _collection[position];
	}

	public bool InsertObject(T obj) => InsertObject(obj, 0);

	public bool InsertObject(T obj, int position)
	{
		if (obj is null) return false;
		if (position < 0 || position >= _collection.Length) return false;

		// Если место пустое - вставляем
		if (_collection[position] is null)
		{
			_collection[position] = obj;
			return true;
		}

		// Ищем свободное место СПРАВА
		for (int i = position + 1; i < _collection.Length; i++)
			if (_collection[i] is null) { _collection[i] = obj; return true; }

		// Ищем свободное место СЛЕВА
		for (int i = position - 1; i >= 0; i--)
			if (_collection[i] is null) { _collection[i] = obj; return true; }

		return false;
	}

	public bool RemoveObject(int position)
	{
		// Проверка границ
		if (position < 0 || position >= _collection.Length) return false;

		// Если на позиции есть объект - удаляем (просто присваиваем null)
		if (_collection[position] is not null)
		{
			_collection[position] = null;
			return true;
		}

		return false; 
	}
}