namespace MathGame
{
    public partial class MainPage : ContentPage
    {
        int iLB1 = 0;

        int iLB2 = 0;

        int iLB3 = 0;

        float fR = 0.0f;

        int iAcertosCount = 0;

        int iErrosCount = 0;


        Random rand = new Random();

        public MainPage()
        {
            InitializeComponent();

            GeraJogo();
        }

        private async void btOk_Clicked(object sender, EventArgs e)
        {
            float fResult = 0.0f;

            try
            {
                fResult = Convert.ToSingle(txResponse.Text);
            } catch(Exception ex)
            {
                await DisplayAlertAsync("ERRO", "Digite um número válido!", "OK");
                return;
            }

            if (fResult == fR)
            {
                iAcertosCount++;
                lbAcertou.Text = $"Acertou: {iAcertosCount}";
                imR.Source = "win.png";
            }

            else
            {
                iErrosCount++;
                lbErrou.Text = $"Errou: {iErrosCount}";
                imR.Source = "loose.png";
            }

            await Task.Delay(2000);
            imR.Source = "question.png";

            GeraJogo();
        }

        public void GeraJogo()
        {
            iLB1 = rand.Next(1, 10);
            iLB2 = rand.Next(1, 5);
            iLB3 = rand.Next(1, 10);

            lb1.Text = Convert.ToString(iLB1);
            lb3.Text = Convert.ToString(iLB3);

            switch (iLB2)
            {
                case 1:
                    fR = (iLB1 + iLB3);
                    lb2.Text = "+";
                    break;

                case 2:
                    fR = (iLB1 - iLB3);
                    lb2.Text = "-";
                    break;

                case 3:
                    fR = (iLB1 * iLB3);
                    lb2.Text = "×";
                    break;

                case 4:
                    fR = (Convert.ToSingle(iLB1) / Convert.ToSingle(iLB3));
                    lb2.Text = "÷";
                    break;
            }

            txResponse.Text = "";
        }
    }
}
