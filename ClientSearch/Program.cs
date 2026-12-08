using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace ClientSearch
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }

    public class MainForm : Form
    {
        // Початкові дані з екзаменаційного завдання
        private readonly (string Name, int Id)[] clients =
        {
            ("Олена", 1),
            ("Ігор", 2),
            ("Марія", 3),
            ("Олена", 4)
        };

        private readonly TextBox searchTextBox = new();
        private readonly Button searchButton = new();
        private readonly ListBox clientsListBox = new();
        private readonly Label countLabel = new();

        public MainForm()
        {
            Text = "Пошук клієнтів";
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(500, 390);
            MinimumSize = new Size(420, 330);
            Font = new Font("Segoe UI", 10);

            var titleLabel = new Label
            {
                Text = "Пошук клієнтів",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(25, 20)
            };

            searchTextBox.Location = new Point(25, 75);
            searchTextBox.Size = new Size(320, 32);
            searchTextBox.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            searchTextBox.PlaceholderText = "Введіть ім'я клієнта...";

            searchButton.Text = "Знайти";
            searchButton.Location = new Point(360, 74);
            searchButton.Size = new Size(110, 34);
            searchButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            searchButton.Click += SearchButton_Click;

            clientsListBox.Location = new Point(25, 125);
            clientsListBox.Size = new Size(445, 190);
            clientsListBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom
                                   | AnchorStyles.Left | AnchorStyles.Right;
            clientsListBox.Font = new Font("Segoe UI", 11);

            countLabel.Location = new Point(25, 330);
            countLabel.AutoSize = true;
            countLabel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            countLabel.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            Controls.Add(titleLabel);
            Controls.Add(searchTextBox);
            Controls.Add(searchButton);
            Controls.Add(clientsListBox);
            Controls.Add(countLabel);

            // Порожній пошук одразу показує всіх клієнтів
            ShowClients(clients);
            searchTextBox.KeyDown += SearchTextBox_KeyDown;
        }

        private void SearchButton_Click(object? sender, EventArgs e)
        {
            SearchClients();
        }

        private void SearchTextBox_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                SearchClients();
                e.SuppressKeyPress = true;
            }
        }

        private void SearchClients()
        {
            string query = searchTextBox.Text.Trim();

            // Якщо запит порожній — показуємо всіх клієнтів.
            // Пошук частковий і не залежить від регістру.
            var foundClients = string.IsNullOrEmpty(query)
                ? clients
                : clients
                    .Where(client => client.Name.Contains(
                        query, StringComparison.CurrentCultureIgnoreCase))
                    .ToArray();

            ShowClients(foundClients);
        }

        private void ShowClients((string Name, int Id)[] result)
        {
            clientsListBox.Items.Clear();

            foreach (var client in result)
            {
                // ID є частиною запису, тому однакові імена не об'єднуються.
                clientsListBox.Items.Add($"{client.Name} — ID: {client.Id}");
            }

            countLabel.Text = $"Кількість клієнтів: {result.Length}";
        }
    }
}
