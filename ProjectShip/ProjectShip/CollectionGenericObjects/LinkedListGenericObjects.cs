using System.Collections.Generic;

namespace ProjectShip.CollectionGenericObjects;

/// <summary>
/// Параметризованный набор объектов на основе LinkedList<T>
/// </summary>
/// <typeparam name="T">Параметр: ограничение - ссылочный тип</typeparam>
public class LinkedListGenericObjects<T> : ICollectionGenericObjects<T> where T : class
{
	/// <summary>
	/// Связный список объектов, которые храним
	/// </summary>
	private readonly LinkedList<T> _collection;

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
	public LinkedListGenericObjects()
	{
		_collection = [];
		_maxCount = 0;
	}

	/// <summary>
	/// Получение узла по позиции
	/// </summary>
	private LinkedListNode<T>? GetNodeAt(int position)
	{
		if (position < 0 || position >= _collection.Count)
		{
			return null;
		}

		var current = _collection.First;
		for (int i = 0; i < position; i++)
		{
			current = current?.Next;
		}
		return current;
	}

	public T? GetObject(int position)
	{
		// проверка, что позиция не выходит за границы списка
		var node = GetNodeAt(position);
		return node is not null ? node.Value : null;
	}

	public bool InsertObject(T obj)
	{
		// проверка, что коллекция еще не заполнена
		if (_maxCount > 0 && _collection.Count >= _maxCount)
		{
			return false;
		}

		// вставка в начало
		_collection.AddFirst(obj);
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

		// вставка в начало
		if (position == 0)
		{
			_collection.AddFirst(obj);
			return true;
		}

		// вставка в конец
		if (position == _collection.Count)
		{
			_collection.AddLast(obj);
			return true;
		}

		// вставка в середину - находим узел на текущей позиции и вставляем перед ним
		var node = GetNodeAt(position);
		if (node is not null)
		{
			_collection.AddBefore(node, obj);
			return true;
		}

		return false;
	}

	public bool RemoveObject(int position)
	{
		// проверка, что позиция не выходит за границы списка
		var node = GetNodeAt(position);
		if (node is null)
		{
			return false;
		}

		// удаление элемента
		_collection.Remove(node);
		return true;
	}
}