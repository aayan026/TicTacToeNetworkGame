using System.Net.Sockets;
using System.Text;

namespace Clients
{
    public partial class Form1 : Form
    {
        Button[,] buttons = new Button[3, 3];
        TcpClient? client;
        NetworkStream? stream;
        bool myTurn = false;
        string mySymbol = "";

        public Form1()
        {
            InitializeComponent();
            buttons[0, 0] = bttn00;
            buttons[0, 1] = bttn01;
            buttons[0, 2] = bttn02;
            buttons[1, 0] = bttn10;
            buttons[1, 1] = bttn11;
            buttons[1, 2] = bttn12;
            buttons[2, 0] = bttn20;
            buttons[2, 1] = bttn21;
            buttons[2, 2] = bttn22;

            foreach (Button b in buttons)
                b.Click += Button_click;
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                client = new TcpClient();
                await client.ConnectAsync("127.0.0.1", 5000);
                stream = client.GetStream();

                this.Text = "Connected to server...";
                _ = Task.Run(ReceiveData);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message);
            }
        }

        private void Button_click(object sender, EventArgs e)
        {
            if (!myTurn || stream == null) return;

            Button button = (Button)sender;
            string name = button.Name;
            int row = int.Parse(name[4].ToString());
            int col = int.Parse(name[5].ToString());

            button.Text = mySymbol;
            button.Enabled = false;

            string msg = $"MOVE:{row},{col}";
            byte[] data = Encoding.UTF8.GetBytes(msg);
            stream.Write(data, 0, data.Length);

            myTurn = false;
            if (CheckWinner())
            {
                MessageBox.Show($"Player {mySymbol} wins!");
                DisableAllButtons();
            }
        }
        private void DisableAllButtons()
        {
            foreach (var b in buttons)
                b.Enabled = false;
        }
        private void ReceiveData()
        {
            byte[] buffer = new byte[1024];
            while (true)
            {
                try
                {
                    int bytesRead = stream!.Read(buffer, 0, buffer.Length);
                    if (bytesRead == 0) break;

                    string msg = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    string[] messages = msg.Split('\n', StringSplitOptions.RemoveEmptyEntries);

                    foreach (var m in messages)
                    {
                        if (m.StartsWith("ROLE:"))
                        {
                            mySymbol = m.Split(':')[1];
                            this.Invoke(() => this.Text = $"You are {mySymbol}");
                        }
                        else if (m.StartsWith("TURN:YES"))
                        {
                            myTurn = true;
                            this.Invoke(() => this.Text = "Your turn!");
                        }
                        else if (m.StartsWith("TURN:NO"))
                        {
                            myTurn = false;
                            this.Invoke(() => this.Text = "Opponent's turn!");
                        }
                        else if (m.StartsWith("MOVE:"))
                        {
                            string[] parts = m.Split(':')[1].Split(',');
                            int r = int.Parse(parts[0]);
                            int c = int.Parse(parts[1]);
                            this.Invoke(() =>
                            {
                                buttons[r, c].Text = (mySymbol == "X") ? "O" : "X";
                                buttons[r, c].Enabled = false;


                                if (CheckWinner())
                                {
                                    MessageBox.Show("Opponent wins!");
                                    DisableAllButtons();
                                }
                            });
                        }

                    }
                }
                catch
                {
                    break;
                }
            }
        }
        private bool CheckWinner()
        {
            for (int i = 0; i < 3; i++)
            {
                if (buttons[i, 0].Text != "" &&
                    buttons[i, 0].Text == buttons[i, 1].Text &&
                    buttons[i, 1].Text == buttons[i, 2].Text)
                    return true;

                if (buttons[0, i].Text != "" &&
                    buttons[0, i].Text == buttons[1, i].Text &&
                    buttons[1, i].Text == buttons[2, i].Text)
                    return true;
            }

            if (buttons[0, 0].Text != "" &&
                buttons[0, 0].Text == buttons[1, 1].Text &&
                buttons[1, 1].Text == buttons[2, 2].Text)
                return true;

            if (buttons[0, 2].Text != "" &&
            
                buttons[0, 2].Text == buttons[1, 1].Text &&
                buttons[1, 1].Text == buttons[2, 0].Text)
                return true;

            return false;
        }
    }
}

