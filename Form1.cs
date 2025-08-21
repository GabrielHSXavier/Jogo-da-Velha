namespace JogoDaVelha
{
    public partial class Form1 : Form
    {
        bool vezDoX;
        int jogadas;
        bool jogoEncerrado;


        public Form1()
        {
            InitializeComponent();
        }

        private void btn_Click(object sender, EventArgs e)
        {
            if (jogoEncerrado)
            {
                return;
            }

            Button btn = (Button)sender;

            if (btn.Text != "")
            {
                return;
            }

            btn.Text = vezDoX ? "X" : "O";
            jogadas++;


            if (VerificarVencedor())
            {
                lblStatus.Text = $"jogador {(vezDoX ? "X" : "O")} Venceu!!";
                jogoEncerrado = true;
            }
            else if (jogadas == 9)
            {
                lblStatus.Text = $"Empate";
                jogoEncerrado = true;

            }
            else
            {
                vezDoX = !vezDoX;
                lblStatus.Text = $"Vez do jogador {(vezDoX ? "X" : "O")}";
            }

        }

        private bool VerificarVencedor()
        {
            string[,] matriz = new string[3, 3]
            {
                {btn1.Text,btn2.Text,btn3.Text },
                {btn4.Text,btn5.Text,btn6.Text },
                {btn7.Text,btn8.Text,btn9.Text },
            };

            for (int i = 0; i < 3; i++)
            {
                if (matriz[i, 0] != "" && matriz[i, 0] == matriz[i, 1] && matriz[i, 1] == matriz[i, 2]) return true;
                if (matriz[0, i] != "" && matriz[0, i] == matriz[1, i] && matriz[1, i] == matriz[2, i]) return true;
            }
            if (matriz[0, 0] != "" && matriz[0, 0] == matriz[1, 1] && matriz[1, 1] == matriz[2, 2]) return true;
            if (matriz[0, 2] != "" && matriz[0, 2] == matriz[1, 1] && matriz[1, 1] == matriz[2, 0]) return true;

            return false;
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            foreach (var c in Controls)
            {
                if (c is Button btn && btn.Name != "btnReset")
                    btn.Text = "";
            }

            vezDoX = false;
            jogadas = 0;
            jogoEncerrado = false;
            lblStatus.Text = "Vez do Jogador O";
        }
    }
}

