using ProjectShip.Drawings;

namespace ProjectShip.CollectionGenericObjects;

/// <summary>
/// Реализация компании – Доки (для линкоров и кораблей)
/// Направление вывода: Вправо, вверх
/// Нумерация: первый номер в левом нижнем углу, увеличение вправо
/// </summary>
public class DockCompany : AbstractCompany
{
	public DockCompany(int pictureWidth, int pictureHeight, ICollectionGenericObjects<DrawingShip> collection)
		: base(pictureWidth, pictureHeight, 150, 80, collection)
	{
	}

	protected override void DrawBackground(Graphics g)
	{
		using (Pen dockPen = new Pen(Color.LightBlue, 2f))
		using (SolidBrush waterBrush = new SolidBrush(Color.LightSteelBlue))
		{
			g.FillRectangle(waterBrush, 0, 0, _pictureWidth, _pictureHeight);

			int cols = GetColsCount();
			int rows = GetRowsCount();

			// Рисуем линии сетки
			for (int i = 0; i <= cols; i++)
				g.DrawLine(dockPen, i * _placesSizeWidth, 0, i * _placesSizeWidth, _pictureHeight);

			for (int i = 0; i <= rows; i++)
				g.DrawLine(dockPen, 0, i * _placesSizeHeight, _pictureWidth, i * _placesSizeHeight);

			// Номера мест
			using (SolidBrush textBrush = new SolidBrush(Color.DarkBlue))
			using (Font font = new Font("Arial", 10, FontStyle.Bold))
			{
				for (int row = rows - 1; row >= 0; row--)  // Снизу вверх
				{
					for (int col = 0; col < cols; col++)   // Слева направо
					{
						// Номер места
						int number = (rows - 1 - row) * cols + col + 1;
						int x = col * _placesSizeWidth + _placesSizeWidth / 2 - 8;
						int y = row * _placesSizeHeight + _placesSizeHeight / 2 - 8;

						// Рисуем кружок для номера
						g.FillEllipse(new SolidBrush(Color.White), x - 2, y - 2, 20, 20);
						g.DrawEllipse(dockPen, x - 2, y - 2, 20, 20);
						g.DrawString(number.ToString(), font, textBrush, x, y);
					}
				}
			}
		}
	}

	protected override void DrawObjects(Graphics g)
	{
		int cols = GetColsCount();
		int rows = GetRowsCount();

		// Проходим по ВСЕМ позициям в массиве (включая пустые)
		for (int position = 0; position < _collection.MaxCount; position++)
		{
			DrawingShip? ship = _collection.GetObject(position);
			if (ship is null) continue;  // Если на позиции нет корабля - пропускаем

			// Расчет позиции в сетке: сначала заполняем нижний ряд, затем выше
			int col = position % cols;
			int row = rows - 1 - (position / cols);

			// Проверка, что позиция не выходит за пределы сетки
			if (col >= cols || row < 0 || row >= rows) continue;

			int x = col * _placesSizeWidth;
			int y = row * _placesSizeHeight;

			int originalX = ship.PosX ?? 0;
			int originalY = ship.PosY ?? 0;

			ship.SetPosition(x, y);
			ship.DrawTransport(g);
			ship.SetPosition(originalX, originalY);
		}
	}
}