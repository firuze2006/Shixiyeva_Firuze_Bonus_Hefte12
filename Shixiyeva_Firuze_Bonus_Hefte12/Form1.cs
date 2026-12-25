
using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace Shixiyeva_Firuze_Bonus_Hefte12
{
    public partial class Form1 : Form
    {
        private List<string> _emails = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        // JSON-dan gələn tələbə məlumatlarını yoxlayır
        private Student Validate(StudentDto dto)
        {
            if (dto == null)
                throw new ArgumentException("Tələbə məlumatı boşdur.");

            if (string.IsNullOrWhiteSpace(dto.Name))
                throw new ArgumentException("Tələbənin adı boşdur.");

            if (string.IsNullOrWhiteSpace(dto.Email))
                throw new ArgumentException("E-poçt boşdur.");

            int age;

            if (!int.TryParse(dto.Age, out age))
                throw new InvalidAgeException("Yaş ədəd deyil: " + dto.Age);

            if (age < 16 || age > 60)
                throw new InvalidAgeException(
                    "Yaş 16-60 aralığında olmalıdır: " + age);

            string email = dto.Email.Trim();

            if (_emails.Contains(email))
                throw new DuplicateEmailException(email);

            _emails.Add(email);

            return new Student
            {
                Name = dto.Name.Trim(),
                Age = age,
                Email = email
            };
        }

        // JSON faylının yerini axtarır
        private string FindJsonFile()
        {
            string[] paths =
            {
                Path.Combine(Application.StartupPath, "students.json"),

                Path.Combine(Application.StartupPath,
                    @"..\..\students.json"),

                Path.Combine(Application.StartupPath,
                    @"..\..\..\students.json"),

                Path.Combine(Application.StartupPath,
                    @"..\..\..\..\students.json")
            };

            foreach (string path in paths)
            {
                string fullPath = Path.GetFullPath(path);

                if (File.Exists(fullPath))
                    return fullPath;
            }

            return null;
        }

        // Faylı yüklə düyməsi
        private void btnLoad_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Yüklənir...";

            lstErrors.Items.Clear();
            dgvStudents.DataSource = null;

            _emails.Clear();

            lblStudentCount.Text = "0 tələbə";
            lblErrorCount.Text = "0 xəta";

            List<Student> students = new List<Student>();

            try
            {
                // Faylın yerini tapırıq
                string filePath = FindJsonFile();

                if (filePath == null)
                {
                    throw new FileNotFoundException(
                        "students.json faylı tapılmadı."
                    );
                }

                // JSON faylını oxuyuruq
                string json = File.ReadAllText(filePath);

                // JSON məlumatlarını siyahıya çeviririk
                List<StudentDto> items =
                    JsonConvert.DeserializeObject<List<StudentDto>>(json);

                if (items == null)
                {
                    throw new JsonSerializationException(
                        "JSON faylı boş siyahı qaytardı."
                    );
                }

                // Hər tələbəni ayrıca yoxlayırıq
                for (int i = 0; i < items.Count; i++)
                {
                    try
                    {
                        Student student = Validate(items[i]);
                        students.Add(student);
                    }
                    catch (InvalidAgeException ex)
                    {
                        lstErrors.Items.Add(
                            "Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (DuplicateEmailException ex)
                    {
                        lstErrors.Items.Add(
                            "Element " + (i + 1) + ": " + ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        lstErrors.Items.Add(
                            "Element " + (i + 1) + ": " + ex.Message);
                    }
                }

                // Düzgün tələbələri cədvəldə göstəririk
                dgvStudents.DataSource = students;

                lblStudentCount.Text = students.Count + " tələbə";
                lblErrorCount.Text = lstErrors.Items.Count + " xəta";

                lblStatus.Text =
                    "Hazırdır: " + students.Count +
                    " düzgün, " + lstErrors.Items.Count +
                    " xətalı element";
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show(
                    "students.json faylı tapılmadı!\n\n" +
                    "Faylı layihənin əsas qovluğuna yerləşdir.",
                    "Fayl xətası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "Fayl tapılmadı.";
            }
            catch (JsonException ex)
            {
                MessageBox.Show(
                    "JSON faylı düzgün deyil!\n\n" + ex.Message,
                    "JSON xətası",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "JSON xətası.";
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Gözlənilməyən xəta:\n" + ex.Message,
                    "Xəta",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                lblStatus.Text = "Xəta baş verdi.";
            }
            finally
            {
                lblStatus.Text += " (Əməliyyat bitdi)";

                lblStudentCount.Text = students.Count + " tələbə";
                lblErrorCount.Text = lstErrors.Items.Count + " xəta";
            }
        }
    }
}
