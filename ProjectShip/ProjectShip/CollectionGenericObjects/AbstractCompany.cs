using ProjectShip.Drawings;

namespace ProjectShip.CollectionGenericObjects;

/// <summary>
/// Абстракция компании (Доки)
/// </summary>
public abstract class AbstractCompany
{
	protected readonly int _placesSizeWidth;
	protected readonly int _placesSizeHeight;
	protected readonly int _pictureWidth;
	protected readonly int _pictureHeight;
	protected ICollectionGenericObjects<DrawingShip> _collection;

	public AbstractCompany(int pictureWidth, int pictureHeight, int placesSizeWidth, int placesSizeHeight, ICollectionGenericObjects<DrawingShip> collection)
	{
		_pictureWidth = pictureWidth;
		_pictureHeight = pictureHeight;
		_placesSizeWidth = placesSizeWidth;
		_placesSizeHeight = placesSizeHeight;
		_collection = collection;
		_collection.MaxCount = CalcMaxCount();  // Устанавливаем максимальное количество
	}

	/// <summary>
	/// Публичное свойство для получения количества объектов в коллекции
	/// </summary>
	public int Count => _collection.CountObjects;

	/// <summary>
	/// Получение максимального количества мест
	/// </summary>
	public int MaxCount => _collection.MaxCount;

	public static bool operator +(AbstractCompany company, DrawingShip ship) => company._collection.InsertObject(ship);
	public static bool operator -(AbstractCompany company, int position) => company._collection.RemoveObject(position);

	public DrawingShip? GetRandomObject()
	{
		Random random = new();
		int maxCount = _collection.CountObjects;
		if (maxCount == 0) return null;

		// Собираем все не-null объекты
		var nonNullObjects = new List<DrawingShip>();
		for (int i = 0; i < _collection.MaxCount; i++)
		{
			var obj = _collection.GetObject(i);
			if (obj != null)
				nonNullObjects.Add(obj);
		}

		if (nonNullObjects.Count == 0) return null;

		int randomIndex = random.Next(0, nonNullObjects.Count);
		return nonNullObjects[randomIndex];
	}

	public Bitmap? Show()
	{
		Bitmap bitmap = new(_pictureWidth, _pictureHeight);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			DrawBackground(graphics);
			DrawObjects(graphics);
		}
		return bitmap;
	}

	protected abstract void DrawBackground(Graphics g);
	protected abstract void DrawObjects(Graphics g);

	private int CalcMaxCount()
	{
		int cols = (int)Math.Truncate((double)_pictureWidth / _placesSizeWidth);
		int rows = (int)Math.Truncate((double)_pictureHeight / _placesSizeHeight);
		return cols * rows;
	}

	protected int GetRowsCount() => (int)Math.Truncate((double)_pictureHeight / _placesSizeHeight);
	protected int GetColsCount() => (int)Math.Truncate((double)_pictureWidth / _placesSizeWidth);
}