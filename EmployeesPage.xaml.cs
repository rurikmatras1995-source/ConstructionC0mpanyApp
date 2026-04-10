using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Controls;

namespace ConstructionCompanyApp
{
    public partial class EmployeesPage : Page
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private async void LoadData()
        {
            try
            {
                using (var db = new ConstructionCompanyEntities())
                {
                    var employees = await db.employees.ToListAsync();
                    dgEmployees.ItemsSource = employees;
                }
            }
            catch (Exception error)
            {
                dgEmployees.ItemsSource = null;
                // Можно добавить уведомление, если нужно
            }
        }

        private async void cbPosition_SelectionChanged(object sender, SelectionChangedEventArgs args)
        {
            try
            {
                using (var db = new ConstructionCompanyEntities())
                {
                    var selected = (cbPosition.SelectedItem as ComboBoxItem)?.Content.ToString();
                    var query = db.employees.AsQueryable();

                    if (selected != "Все")
                        query = query.Where(emp => emp.position == selected);

                    var employees = await query.ToListAsync();
                    dgEmployees.ItemsSource = employees;
                }
            }
            catch (Exception error)
            {
                dgEmployees.ItemsSource = null;
            }
        }
    }
}