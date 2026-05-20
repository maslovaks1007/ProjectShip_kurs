using ProjectShip.CollectionGenericObjects;
using ProjectShip.Drawings;

namespace ProjectShip;

public partial class FormCollection : Form
{
	/// <summary>
	/// Текущая выбранная компания
	/// </summary>
	private AbstractCompany? _currentCompany;

	/// <summary>
	/// Хранилище компаний
	/// </summary>
	private readonly StorageCompanies _storageCompanies;

	public FormCollection()
	{
		InitializeComponent();
		_storageCompanies = new StorageCompanies();

		// Инициализация выпадающего списка типов коллекций
		comboBoxCollectionType.Items.Clear();
		comboBoxCollectionType.Items.Add("Массив (Array)");
		comboBoxCollectionType.Items.Add("Список (List)");
		comboBoxCollectionType.Items.Add("Связный список (LinkedList)");
		comboBoxCollectionType.DropDownStyle = ComboBoxStyle.DropDownList;
		comboBoxCollectionType.SelectedIndex = 0;

		RefreshListBoxItems();
	}

	private void RefreshDisplay()
	{
		if (_currentCompany is not null)
		{
			pictureBoxDocks.Image = _currentCompany.Show();
			labelCount.Text = $"Кораблей в доках: {_currentCompany.Count}";
		}
		else
		{
			pictureBoxDocks.Image = null;
			labelCount.Text = "Кораблей в доках: 0 (компания не выбрана)";
		}
	}

	private void RefreshListBoxItems()
	{
		listBoxCompanies.Items.Clear();
		foreach (string key in _storageCompanies.StorageKeys)
		{
			listBoxCompanies.Items.Add(key);
		}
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
		if (_currentCompany is null)
		{
			MessageBox.Show("Сначала выберите компанию из списка!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		Random random = new();
		DrawingShip? ship = null;

		int speed = random.Next(100, 300);
		double weight = random.Next(1000, 3000);
		int deckCount = random.Next(1, 4);

		if (isBattleship)
		{
			Color bodyColor = GetColor(random, "Выберите цвет линкора");
			Color additionalColor = GetColor(random, "Выберите дополнительный цвет линкора");
			ship = new DrawingBattleship(speed, weight, bodyColor, deckCount, additionalColor);
		}
		else
		{
			Color bridgeColor = GetColor(random, "Выберите цвет рубки корабля");
			ship = new DrawingShip(speed, weight, bridgeColor, deckCount);
		}

		if (ship is not null && _currentCompany + ship)
		{
			MessageBox.Show("Корабль добавлен в доки!", "Успех",
				MessageBoxButtons.OK, MessageBoxIcon.Information);
			RefreshDisplay();
		}
		else
		{
			MessageBox.Show("Не удалось добавить корабль. Доки переполнены!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	// ==================== ОБРАБОТЧИКИ КНОПОК ====================

	/// <summary>
	/// Добавление компании в хранилище
	/// </summary>
	private void ButtonCompanyAdd_Click(object sender, EventArgs e)
	{
		if (string.IsNullOrEmpty(textBoxCompanyName.Text))
		{
			MessageBox.Show("Введите название компании!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		CollectionType collectionType = comboBoxCollectionType.SelectedIndex switch
		{
			0 => CollectionType.Massive,
			1 => CollectionType.List,
			2 => CollectionType.LinkedList,
			_ => CollectionType.None
		};

		if (collectionType == CollectionType.None)
		{
			MessageBox.Show("Выберите тип коллекции!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		_storageCompanies.AddCompany(textBoxCompanyName.Text, collectionType,
			pictureBoxDocks.Width, pictureBoxDocks.Height);

		RefreshListBoxItems();
		textBoxCompanyName.Clear();

		MessageBox.Show("Компания добавлена в хранилище!", "Успех",
			MessageBoxButtons.OK, MessageBoxIcon.Information);
	}

	/// <summary>
	/// Удаление выбранной компании из хранилища
	/// </summary>
	private void ButtonCompanyDel_Click(object sender, EventArgs e)
	{
		if (listBoxCompanies.SelectedIndex < 0)
		{
			MessageBox.Show("Выберите компанию для удаления!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		string selectedCompany = listBoxCompanies.SelectedItem.ToString()!;

		if (MessageBox.Show($"Удалить компанию \"{selectedCompany}\"?", "Подтверждение",
			MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
		{
			_storageCompanies.DelCompany(selectedCompany);

			if (_currentCompany is not null && _storageCompanies[selectedCompany] is null)
			{
				_currentCompany = null;
			}

			RefreshListBoxItems();
			RefreshDisplay();
		}
	}

	/// <summary>
	/// Выбор компании из списка
	/// </summary>
	private void ListBoxCompanies_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (listBoxCompanies.SelectedIndex < 0)
		{
			_currentCompany = null;
			RefreshDisplay();
			return;
		}

		string selectedName = listBoxCompanies.SelectedItem.ToString()!;
		_currentCompany = _storageCompanies[selectedName];
		RefreshDisplay();
	}

	/// <summary>
	/// Добавление обычного корабля
	/// </summary>
	private void ButtonAddShip_Click(object sender, EventArgs e) => CreateAndAddObjectToCollection(false);

	/// <summary>
	/// Добавление линкора
	/// </summary>
	private void ButtonAddBattleship_Click(object sender, EventArgs e) => CreateAndAddObjectToCollection(true);

	/// <summary>
	/// Удаление корабля по позиции
	/// </summary>
	private void ButtonRemoveShip_Click(object sender, EventArgs e)
	{
		if (_currentCompany is null)
		{
			MessageBox.Show("Сначала выберите компанию из списка!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		if (!int.TryParse(textBoxPosition.Text, out int position) || position < 1)
		{
			MessageBox.Show("Введите корректный номер позиции (начиная с 1)", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		int index = position - 1;

		if (MessageBox.Show($"Удалить корабль с позиции {position}?", "Подтверждение",
			MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
			return;

		if (_currentCompany - index)
		{
			MessageBox.Show("Корабль удален из доков!", "Успех",
				MessageBoxButtons.OK, MessageBoxIcon.Information);
			RefreshDisplay();
		}
		else
		{
			MessageBox.Show("Не удалось удалить корабль. Проверьте позицию.", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
	}

	/// <summary>
	/// Передача случайного корабля на тестовую форму
	/// </summary>
	private void ButtonTransfer_Click(object sender, EventArgs e)
	{
		if (_currentCompany is null)
		{
			MessageBox.Show("Сначала выберите компанию из списка!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		DrawingShip? ship = _currentCompany.GetRandomObject();
		if (ship is null)
		{
			MessageBox.Show("В доках нет кораблей для передачи!", "Ошибка",
				MessageBoxButtons.OK, MessageBoxIcon.Warning);
			return;
		}

		FormShip formShip = new();
		formShip.SetDrawingShip(ship);
		formShip.ShowDialog();
		RefreshDisplay();
	}

	/// <summary>
	/// Обновление отображения
	/// </summary>
	private void ButtonRefresh_Click(object sender, EventArgs e) => RefreshDisplay();
}