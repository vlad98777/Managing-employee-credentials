
using System;
using System.Windows.Forms;
using Уч_задание_1.Уч_задание_1;

namespace Уч_задание_1
{
    public partial class MainForm : Form
    {
        private DatabaseManager dbManager;

        public MainForm()
        {
            InitializeComponent();
            dbManager = new DatabaseManager();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            listBoxEmployees.Items.Clear();
            var employees = dbManager.GetAllEmployees();

            foreach (var employee in employees)
            {
                listBoxEmployees.Items.Add(employee);
            }

            labelCount.Text = $"Всего сотрудников: {employees.Count}";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            EmployeeForm employeeForm = new EmployeeForm(dbManager);

            if (employeeForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (listBoxEmployees.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для редактирования.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee selectedEmployee = (Employee)listBoxEmployees.SelectedItem;
            EmployeeForm employeeForm = new EmployeeForm(dbManager, selectedEmployee.Id);

            if (employeeForm.ShowDialog() == DialogResult.OK)
            {
                LoadEmployees();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (listBoxEmployees.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для удаления.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee selectedEmployee = (Employee)listBoxEmployees.SelectedItem;

            DialogResult result = MessageBox.Show(
                $"Вы уверены, что хотите удалить сотрудника {selectedEmployee}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (dbManager.DeleteEmployee(selectedEmployee.Id))
                {
                    MessageBox.Show("Сотрудник успешно удален.",
                        "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadEmployees();
                }
                else
                {
                    MessageBox.Show("Ошибка при удалении сотрудника.",
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (listBoxEmployees.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите сотрудника для просмотра.",
                    "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Employee selectedEmployee = (Employee)listBoxEmployees.SelectedItem;
            Employee employee = dbManager.GetEmployeeById(selectedEmployee.Id);

            string details = $"ФИО: {employee.LastName} {employee.FirstName} {employee.MiddleName}\n" +
                           $"Дата рождения: {employee.BirthDate.ToShortDateString()}\n" +
                           $"Адрес: {employee.Address}\n" +
                           $"Отдел: {employee.Department}\n" +
                           $"О себе: {employee.AboutMe}";

            MessageBox.Show(details, "Информация о сотруднике",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void listBoxEmployees_DoubleClick(object sender, EventArgs e)
        {
            btnView_Click(sender, e);
        }
    }
}