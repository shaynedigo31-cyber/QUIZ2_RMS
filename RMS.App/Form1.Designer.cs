namespace RMS.App
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            dataGridView1 = new DataGridView();
            groupBox1 = new GroupBox();
            button2 = new Button();
            label1 = new Label();
            comboCategory = new ComboBox();
            comboEquipmentStatus = new ComboBox();
            comboBorrowStatus = new ComboBox();
            label5 = new Label();
            button3 = new Button();
            button1 = new Button();
            label4 = new Label();
            label3 = new Label();
            textboxModel = new TextBox();
            label2 = new Label();
            textboxSerialNumber = new TextBox();
            ID = new Label();
            textboxEquipmentID = new TextBox();
            appDBContextBindingSource = new BindingSource(components);
            appDBContextBindingSource1 = new BindingSource(components);
            equipmentBindingSource = new BindingSource(components);
            initialDbBindingSource = new BindingSource(components);
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)appDBContextBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)appDBContextBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)equipmentBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)initialDbBindingSource).BeginInit();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(383, 49);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.Size = new Size(354, 354);
            dataGridView1.TabIndex = 0;
            dataGridView1.RowHeaderMouseClick += dataGridView1_RowHeaderMouseClick;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(button4);
            groupBox1.Controls.Add(button2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(comboCategory);
            groupBox1.Controls.Add(comboEquipmentStatus);
            groupBox1.Controls.Add(comboBorrowStatus);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(button3);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(textboxModel);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(textboxSerialNumber);
            groupBox1.Controls.Add(ID);
            groupBox1.Controls.Add(textboxEquipmentID);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(350, 426);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Enter += groupBox1_Enter;
            // 
            // button2
            // 
            button2.Location = new Point(100, 325);
            button2.Name = "button2";
            button2.Size = new Size(88, 23);
            button2.TabIndex = 12;
            button2.Text = "UPDATE";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(191, 257);
            label1.Name = "label1";
            label1.Size = new Size(100, 15);
            label1.TabIndex = 11;
            label1.Text = "Equipment Status";
            // 
            // comboCategory
            // 
            comboCategory.FormattingEnabled = true;
            comboCategory.Items.AddRange(new object[] { "Laptop", "Projector", "Tablet" });
            comboCategory.Location = new Point(6, 213);
            comboCategory.Name = "comboCategory";
            comboCategory.Size = new Size(165, 23);
            comboCategory.TabIndex = 10;
            // 
            // comboEquipmentStatus
            // 
            comboEquipmentStatus.FormattingEnabled = true;
            comboEquipmentStatus.Items.AddRange(new object[] { "Functional", "UnderRepair", "Retired", "Broken" });
            comboEquipmentStatus.Location = new Point(191, 275);
            comboEquipmentStatus.Name = "comboEquipmentStatus";
            comboEquipmentStatus.Size = new Size(153, 23);
            comboEquipmentStatus.TabIndex = 9;
            // 
            // comboBorrowStatus
            // 
            comboBorrowStatus.FormattingEnabled = true;
            comboBorrowStatus.Items.AddRange(new object[] { "Available", "Borrowed" });
            comboBorrowStatus.Location = new Point(6, 275);
            comboBorrowStatus.Name = "comboBorrowStatus";
            comboBorrowStatus.Size = new Size(165, 23);
            comboBorrowStatus.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(6, 257);
            label5.Name = "label5";
            label5.Size = new Size(80, 15);
            label5.TabIndex = 7;
            label5.Text = "Borrow Status";
            // 
            // button3
            // 
            button3.Location = new Point(194, 325);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 6;
            button3.Text = "DELETE";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(6, 325);
            button1.Name = "button1";
            button1.Size = new Size(88, 23);
            button1.TabIndex = 2;
            button1.Text = "ADD";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(6, 195);
            label4.Name = "label4";
            label4.Size = new Size(55, 15);
            label4.TabIndex = 3;
            label4.Text = "Category";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 129);
            label3.Name = "label3";
            label3.Size = new Size(41, 15);
            label3.TabIndex = 5;
            label3.Text = "Model";
            // 
            // textboxModel
            // 
            textboxModel.Location = new Point(6, 147);
            textboxModel.Name = "textboxModel";
            textboxModel.Size = new Size(338, 23);
            textboxModel.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 64);
            label2.Name = "label2";
            label2.Size = new Size(82, 15);
            label2.TabIndex = 3;
            label2.Text = "Serial Number";
            // 
            // textboxSerialNumber
            // 
            textboxSerialNumber.Location = new Point(6, 82);
            textboxSerialNumber.Name = "textboxSerialNumber";
            textboxSerialNumber.Size = new Size(338, 23);
            textboxSerialNumber.TabIndex = 2;
            // 
            // ID
            // 
            ID.AutoSize = true;
            ID.Location = new Point(6, 10);
            ID.Name = "ID";
            ID.Size = new Size(79, 15);
            ID.TabIndex = 1;
            ID.Text = "Equipment ID";
            // 
            // textboxEquipmentID
            // 
            textboxEquipmentID.Location = new Point(6, 28);
            textboxEquipmentID.Name = "textboxEquipmentID";
            textboxEquipmentID.ReadOnly = true;
            textboxEquipmentID.Size = new Size(338, 23);
            textboxEquipmentID.TabIndex = 0;
            // 
            // appDBContextBindingSource
            // 
            appDBContextBindingSource.DataSource = typeof(Infrastructure.AppDBContext);
            // 
            // appDBContextBindingSource1
            // 
            appDBContextBindingSource1.DataSource = typeof(Infrastructure.AppDBContext);
            // 
            // equipmentBindingSource
            // 
            equipmentBindingSource.DataSource = typeof(Domain.Models.Equipment);
            // 
            // initialDbBindingSource
            // 
            initialDbBindingSource.DataSource = typeof(Infrastructure.Migrations.InitialDb);
            // 
            // button4
            // 
            button4.Location = new Point(6, 354);
            button4.Name = "button4";
            button4.Size = new Size(263, 23);
            button4.TabIndex = 13;
            button4.Text = "CLEAR DATA";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Controls.Add(dataGridView1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)appDBContextBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)appDBContextBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)equipmentBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)initialDbBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dataGridView1;
        private GroupBox groupBox1;
        private Label ID;
        private TextBox textboxEquipmentID;
        private ComboBox comboBorrowStatus;
        private Label label5;
        private Button button3;
        private Button button1;
        private Label label4;
        private Label label3;
        private TextBox textboxModel;
        private Label label2;
        private TextBox textboxSerialNumber;
        private ComboBox comboEquipmentStatus;
        private BindingSource equipmentBindingSource;
        private BindingSource appDBContextBindingSource;
        private BindingSource appDBContextBindingSource1;
        private BindingSource initialDbBindingSource;
        private Label label1;
        private ComboBox comboCategory;
        private Button button2;
        private Button button4;
    }
}
