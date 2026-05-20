using ProjectShip.Drawings;

namespace ProjectShip.CollectionGenericObjects;

/// <summary>
/// Класс-хранилище компаний
/// </summary>
public class StorageCompanies
{
	/// <summary>
	/// Словарь (хранилище) с компаниями
	/// </summary>
	private readonly Dictionary<string, AbstractCompany> _companies;

	/// <summary>
	/// Возвращение списка названий компаний
	/// </summary>
	public List<string> StorageKeys => [.. _companies.Keys];

	/// <summary>
	/// Конструктор
	/// </summary>
	public StorageCompanies()
	{
		_companies = [];
	}

	/// <summary>
	/// Добавление компании в хранилище
	/// </summary>
	/// <param name="name">Название коллекции</param>
	/// <param name="collectionType">тип коллекции</param>
	/// <param name="pictureWidth">Ширина окна</param>
	/// <param name="pictureHeight">Высота окна</param>
	public void AddCompany(string name, CollectionType collectionType, int pictureWidth, int pictureHeight)
	{
		// генерируем имя с указанием типа коллекции
		string typeName = collectionType switch
		{
			CollectionType.Massive => "Массив",
			CollectionType.List => "Список",
			CollectionType.LinkedList => "Связный список",
			_ => "Неизвестный"
		};

		string fullName = $"{name} ({typeName})";

		// проверяем, что в словаре нет записи с таким ключом
		if (_companies.ContainsKey(fullName))
		{
			return;
		}

		// создаем коллекцию нужного типа
		ICollectionGenericObjects<DrawingShip> collection = collectionType switch
		{
			CollectionType.Massive => new MassiveGenericObjects<DrawingShip>(),
			CollectionType.List => new ListGenericObjects<DrawingShip>(),
			CollectionType.LinkedList => new LinkedListGenericObjects<DrawingShip>(),
			_ => new MassiveGenericObjects<DrawingShip>()
		};

		// создаем компанию (Доки)
		var company = new DockCompany(pictureWidth, pictureHeight, collection);

		// добавляем запись в словарь
		_companies.Add(fullName, company);
	}

	/// <summary>
	/// Удаление компании
	/// </summary>
	/// <param name="name">Название коллекции</param>
	public void DelCompany(string name)
	{
		// если название не пустое и в словаре есть запись с таким названием – удаляем
		if (!string.IsNullOrEmpty(name) && _companies.ContainsKey(name))
		{
			_companies.Remove(name);
		}
	}

	/// <summary>
	/// Доступ к компании через индексатор
	/// </summary>
	/// <param name="name">Название компании</param>
	/// <returns>Компания</returns>
	public AbstractCompany? this[string name]
	{
		get
		{
			// если название не пустое, пытаемся получить компанию из словаря
			if (!string.IsNullOrEmpty(name) && _companies.TryGetValue(name, out var company))
			{
				return company;
			}
			return null;
		}
	}

	/// <summary>
	/// Проверка существования компании
	/// </summary>
	public bool Contains(string name) => _companies.ContainsKey(name);
}