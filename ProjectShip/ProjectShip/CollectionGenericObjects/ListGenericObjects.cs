namespace ProjectShip.CollectionGenericObjects;

/// <summary>
/// Параметризованный набор объектов на основе List<T>
/// </summary>
/// <typeparam name="T">Параметр: ограничение - ссылочный тип</typeparam>
public class ListGenericObjects<T> : ICollectionGenericObjects<T> where T : class
{
	/// <summary>
	/// Список объектов, которые храним
	/// </summary>
	private readonly List<T> _collection;

	/// <summary>
	/// Максимально допустимое число объектов в списке
	/// </summary>
	private int _maxCount;

	public int CountObjects => _collection.Count;

	public int MaxCount
	{
		get => _maxCount;
		set
		{
			if (value > 0)
			{
				_maxCount = value;
			}
		}
	}

	/// <summary>
	/// Конструктор
	/// </summary>
	public ListGenericObjects()
	{
		_collection = [];
		_maxCount = 0;
	}

	public T? GetObject(int position)
	{
		// проверка, что позиция не выходит за границы списка
		if (position < 0 || position >= _collection.Count)
		{
			return null;
		}
		return _collection[position];
	}

	public bool InsertObject(T obj)
	{
		// проверка, что коллекция еще не заполнена
		if (_maxCount > 0 && _collection.Count >= _maxCount)
		{
			return false;
		}

		// вставка в конец списка
		_collection.Add(obj);
		return true;
	}

	public bool InsertObject(T obj, int position)
	{
		// проверка, что позиция не выходит за границы списка
		if (position < 0 || position > _collection.Count)
		{
			return false;
		}

		// проверка, что коллекция еще не заполнена
		if (_maxCount > 0 && _collection.Count >= _maxCount)
		{
			return false;
		}

		// вставка на указанную позицию
		_collection.Insert(position, obj);
		return true;
	}

	public bool RemoveObject(int position)
	{
		// проверка, что позиция не выходит за границы списка
		if (position < 0 || position >= _collection.Count)
		{
			return false;
		}

		// удаление элемента
		_collection.RemoveAt(position);
		return true;
	}
}