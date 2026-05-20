namespace ProjectShip.CollectionGenericObjects;

/// <summary>
/// Тип коллекции для хранения объектов
/// </summary>
public enum CollectionType
{
	None = 0,
	Massive = 1,      // Массив
	List = 2,         // List<T>
	LinkedList = 3    // LinkedList<T>
}