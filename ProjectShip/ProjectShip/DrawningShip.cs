using System;

namespace ProjectShip;

/// <summary>
/// Класс, отвечающий за прорисовку и перемещение объекта-сущности
/// </summary>
public class DrawingShip
{
	/// <summary>
	/// Класс-сущность
	/// </summary>
	private EntityShip? _entityShip;

	/// <summary>
	/// Левая координата прорисовки корабля
	/// </summary>
	private int? _startPosX;

	/// <summary>
	/// Верхняя координата прорисовки корабля
	/// </summary>
	private int? _startPosY;

	/// <summary>
	/// Ширина прорисовки корабля
	/// </summary>
	private readonly int _drawningShipWidth = 110;

	/// <summary>
	/// Высота прорисовки корабля
	/// </summary>
	private readonly int _drawningShipHeight = 50;

	/// <summary>
	/// Левая координата прорисовки корабля
	/// </summary>
	public int? PosX => _startPosX;

	/// <summary>
	/// Верхняя координата прорисовки корабля
	/// </summary>
	public int? PosY => _startPosY;

	/// <summary>
	/// Шаг перемещения
	/// </summary>
	public double? ShipStep => _entityShip?.Step;

	/// <summary>
	/// Ширина прорисовки корабля
	/// </summary>
	public int DrawingShipWidth => _drawningShipWidth;

	/// <summary>
	/// Высота прорисовки корабля
	/// </summary>
	public int DrawingShipHeight => _drawningShipHeight;

	/// <summary>
	/// Инициализация свойств
	/// </summary>
	/// <param name="speed">Скорость</param>
	/// <param name="weight">Вес корабля</param>
	/// <param name="bodyColor">Основной цвет</param>
	/// <param name="deckCount">Количество палуб</param>
	public void Init(int speed, double weight, Color bodyColor, int deckCount)
	{
		_entityShip = new EntityShip();
		_entityShip.Init(speed, weight, bodyColor, deckCount);
		_startPosX = null;
		_startPosY = null;
	}

	/// <summary>
	/// Установка позиции
	/// </summary>
	/// <param name="x">Координата X</param>
	/// <param name="y">Координата Y</param>
	public void SetPosition(int x, int y)
	{
		_startPosX = x;
		_startPosY = y;
	}

	/// <summary>
	/// Сдвиг изображения влево
	/// </summary>
	public void MoveLeft()
	{
		if (_entityShip is null || !_startPosX.HasValue)
		{
			return;
		}

		_startPosX -= (int)_entityShip.Step;
	}

	/// <summary>
	/// Сдвиг изображения вправо
	/// </summary>
	public void MoveRight()
	{
		if (_entityShip is null || !_startPosX.HasValue)
		{
			return;
		}

		_startPosX += (int)_entityShip.Step;
	}

	/// <summary>
	/// Сдвиг изображения вверх
	/// </summary>
	public void MoveUp()
	{
		if (_entityShip is null || !_startPosY.HasValue)
		{
			return;
		}

		_startPosY -= (int)_entityShip.Step;
	}

	/// <summary>
	/// Сдвиг изображения вниз
	/// </summary>
	public void MoveDown()
	{
		if (_entityShip is null || !_startPosY.HasValue)
		{
			return;
		}

		_startPosY += (int)_entityShip.Step;
	}

	/// <summary>
	/// Прорисовка объекта
	/// </summary>
	/// <param name="g"></param>
	/// <summary>
	/// Прорисовка объекта
	/// </summary>
	/// <param name="g"></param>
	public void DrawTransport(Graphics g)
	{
		if (_entityShip is null || !_startPosX.HasValue || !_startPosY.HasValue)
		{
			return;
		}

		int x = _startPosX.Value;
		int y = _startPosY.Value;

		using (Pen blackPen = new Pen(Color.Black, 1.5f))
		{
			// Корпус корабля 
			Point[] hullPoints = new Point[]
			{
			new Point(x + 20, y + 50),
			new Point(x + 0, y + 35),
			new Point(x + 105, y + 35),
			new Point(x + 85, y + 50)
			};

			using (SolidBrush hullBrush = new SolidBrush(Color.Gray))
			{
				g.FillPolygon(hullBrush, hullPoints);
				g.DrawPolygon(blackPen, hullPoints);
			}

			// УСЛОЖНЕННАЯ ЧАСТЬ: отображение количества палуб
			if (_entityShip.DeckCount > 1)
			{
				using (Pen deckPen = new Pen(Color.SaddleBrown, 1.5f))
				{
					// Вторая палуба (линия на корпусе)
					g.DrawLine(deckPen, x + 15, y + 45, x + 100, y + 45);

					if (_entityShip.DeckCount > 2)
					{
						// Третья палуба (еще одна линия)
						g.DrawLine(deckPen, x + 20, y + 40, x + 95, y + 40);
					}
				}
			}

			// Рубка 
			Rectangle superstructure = new Rectangle(x + 35, y + 22, 40, 18);
			using (SolidBrush superBrush = new SolidBrush(Color.DarkOliveGreen))
			{
				g.FillRectangle(superBrush, superstructure);
				g.DrawRectangle(blackPen, superstructure);
			}

			// Башня 
			Rectangle turret = new Rectangle(x + 75, y + 28, 18, 10);
			using (SolidBrush turretBrush = new SolidBrush(Color.DarkGreen))
			{
				g.FillEllipse(turretBrush, turret);
				g.DrawEllipse(blackPen, turret);
			}

			// Пушка 
			using (Pen gunPen = new Pen(Color.Black, 2f))
			{
				g.DrawLine(gunPen, x + 93, y + 33, x + 110, y + 33);
			}

			// Мачта 
			using (Pen mastPen = new Pen(Color.Brown, 2f))
			{
				g.DrawLine(mastPen, x + 50, y + 22, x + 50, y + 0);
			}

			// Флаг 
			Point[] flagPoints = new Point[]
			{
			new Point(x + 50, y + 2),
			new Point(x + 63, y + 5),
			new Point(x + 50, y + 8)
			};
			using (SolidBrush flagBrush = new SolidBrush(Color.Red))
			{
				g.FillPolygon(flagBrush, flagPoints);
			}

			// Труба 
			Rectangle chimney = new Rectangle(x + 62, y + 12, 8, 15);
			using (SolidBrush chimneyBrush = new SolidBrush(Color.DarkGray))
			{
				g.FillRectangle(chimneyBrush, chimney);
				g.DrawRectangle(blackPen, chimney);
			}

			// Иллюминаторы 
			using (SolidBrush windowBrush = new SolidBrush(Color.Yellow))
			{
				int[] xPositions = { 28, 45, 62, 79 };
				foreach (int xOffset in xPositions)
				{
					Rectangle window = new Rectangle(x + xOffset, y + 43, 4, 4);
					g.FillEllipse(windowBrush, window);
					g.DrawEllipse(blackPen, window);
				}
			}
		}
	}
}