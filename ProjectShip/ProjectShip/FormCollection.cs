using ProjectShip.CollectionGenericObjects;
using ProjectShip.Drawings;
using ProjectShip.Entities;

namespace ProjectShip;

public partial class FormCollection : Form
{
	private readonly AbstractCompany _company;

	public FormCollection()
	{
		InitializeComponent();
		_company = new DockCompany(pictureBoxDocks.Width, pictureBoxDocks.Height,
			new MassiveGenericObjects<DrawingShip>());
		RefreshDisplay();
	}

	private void RefreshDisplay()
	{
		pictureBoxDocks.Image = _company.Show();
		UpdateCountLabel();
	}

	private void UpdateCountLabel()
	{
		labelCount.Text = $"Кораблей в доках: {_company.Count}";
	}

	private static Color GetColor(Random random, string title)
	{
		ColorDialog dialog = new ColorDialog();

		try
		{
			var titleProperty = typeof(ColorDialog).GetProperty("Title");
			if (titleProperty != null)
				titleProperty.SetValue(dialog, title);
			else
			{
				var textProperty = typeof(ColorDialog).GetProperty("Text");
				textProperty?.SetValue(dialog, title);
			}
		}
		catch { }

		if (dialog.ShowDialog() == DialogResult.OK)
			return dialog.Color;

		return Color.FromArgb(random.Next(0, 256), random.Next(0, 256), random.Next(0, 256));
	}

	private void CreateAndAddObjectToCollection(bool isBattleship)
	{
		Random random = new();
		DrawingShip? ship = null;

		int speed = random.Next(100, 300);
		double weight = random.Next(1000, 3000);
		int deckCount = random.Next(1, 4);

		if (isBattleship)
		{
			// Линкор: цвет корпуса (он же цвет рубки) + дополнительный цвет
			Color bodyColor = GetColor(random, "Выберите цвет линкора (корпус и рубка)");
			Color additionalColor = GetColor(random, "Выберите дополнительный цвет линкора");
			ship = new DrawingBattleship(speed, weight, bodyColor, deckCount, additionalColor);
		}
		else
		{
			// Обычный корабль: только цвет рубки (корпус серый)
			Color bridgeColor = GetColor(random, "Выберите цвет рубки корабля");
			ship = new DrawingShip(speed, weight, bridgeColor, deckCount);
		}

		if (ship is not null && _company + ship)
		{
			string typeName = isBattleship ? "Линкор" : "Корабль";
			MessageBox.Show($"{typeName} добавлен в доки!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
			RefreshDisplay();
		}
		else
		{
			MessageBox.Show("Не удалось добавить корабль. Доки переполнены!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void ButtonAddShip_Click(object sender, EventArgs e) => CreateAndAddObjectToCollection(false);
	private void ButtonAddBattleship_Click(object sender, EventArgs e) => CreateAndAddObjectToCollection(true);

	private void ButtonRemoveShip_Click(object sender, EventArgs e)
	{
		if (!int.TryParse(textBoxPosition.Text, out int position) || position < 1)
		{
			MessageBox.Show("Введите корректный номер позиции (начиная с 1)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		int index = position - 1;

		if (MessageBox.Show($"Удалить корабль с позиции {position}?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
			return;

		if (_company - index)
		{
			MessageBox.Show("Корабль удален из доков!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
			RefreshDisplay();
		}
		else
		{
			MessageBox.Show("Не удалось удалить корабль. Проверьте позицию.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	private void ButtonTransfer_Click(object sender, EventArgs e)
	{
		DrawingShip? ship = _company.GetRandomObject();
		if (ship is null)
		{
			MessageBox.Show("В доках нет кораблей для передачи!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		FormShip formShip = new();
		formShip.SetDrawingShip(ship);
		formShip.ShowDialog();
		RefreshDisplay();
	}

	private void ButtonRefresh_Click(object sender, EventArgs e) => RefreshDisplay();
}