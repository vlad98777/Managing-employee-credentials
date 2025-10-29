using System;
using System.Windows.Forms;
using Уч_задание_1.Уч_задание_1;

namespace Уч_задание_1
{
    public partial class EmployeeForm : Form
    {
        private DatabaseManager dbManager;
        private int? employeeId;

        public EmployeeForm(DatabaseManager manager)
        {
            InitializeComponent();
            dbManager = manager;
            employeeId = null;
            this.Text = "Добавить сотрудника";
        }

        public EmployeeForm(DatabaseManager manager, int id)
        {
            InitializeComponent();
            dbManager = manager;
            employeeId = id;
            this.Text = "Редактировать сотрудника";
            LoadEmployeeData();
        }

        private void LoadEmployeeData()
        {
            Employee employee = dbManager.GetEmployeeById(employeeId.Value);

            if (employee != null)
            {
                txtFirstName.Text = employee.FirstName;
                txtLastName.Text = employee.LastName;
                txtMiddleName.Text = employee.MiddleName;
                dateTimeBirthDate.Value = employee.BirthDate;
                txtAddress.Text = employee.Address;
                txtDepartment.Text = employee.Department;
                txtAboutMe.Text = employee.AboutMe;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Поле 'Имя' обязательно для заполнения.",
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFirstName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Поле 'Фамилия' обязательно для заполнения.",
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLastName.Focus();
                return;
            }

            if (dateTimeBirthDate.Value > DateTime.Now)
            {
                MessageBox.Show("Дата рождения не может быть в будущем.",
                    "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dateTimeBirthDate.Focus();
                return;
            }

            Employee employee = new Employee
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                BirthDate = dateTimeBirthDate.Value,
                Address = txtAddress.Text.Trim(),
                Department = txtDepartment.Text.Trim(),
                AboutMe = txtAboutMe.Text.Trim()
            };

            try
            {
                if (employeeId.HasValue)
                {
                    employee.Id = employeeId.Value;

                    if (dbManager.UpdateEmployee(employee))
                    {
                        MessageBox.Show("Данные сотрудника успешно обновлены.",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при обновлении данных сотрудника.",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    int newId = dbManager.AddEmployee(employee);

                    if (newId > 0)
                    {
                        MessageBox.Show("Сотрудник успешно добавлен.",
                            "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при добавлении сотрудника.",
                            "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Произошла ошибка: {ex.Message}",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}