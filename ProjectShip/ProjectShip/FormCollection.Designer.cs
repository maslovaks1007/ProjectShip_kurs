namespace ProjectShip;

partial class FormCollection
{
	private System.ComponentModel.IContainer components = null;

	protected override void Dispose(bool disposing)
	{
		if (disposing && (components != null)) components.Dispose();
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		pictureBoxDocks = new PictureBox();
		panelControls = new Panel();

		// Группа для работы с хранилищем компаний
		groupBoxStorage = new GroupBox();
		labelCompanyName = new Label();
		textBoxCompanyName = new TextBox();
		labelCollectionType = new Label();
		comboBoxCollectionType = new ComboBox();
		buttonCompanyAdd = new Button();
		buttonCompanyDel = new Button();
		listBoxCompanies = new ListBox();

		// Группа для работы с кораблями
		groupBoxShips = new GroupBox();
		buttonAddShip = new Button();
		buttonAddBattleship = new Button();
		buttonRemoveShip = new Button();
		buttonTransfer = new Button();
		buttonRefresh = new Button();
		labelPosition = new Label();
		textBoxPosition = new TextBox();
		labelCount = new Label();

		((System.ComponentModel.ISupportInitialize)pictureBoxDocks).BeginInit();
		groupBoxStorage.SuspendLayout();
		groupBoxShips.SuspendLayout();
		panelControls.SuspendLayout();
		SuspendLayout();

		// pictureBoxDocks
		pictureBoxDocks.Dock = DockStyle.Fill;
		pictureBoxDocks.Location = new Point(0, 0);
		pictureBoxDocks.Name = "pictureBoxDocks";
		pictureBoxDocks.Size = new Size(800, 600);
		pictureBoxDocks.TabIndex = 0;
		pictureBoxDocks.TabStop = false;

		// panelControls
		panelControls.Dock = DockStyle.Right;
		panelControls.Location = new Point(800, 0);
		panelControls.Name = "panelControls";
		panelControls.Size = new Size(350, 600);
		panelControls.TabIndex = 1;

		// groupBoxStorage
		groupBoxStorage.Controls.Add(labelCompanyName);
		groupBoxStorage.Controls.Add(textBoxCompanyName);
		groupBoxStorage.Controls.Add(labelCollectionType);
		groupBoxStorage.Controls.Add(comboBoxCollectionType);
		groupBoxStorage.Controls.Add(buttonCompanyAdd);
		groupBoxStorage.Controls.Add(buttonCompanyDel);
		groupBoxStorage.Controls.Add(listBoxCompanies);
		groupBoxStorage.Location = new Point(10, 10);
		groupBoxStorage.Name = "groupBoxStorage";
		groupBoxStorage.Size = new Size(330, 250);
		groupBoxStorage.TabIndex = 0;
		groupBoxStorage.TabStop = false;
		groupBoxStorage.Text = "Управление компаниями";

		labelCompanyName.Location = new Point(10, 25);
		labelCompanyName.Size = new Size(100, 25);
		labelCompanyName.Text = "Название:";

		textBoxCompanyName.Location = new Point(120, 22);
		textBoxCompanyName.Size = new Size(200, 27);
		textBoxCompanyName.TabIndex = 1;

		labelCollectionType.Location = new Point(10, 55);
		labelCollectionType.Size = new Size(100, 25);
		labelCollectionType.Text = "Тип коллекции:";

		comboBoxCollectionType.Location = new Point(120, 52);
		comboBoxCollectionType.Size = new Size(200, 28);
		comboBoxCollectionType.TabIndex = 2;
		comboBoxCollectionType.DropDownStyle = ComboBoxStyle.DropDownList;

		buttonCompanyAdd.Location = new Point(10, 90);
		buttonCompanyAdd.Size = new Size(150, 30);
		buttonCompanyAdd.Text = "Добавить компанию";
		buttonCompanyAdd.UseVisualStyleBackColor = true;
		buttonCompanyAdd.Click += ButtonCompanyAdd_Click;

		buttonCompanyDel.Location = new Point(170, 90);
		buttonCompanyDel.Size = new Size(150, 30);
		buttonCompanyDel.Text = "Удалить компанию";
		buttonCompanyDel.UseVisualStyleBackColor = true;
		buttonCompanyDel.Click += ButtonCompanyDel_Click;

		listBoxCompanies.Location = new Point(10, 130);
		listBoxCompanies.Size = new Size(310, 100);
		listBoxCompanies.TabIndex = 3;
		listBoxCompanies.SelectedIndexChanged += ListBoxCompanies_SelectedIndexChanged;

		// groupBoxShips
		groupBoxShips.Controls.Add(buttonAddShip);
		groupBoxShips.Controls.Add(buttonAddBattleship);
		groupBoxShips.Controls.Add(buttonRemoveShip);
		groupBoxShips.Controls.Add(buttonTransfer);
		groupBoxShips.Controls.Add(buttonRefresh);
		groupBoxShips.Controls.Add(labelPosition);
		groupBoxShips.Controls.Add(textBoxPosition);
		groupBoxShips.Controls.Add(labelCount);
		groupBoxShips.Location = new Point(10, 270);
		groupBoxShips.Name = "groupBoxShips";
		groupBoxShips.Size = new Size(330, 320);
		groupBoxShips.TabIndex = 1;
		groupBoxShips.TabStop = false;
		groupBoxShips.Text = "Управление кораблями";

		buttonAddShip.Location = new Point(10, 25);
		buttonAddShip.Size = new Size(310, 40);
		buttonAddShip.Text = "Добавить корабль";
		buttonAddShip.UseVisualStyleBackColor = true;
		buttonAddShip.Click += ButtonAddShip_Click;

		buttonAddBattleship.Location = new Point(10, 70);
		buttonAddBattleship.Size = new Size(310, 40);
		buttonAddBattleship.Text = "Добавить ЛИНКОР";
		buttonAddBattleship.UseVisualStyleBackColor = true;
		buttonAddBattleship.Click += ButtonAddBattleship_Click;

		labelPosition.Location = new Point(10, 120);
		labelPosition.Size = new Size(150, 25);
		labelPosition.Text = "Номер позиции:";

		textBoxPosition.Location = new Point(170, 117);
		textBoxPosition.Size = new Size(150, 27);
		textBoxPosition.TabIndex = 4;

		buttonRemoveShip.Location = new Point(10, 155);
		buttonRemoveShip.Size = new Size(310, 40);
		buttonRemoveShip.Text = "Удалить корабль";
		buttonRemoveShip.UseVisualStyleBackColor = true;
		buttonRemoveShip.Click += ButtonRemoveShip_Click;

		buttonTransfer.Location = new Point(10, 205);
		buttonTransfer.Size = new Size(310, 40);
		buttonTransfer.Text = "Передать на тесты";
		buttonTransfer.UseVisualStyleBackColor = true;
		buttonTransfer.Click += ButtonTransfer_Click;

		buttonRefresh.Location = new Point(10, 255);
		buttonRefresh.Size = new Size(310, 40);
		buttonRefresh.Text = "Обновить";
		buttonRefresh.UseVisualStyleBackColor = true;
		buttonRefresh.Click += ButtonRefresh_Click;

		labelCount.Location = new Point(10, 300);
		labelCount.Size = new Size(310, 30);
		labelCount.Text = "Кораблей в доках: 0";
		labelCount.TextAlign = ContentAlignment.MiddleCenter;

		// Добавляем группы на панель
		panelControls.Controls.Add(groupBoxStorage);
		panelControls.Controls.Add(groupBoxShips);

		// FormCollection
		AutoScaleDimensions = new SizeF(8F, 20F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(1150, 600);
		Controls.Add(pictureBoxDocks);
		Controls.Add(panelControls);
		Name = "FormCollection";
		Text = "Доки - Управление флотом (Лабораторная работа №4)";

		((System.ComponentModel.ISupportInitialize)pictureBoxDocks).EndInit();
		groupBoxStorage.ResumeLayout(false);
		groupBoxStorage.PerformLayout();
		groupBoxShips.ResumeLayout(false);
		groupBoxShips.PerformLayout();
		panelControls.ResumeLayout(false);
		ResumeLayout(false);
	}

	private PictureBox pictureBoxDocks;
	private Panel panelControls;
	private GroupBox groupBoxStorage;
	private GroupBox groupBoxShips;
	private Label labelCompanyName;
	private TextBox textBoxCompanyName;
	private Label labelCollectionType;
	private ComboBox comboBoxCollectionType;
	private Button buttonCompanyAdd;
	private Button buttonCompanyDel;
	private ListBox listBoxCompanies;
	private Button buttonAddShip;
	private Button buttonAddBattleship;
	private Button buttonRemoveShip;
	private Button buttonTransfer;
	private Button buttonRefresh;
	private Label labelPosition;
	private TextBox textBoxPosition;
	private Label labelCount;
}