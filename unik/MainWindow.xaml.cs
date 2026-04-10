using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace unik
{

    public partial class MainWindow : Window
    {
        private List<TeacherViewItem> teachersList = new List<TeacherViewItem>();
        public MainWindow()
        {
            InitializeComponent();
            LoadTeachers();
        }

        private void LoadTeachers()
        {
            try
            {
                using (unikDbEntities db = new unikDbEntities())
                {
                    teachersList = (
                        from t in db.teachers
                        join c in db.categories on t.category_code equals c.code into tc
                        from c in tc.DefaultIfEmpty()
                        orderby t.surname, t.name, t.patronymic
                        select new TeacherViewItem
                        {
                            Id = t.id,
                            Surname = t.surname,
                            Name = t.name,
                            Patronymic = t.patronymic,
                            Category = c != null ? c.name : "",
                            Salary = c != null ? (int?)c.salary : null,
                            Street = t.street,
                            House = t.house,
                            Apt = t.apt
                        }
                    ).ToList();

                    dgTeachers.ItemsSource = null;
                    dgTeachers.ItemsSource = teachersList;

                    if (teachersList.Count > 0)
                    {
                        dgTeachers.SelectedIndex = 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки преподавателей: " + ex.Message);
            }
        }

        private void dgTeachers_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            TeacherViewItem selectedTeacher = dgTeachers.SelectedItem as TeacherViewItem;

            if (selectedTeacher == null)
                return;

            txtSurname.Text = selectedTeacher.Surname;
            txtName.Text = selectedTeacher.Name;
            txtPatronymic.Text = selectedTeacher.Patronymic;
            txtCategory.Text = selectedTeacher.Category;
            txtSalary.Text = selectedTeacher.Salary.HasValue ? selectedTeacher.Salary.Value.ToString() : "";
            txtStreet.Text = selectedTeacher.Street;
            txtHouse.Text = selectedTeacher.House;
            txtApt.Text = selectedTeacher.Apt;

            LoadTeacherLoadings(selectedTeacher.Id);
        }

        private void LoadTeacherLoadings(int teacherId)
        {
            try
            {
                using (unikDbEntities db = new unikDbEntities())
                {
                    List<LoadingViewItem> loadings = (
                        from l in db.loadings
                        join s in db.subjects on l.subject_id equals s.id
                        where l.teacher_id == teacherId
                        orderby s.title
                        select new LoadingViewItem
                        {
                            SubjectTitle = s.title,
                            Hours = (int?)s.hours
                        }
                    ).ToList();

                    dgLoadings.ItemsSource = null;
                    dgLoadings.ItemsSource = loadings;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки нагрузки: " + ex.Message);
            }
        }
    }
}
