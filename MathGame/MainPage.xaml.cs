namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0, iLB2 = 0, iLB3 = 0;
        float fR = 0.0f;
        int iAcertosCount = 0, iErrosCount = 0;
        int iPontuacaoTotal = 0;

        int iQuestaoAtual = 1;
        const int TOTAL_QUESTOES = 10;

        int iTempoRestante = 30;
        IDispatcherTimer timer;

        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();

            timer = Dispatcher.CreateTimer();
            timer.Interval = TimeSpan.FromSeconds(1);
            timer.Tick += Timer_Tick;

            pkDificuldade.SelectedIndex = 0;
            IniciarPartida();
        }

        private void IniciarPartida()
        {
            iAcertosCount = 0;
            iErrosCount = 0;
            iPontuacaoTotal = 0;
            iQuestaoAtual = 1;

            lbAcertou.Text = "Acertos: 0";
            lbErrou.Text = "Erros: 0";
            lbPontos.Text = "Pontos: 0";

            GeraJogo();
        }

        public void GeraJogo()
        {
            int maxRange = pkDificuldade.SelectedIndex switch
            {
                1 => 50,
                2 => 100,
                _ => 10
            };

            iLB1 = rand.Next(1, maxRange + 1);
            iLB2 = rand.Next(1, 5); // 4 operações
            iLB3 = rand.Next(1, maxRange + 1);


            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = iLB1 + iLB3;
                    lb2.Text = "+";
                    break;
                case 2:
                    fR = iLB1 - iLB3;
                    lb2.Text = "-";
                    break;
                case 3:
                    fR = iLB1 * iLB3;
                    lb2.Text = "×";
                    break;
                case 4:
                    fR = (float)Math.Round((float)iLB1 / iLB3, 2);
                    lb2.Text = "÷";
                    break;
            }

            txResponse.Text = "";
            lbProgresso.Text = $"Questão {iQuestaoAtual} de {TOTAL_QUESTOES}";
            pbProgresso.Progress = (double)iQuestaoAtual / TOTAL_QUESTOES;

            ResetarEIniciarTimer();
        }

        private void ResetarEIniciarTimer()
        {
            timer.Stop();
            iTempoRestante = 30;
            AtualizarUI_Timer();
            timer.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            iTempoRestante--;
            AtualizarUI_Timer();

            if (iTempoRestante <= 0)
            {
                timer.Stop();
                ProcessarResposta(false, true);
            }
        }

        private void AtualizarUI_Timer()
        {
            lbTimer.Text = $"Tempo: {iTempoRestante}s";

            if (iTempoRestante <= 10)
                lbTimer.TextColor = Colors.Red;
            else if (iTempoRestante <= 20)
                lbTimer.TextColor = Colors.Orange;
            else
                lbTimer.TextColor = Colors.Green;
        }

        private async void btOk_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txResponse.Text);
            }
            catch (Exception)
            {
                await DisplayAlertAsync("ERRO", "Digite um número válido!", "OK");
                return;
            }

            timer.Stop();
            bool acertou = Math.Abs(fResult - fR) < 0.01;
            ProcessarResposta(acertou, false);
        }

        private async void ProcessarResposta(bool acertou, bool tempoEsgotado)
            {
            btOk.IsEnabled = false;

            if (acertou && !tempoEsgotado)
            {
                iAcertosCount++;
                lbAcertou.Text = $"Acertos: {iAcertosCount}";
                imR.Source = "win.png";
            }

                int multiplicadorDificuldade = pkDificuldade.SelectedIndex + 1;
                int pontosBase = 10 * multiplicadorDificuldade;
                int bonusVelocidade = iTempoRestante * multiplicadorDificuldade;

                iPontuacaoTotal += (pontosBase + bonusVelocidade);
                lbPontos.Text = $"Pontos: {iPontuacaoTotal}";
            }
            else
            {
                iErrosCount++;
                lbErrou.Text = $"Erros: {iErrosCount}";
                imR.Source = "loose.png";

                if (tempoEsgotado)
                    await DisplayAlertAsync("Tempo Esgotado!", $"O tempo acabou. A resposta era {fR}", "OK");
            }

            await Task.Delay(1500);
            imR.Source = "question.png";
            btOk.IsEnabled = true;

            iQuestaoAtual++;

            if (iQuestaoAtual > TOTAL_QUESTOES)
            {
                ExibirEstatisticasFinais();
            }
            else
            {
            GeraJogo();
        }
        }

        private async void ExibirEstatisticasFinais()
        {
            string classificacao = iPontuacaoTotal switch
            {
                >= 800 => "Incrível! Mestre da Matemática",
                >= 400 => "Muito Bom! Excelente desempenho",
                _ => "Precisa Praticar Mais!"
            };

            string mensagem = $"Fim do Jogo!\n\n" +
                             $"Pontuação Total: {iPontuacaoTotal}\n" +
                             $"Acertos: {iAcertosCount}\n" +
                             $"Erros: {iErrosCount}\n\n" +
                             $"Classificação: {classificacao}";

            await DisplayAlertAsync("Estatísticas Finais", mensagem, "Jogar Novamente");
            IniciarPartida();
            }

        private void pkDificuldade_SelectedIndexChanged(object sender, EventArgs e)
        {
            IniciarPartida();
        }
    }
}
