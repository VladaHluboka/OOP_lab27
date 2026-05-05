using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Security.AccessControl;

namespace OOP_lab27
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Отримуємо всі диски комп'ютера
            foreach (var drive in DriveInfo.GetDrives())
            {
                // Створюємо вузол для кожного диска
                TreeNode node = new TreeNode(drive.Name);
                treeView.Nodes.Add(node);

                // додаємо порожній вузол-заглушку, щоб біля диска з'явився [+]
                node.Nodes.Add("...");
            }
        }

        private void treeView_AfterSelect(object sender, TreeViewEventArgs e)
        {
            try
            {
                //Отримуємо шлях до вибраного об'єкта
                string selectedPath = e.Node.FullPath;

                // Перед тим як показувати нові файли, треба очистити ListView
                listView.Items.Clear();

                // перевірка, чи вибраний об'єкт є папкою
                if (Directory.Exists(selectedPath))
                {
                    // Якщо це папка показуємо файли в ListView
                    string[] files = Directory.GetFiles(selectedPath);
                    foreach (string file in files)
                    {
                        // Додаємо тільки назву файлу (без повного шляху) у список
                        listView.Items.Add(Path.GetFileName(file));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка при читанні файлу: " + ex.Message);
            }
        }

        private void listView_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView.SelectedItems.Count > 0)
            {
                try
                {
                    // Тепер безпечно беремо шлях
                    string folderPath = treeView.SelectedNode.FullPath;
                    string fileName = listView.SelectedItems[0].Text;
                    string fullPath = Path.Combine(folderPath, fileName);

                    if (File.Exists(fullPath))
                    {
                        // Властивості файлу
                        FileInfo fileInfo = new FileInfo(fullPath);
                        lblSize.Text = "Розмір: " + (fileInfo.Length / 1024).ToString() + " КБ";
                        lblDate.Text = "Змінено: " + fileInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm");

                        // Перегляд вмісту
                        string ext = Path.GetExtension(fullPath).ToLower();
                        if (ext == ".txt" || ext == ".cs" || ext == ".log")
                        {
                            richTxt.Visible = true;
                            picture.Visible = false;
                            // Використовуємо richTxt.Text, як ми домовлялися раніше
                            richTxt.Text = File.ReadAllText(fullPath);
                        }
                        else if (ext == ".jpg" || ext == ".png" || ext == ".bmp")
                        {
                            richTxt.Visible = false;
                            picture.Visible = true;
                            picture.ImageLocation = fullPath;
                        }

                        try
                        {
                            // Отримуємо налаштування доступу
                            FileSecurity security = File.GetAccessControl(fullPath);
                            AuthorizationRuleCollection rules = security.GetAccessRules(
                                true, true, typeof(System.Security.Principal.NTAccount));

                            listBoxSecurity.Items.Clear(); // Очищуємо перед заповненням

                            foreach (FileSystemAccessRule rule in rules)
                            {
                                // Додаємо рядок: Хто - Які права
                                listBoxSecurity.Items.Add($"{rule.IdentityReference}: {rule.FileSystemRights}");
                            }
                        }
                        catch
                        {
                            listBoxSecurity.Items.Add("Доступ до атрибутів безпеки заборонено");
                        }

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Помилка: " + ex.Message);
                }

            }
        }

        private void txtSearchDirectory_TextChanged(object sender, EventArgs e)
        {
            
            try
            {
                if (treeView.SelectedNode != null)
                {
                    string folderPath = treeView.SelectedNode.FullPath;
                    string filter = txtSearchDirectory.Text.ToLower();

                    //Отримуємо каталоги
                    string[] allDirectories = Directory.GetDirectories(folderPath);

                    listView.Items.Clear();

                    foreach (string dir in allDirectories)
                    {
                        string dirName = Path.GetFileName(dir);

                        // Додаємо в список тільки ті папки, назва яких містить фільтр
                        if (dirName.ToLower().Contains(filter))
                        {
                            // Можна додати позначку [Папка], щоб відрізняти від файлів
                            listView.Items.Add("[Папка] " + dirName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Під час швидкого введення можуть виникати помилки доступу, просто ігноруємо їх 
            }
        }

        private void txtSearchFile_TextChanged(object sender, EventArgs e)
        {
            //Перевіряємо, чи в дереві вибрана папка
            if (treeView.SelectedNode != null)
            {
                string currentFolder = treeView.SelectedNode.FullPath;
                string searchMask = txtSearchFile.Text.ToLower(); // Те, що ми шукаємо

                //Очищуємо список файлів перед пошуком
                listView.Items.Clear();

                // Беремо всі файли з папки
                string[] files = Directory.GetFiles(currentFolder);

                foreach (string file in files)
                {
                    string fileName = Path.GetFileName(file);

                    //Якщо назва файлу містить наш текст додаємо його назад у список
                    if (fileName.ToLower().Contains(searchMask))
                    {
                        listView.Items.Add(fileName);
                    }
                }
            }
        }

        private void treeView_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            node.Nodes.Clear(); // Прибираємо заглушку "..."

            try
            {
                // Отримуємо всі підпапки
                string[] dirs = Directory.GetDirectories(node.FullPath);
                foreach (string dir in dirs)
                {
                    TreeNode subNode = new TreeNode(Path.GetFileName(dir));
                    node.Nodes.Add(subNode);
                    subNode.Nodes.Add("..."); // Знову заглушка для наступного рівня
                }
            }
            catch { 
                //Ігноруємо папки, до яких немає доступу
            }
        }

        private void listView_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (listView.SelectedItems.Count > 0)
            {
                string selectedItemText = listView.SelectedItems[0].Text;

                // Перевіряємо, чи це папкач
                if (selectedItemText.StartsWith("[Папка] "))
                {
                    // Прибираємо префікс "[Папка] ", щоб отримати чисту назву
                    string folderName = selectedItemText.Replace("[Папка] ", "");

                    // Знаходимо шлях до поточної папки
                    string currentPath = treeView.SelectedNode.FullPath;
                    string nextPath = Path.Combine(currentPath, folderName);

                    // Шукаємо цю папку в дереві, щоб "зайти" в неї
                    foreach (TreeNode node in treeView.SelectedNode.Nodes)
                    {
                        if (node.Text == folderName)
                        {
                            treeView.SelectedNode = node; // Виділяємо вузол
                            node.Expand(); // Розгортаємо
                            break;
                        }
                    }
                }
            }
        }

        private void txtSearchDirectory_Click(object sender, EventArgs e)
        {
            txtSearchDirectory.Clear();
        }

        private void txtSearchFile_Click(object sender, EventArgs e)
        {
            txtSearchFile.Clear();
        }
    }
}  

