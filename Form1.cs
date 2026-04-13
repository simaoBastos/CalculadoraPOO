namespace CalculadoraPOO
{
    public partial class Form1 : Form
    {
        private Calculadora _calculadora;
        private bool _digitandoNovoNumero;
        private bool _novaExpressao;

        public Form1()
        {
            InitializeComponent();
            _calculadora = new Calculadora();
            _digitandoNovoNumero = true;
            _novaExpressao = true;
        }

        private void BotoesNumeros_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;

            if (_novaExpressao)
            {
                lblExpressao.Text = "";
                _novaExpressao = false;
            }

            if (_digitandoNovoNumero)
            {
                txtVisor.Text = botaoClicado.Text;
                _digitandoNovoNumero = false;
            }
            else
            {
                txtVisor.Text += botaoClicado.Text;
            }

                lblExpressao.Text += botaoClicado.Text;

        }

        private void BotoesOperacao_Click(object sender, EventArgs e)
        {
            Button botaoClicado = (Button)sender;
            string operacao = botaoClicado.Text;

            if (decimal.TryParse(txtVisor.Text, out decimal valorAtual))
            {
                _calculadora.ArmazenarOperacao(valorAtual, operacao);
                _novaExpressao = false;
                 
                lblExpressao.Text += $" {operacao} ";
                _digitandoNovoNumero = true;
            }
        }

        private void btnIgual_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtVisor.Text, out decimal valorAtual))
            {
                try
                {
                    decimal resultado = _calculadora.Calcular(valorAtual);
                    txtVisor.Text = resultado.ToString();
                    lblExpressao.Text = resultado.ToString();

                    _novaExpressao = true;
                    _digitandoNovoNumero = true;

                    _calculadora.Limpar();
                }
                catch (DivideByZeroException ex)
                {
                    MessageBox.Show(ex.Message, "Erro Matemático", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtVisor.Text = "0";
                    _digitandoNovoNumero = true;
                    throw;
                }
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            _calculadora.Limpar();
            txtVisor.Text = "0";
            lblExpressao.Text = "0";
            _digitandoNovoNumero = true;

        }
    }
}
