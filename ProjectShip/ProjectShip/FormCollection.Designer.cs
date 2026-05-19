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
		buttonAddShip = new Button();
		buttonAddBattleship = new Button();
		buttonRemoveShip = new Button();
		buttonTransfer = new Button();
		buttonRefresh = new Button();
		labelPosition = new Label();
		textBoxPosition = new TextBox();
		labelCount = new Label();

		((System.ComponentModel.ISupportInitialize)pictureBoxDocks).BeginInit();
		panelControls.SuspendLayout();
		SuspendLayout();

		pictureBoxDocks.Dock = DockStyle.Fill;
		pictureBoxDocks.Location = new Point(0, 0);
		pictureBoxDocks.Name = "pictureBoxDocks";
		pictureBoxDocks.Size = new Size(800, 600);
		pictureBoxDocks.TabIndex = 0;
		pictureBoxDocks.TabStop = false;

		panelControls.Controls.Add(buttonAddShip);
		panelControls.Controls.Add(buttonAddBattleship);
		panelControls.Controls.Add(buttonRemoveShip);
		panelControls.Controls.Add(buttonTransfer);
		panelControls.Controls.Add(buttonRefresh);
		panelControls.Controls.Add(labelPosition);
		panelControls.Controls.Add(textBoxPosition);
		panelControls.Controls.Add(labelCount);
		panelControls.Dock = DockStyle.Right;
		panelControls.Location = new Point(800, 0);
		panelControls.Name = "panelControls";
		panelControls.Size = new Size(250, 600);
		panelControls.TabIndex = 1;

		buttonAddShip.Location = new Point(20, 50);
		buttonAddShip.Name = "buttonAddShip";
		buttonAddShip.Size = new Size(210, 40);
		buttonAddShip.TabIndex = 0;
		buttonAddShip.Text = "Добавить корабль";
		buttonAddShip.UseVisualStyleBackColor = true;
		buttonAddShip.Click += ButtonAddShip_Click;

		buttonAddBattleship.Location = new Point(20, 100);
		buttonAddBattleship.Name = "buttonAddBattleship";
		buttonAddBattleship.Size = new Size(210, 40);
		buttonAddBattleship.TabIndex = 1;
		buttonAddBattleship.Text = "Добавить ЛИНКОР";
		buttonAddBattleship.UseVisualStyleBackColor = true;
		buttonAddBattleship.Click += ButtonAddBattleship_Click;

		buttonRemoveShip.Location = new Point(20, 170);
		buttonRemoveShip.Name = "buttonRemoveShip";
		buttonRemoveShip.Size = new Size(210, 40);
		buttonRemoveShip.TabIndex = 2;
		buttonRemoveShip.Text = "Удалить корабль";
		buttonRemoveShip.UseVisualStyleBackColor = true;
		buttonRemoveShip.Click += ButtonRemoveShip_Click;

		labelPosition.Location = new Point(20, 220);
		labelPosition.Name = "labelPosition";
		labelPosition.Size = new Size(210, 25);
		labelPosition.TabIndex = 3;
		labelPosition.Text = "Номер позиции для удаления:";
		labelPosition.TextAlign = ContentAlignment.MiddleLeft;

		textBoxPosition.Location = new Point(20, 248);
		textBoxPosition.Name = "textBoxPosition";
		textBoxPosition.Size = new Size(210, 27);
		textBoxPosition.TabIndex = 4;

		buttonTransfer.Location = new Point(20, 300);
		buttonTransfer.Name = "buttonTransfer";
		buttonTransfer.Size = new Size(210, 40);
		buttonTransfer.TabIndex = 5;
		buttonTransfer.Text = "Передать на тесты";
		buttonTransfer.UseVisualStyleBackColor = true;
		buttonTransfer.Click += ButtonTransfer_Click;

		buttonRefresh.Location = new Point(20, 350);
		buttonRefresh.Name = "buttonRefresh";
		buttonRefresh.Size = new Size(210, 40);
		buttonRefresh.TabIndex = 6;
		buttonRefresh.Text = "Обновить";
		buttonRefresh.UseVisualStyleBackColor = true;
		buttonRefresh.Click += ButtonRefresh_Click;

		labelCount.Location = new Point(20, 410);
		labelCount.Name = "labelCount";
		labelCount.Size = new Size(210, 30);
		labelCount.TabIndex = 7;
		labelCount.Text = "Кораблей в доках: 0";
		labelCount.TextAlign = ContentAlignment.MiddleCenter;

		AutoScaleDimensions = new SizeF(8F, 20F);
		AutoScaleMode = AutoScaleMode.Font;
		ClientSize = new Size(1050, 600);
		Controls.Add(pictureBoxDocks);
		Controls.Add(panelControls);
		Name = "FormCollection";
		Text = "Доки - Управление флотом (Лабораторная работа №3)";
		((System.ComponentModel.ISupportInitialize)pictureBoxDocks).EndInit();
		panelControls.ResumeLayout(false);
		panelControls.PerformLayout();
		ResumeLayout(false);
	}

	private PictureBox pictureBoxDocks;
	private Panel panelControls;
	private Button buttonAddShip;
	private Button buttonAddBattleship;
	private Button buttonRemoveShip;
	private Button buttonTransfer;
	private Button buttonRefresh;
	private Label labelPosition;
	private TextBox textBoxPosition;
	private Label labelCount;
}