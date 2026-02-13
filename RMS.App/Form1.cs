using RMS.Domain.Enums;
using RMS.Domain.Models;
using RMS.Infrastructure;

namespace RMS.App
{
    public partial class Form1 : Form
    {
        AppDBContext _dbContext = new AppDBContext();
        List<Domain.Models.Equipment> equipmentList; // Fixed the declaration to specify the type explicitly

        Guid equipmentID;
        string serialNumber;
        string model;
        EquipmentCategory equipmentCategory;
        BorrowStatus borrowStatus;
        EquipmentStatus equipmentStatus;


        public Form1()
        {
            InitializeComponent();

            _dbContext = new AppDBContext();
            //_dbContext.Add(new Domain.Models.Equipment
            //{
            //    EquipmentID = Guid.NewGuid(),
            //    SerialNumber = "SN123456",
            //    Model = "ModelX",
            //    EquipmentCategory = Domain.Enums.EquipmentCategory.Laptop,
            //    BorrowStatus = Domain.Enums.BorrowStatus.Available,
            //    EquipmentStatus = Domain.Enums.EquipmentStatus.Functional,
            //});
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            _dbContext.Add(new Equipment
            {
                EquipmentID = Guid.NewGuid(),
                SerialNumber = "SN654321",
                Model = "ModelY",
                EquipmentCategory = EquipmentCategory.Projector,
                BorrowStatus = BorrowStatus.Borrowed,
                EquipmentStatus = EquipmentStatus.UnderRepair,
            });

            _dbContext.SaveChanges();
            equipmentList = _dbContext.Equipment.ToList();
            dataGridView1.DataSource = equipmentList;

            dataGridView1.Columns.Clear();
            dataGridView1.Columns.AddRange(new DataGridViewColumn[]
            {
                new DataGridViewTextBoxColumn { DataPropertyName = "SerialNumber", Name = "SerialNumber", HeaderText = "Serial Number" },
                new DataGridViewTextBoxColumn { DataPropertyName = "Model", Name = "Model", HeaderText = "Model" },
                new DataGridViewTextBoxColumn { DataPropertyName = "EquipmentCategory", Name = "EquipmentCategory", HeaderText = "Category" },
                new DataGridViewTextBoxColumn { DataPropertyName = "BorrowStatus", Name = "BorrowStatus", HeaderText = "Borrow Status" },
                new DataGridViewTextBoxColumn { DataPropertyName = "EquipmentStatus", Name = "EquipmentStatus", HeaderText = "Status" }
            });

            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.ReadOnly = true;
        }

        private void dataGridView1_RowHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dataGridView1.Rows.Count)
            {
                var row = dataGridView1.Rows[e.RowIndex];
                var serialNumberValue = row.Cells["SerialNumber"].Value?.ToString();
                if (!string.IsNullOrEmpty(serialNumberValue))
                {
                    var equipment = equipmentList.FirstOrDefault(eq => eq.SerialNumber == serialNumberValue);
                    if (equipment != null)
                    {
                        equipmentID = equipment.EquipmentID;
                        serialNumber = equipment.SerialNumber;
                        model = equipment.Model;
                        equipmentCategory = equipment.EquipmentCategory;
                        borrowStatus = equipment.BorrowStatus;
                        equipmentStatus = equipment.EquipmentStatus;
                        setDataFromForm();
                        textboxEquipmentID.Text = equipmentID.ToString();
                    }
                }
            }
        }


        // helper functions
        public void setDataFromForm()
        {
            textboxEquipmentID.Text = equipmentID.ToString();
            textboxSerialNumber.Text = serialNumber;
            textboxModel.Text = model;

            comboBorrowStatus.SelectedIndex = (int)borrowStatus;
            comboCategory.SelectedIndex = (int)equipmentCategory;
            comboEquipmentStatus.SelectedIndex = (int)equipmentStatus;

        }

        public void getDataFromForm()
        {
            serialNumber = textboxSerialNumber.Text;
            model = textboxModel.Text;
            equipmentCategory = (EquipmentCategory)comboCategory.SelectedIndex;
            borrowStatus = (BorrowStatus)comboBorrowStatus.SelectedIndex;
            equipmentStatus = (EquipmentStatus)comboEquipmentStatus.SelectedIndex;
        }

        // add (Create)
        private void button1_Click(object sender, EventArgs e)
        {
            getDataFromForm();

            var newEquipment = new Equipment
            {
                EquipmentID = Guid.NewGuid(),
                SerialNumber = serialNumber,
                Model = model,
                EquipmentCategory = equipmentCategory,
                BorrowStatus = borrowStatus,
                EquipmentStatus = equipmentStatus,
            };

            _dbContext.Equipment.Add(newEquipment);
            _dbContext.SaveChanges();

            equipmentList = _dbContext.Equipment.ToList();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = equipmentList;
        }

        // update (Update)
        private void button2_Click(object sender, EventArgs e)
        {
            getDataFromForm();
            var equipment = _dbContext.Equipment.FirstOrDefault(eq => eq.EquipmentID == equipmentID);
            if (equipment != null)
            {
                equipment.SerialNumber = serialNumber;
                equipment.Model = model;
                equipment.EquipmentCategory = equipmentCategory;
                equipment.BorrowStatus = borrowStatus;
                equipment.EquipmentStatus = equipmentStatus;
                _dbContext.SaveChanges();

                equipmentList = _dbContext.Equipment.ToList();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = equipmentList;
            }
        }

        // delete (Delete)
        private void button3_Click(object sender, EventArgs e)
        {
            var equipment = _dbContext.Equipment.FirstOrDefault(eq => eq.EquipmentID == equipmentID);
            if (equipment != null)
            {
                _dbContext.Equipment.Remove(equipment);
                _dbContext.SaveChanges();

                equipmentList = _dbContext.Equipment.ToList();
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = equipmentList;
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textboxEquipmentID.Clear();
            textboxSerialNumber.Clear();
            textboxModel.Clear();
            comboCategory.SelectedIndex = -1;
            comboBorrowStatus.SelectedIndex = -1;
            comboEquipmentStatus.SelectedIndex = -1;
        }
    }
}
